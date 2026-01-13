using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class DatHangOnlineDAL
    {
        // DTO trả cho BUS
        public class SanPhamOnlineDTO
        {
            public string MaSP { get; set; }
            public string TenSP { get; set; }
            public string TheLoai { get; set; }
            public string XuatXu { get; set; }
            public double GiaBan { get; set; }
            public int TonKho { get; set; }
            public bool LaUuDai { get; set; }
        }

        // Item giỏ hàng (tránh tuple để tương thích C# 7.3/.NET Framework)
        public class CartItem
        {
            public string MaSP { get; set; }
            public int SoLuong { get; set; }
            public double ThanhTien { get; set; }
        }
        

        

        // =========================
        // Connection string: auto thử cái nào connect được
        // =========================
        private string GetProviderConnectionString()
        {
            string[] candidateNames = { "QLPKDTEntities", "QLPKDTEntities1" };
            List<string> errors = new List<string>();

            foreach (var name in candidateNames)
            {
                var cs = ConfigurationManager.ConnectionStrings[name];
                if (cs == null) continue;

                string sqlConnStr = ExtractSqlConnectionString(cs.ConnectionString);

                try
                {
                    using (var cn = new SqlConnection(sqlConnStr))
                    {
                        cn.Open(); // thử kết nối thật
                        return sqlConnStr;
                    }
                }
                catch (Exception ex)
                {
                    errors.Add(name + ": " + ex.Message);
                }
            }

            throw new Exception("Không kết nối được SQL Server với các connectionStrings.\n" + string.Join("\n", errors));
        }

        private string ExtractSqlConnectionString(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;

            // SQL string thuần
            if (raw.IndexOf("data source=", StringComparison.OrdinalIgnoreCase) >= 0 &&
                raw.IndexOf("metadata=", StringComparison.OrdinalIgnoreCase) < 0)
                return raw;

            // EF dạng &quot;
            const string key2 = "provider connection string=&quot;";
            int idx = raw.IndexOf(key2, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                int start = idx + key2.Length;
                int end = raw.IndexOf("&quot;", start, StringComparison.OrdinalIgnoreCase);
                if (end > start) return raw.Substring(start, end - start);
            }

            // EF dạng "
            const string key1 = "provider connection string=\"";
            idx = raw.IndexOf(key1, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                int start = idx + key1.Length;
                int end = raw.IndexOf("\"", start, StringComparison.OrdinalIgnoreCase);
                if (end > start) return raw.Substring(start, end - start);
            }

            return raw;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(GetProviderConnectionString());
        }

        // =========================
        // A) Lấy DS sản phẩm ưu tiên ưu đãi
        // =========================
        public List<SanPhamOnlineDTO> GetDanhSachSanPhamUuTienUuDai()
        {
            string sql = @"
IF OBJECT_ID('dbo.UuDai') IS NOT NULL
BEGIN
    ;WITH UuDaiActive AS
    (
        SELECT 
            ud.MaSP,
            MIN(CAST(ud.GiaTriGiam AS float)) AS GiaUuDai
        FROM dbo.UuDai ud
        WHERE ud.MaSP IS NOT NULL
          AND CONVERT(date, ud.NgayBD) <= CONVERT(date, GETDATE())
          AND CONVERT(date, ud.NgayKT) >= CONVERT(date, GETDATE())
          AND (ud.TrangThai IS NULL OR ud.TrangThai = 1)
        GROUP BY ud.MaSP
    )
    SELECT
        sp.MaSP,
        sp.TenSP,
        sp.TheLoai,
        sp.XuatXu,
        CAST(COALESCE(ua.GiaUuDai, sp.Giaban) AS float) AS GiaBan,
        ISNULL(kh.Soluong, 0) AS TonKho,
        CASE WHEN ua.MaSP IS NULL THEN 0 ELSE 1 END AS LaUuDai
    FROM dbo.SanPham sp
    LEFT JOIN dbo.KhoHang kh ON kh.MaSP = sp.MaSP
    LEFT JOIN UuDaiActive ua ON ua.MaSP = sp.MaSP
    ORDER BY CASE WHEN ua.MaSP IS NULL THEN 1 ELSE 0 END, sp.TenSP;
END
ELSE
BEGIN
    SELECT
        sp.MaSP,
        sp.TenSP,
        sp.TheLoai,
        sp.XuatXu,
        CAST(sp.Giaban AS float) AS GiaBan,
        ISNULL(kh.Soluong, 0) AS TonKho,
        0 AS LaUuDai
    FROM dbo.SanPham sp
    LEFT JOIN dbo.KhoHang kh ON kh.MaSP = sp.MaSP
    ORDER BY sp.TenSP;
END
";



            DataTable dt = new DataTable();
            using (var cn = CreateConnection())
            {
                cn.Open();
                using (var da = new SqlDataAdapter(sql, cn))
                    da.Fill(dt);
            }

            return dt.AsEnumerable().Select(r => new SanPhamOnlineDTO
            {
                MaSP = r["MaSP"].ToString(),
                TenSP = r["TenSP"].ToString(),
                TheLoai = r["TheLoai"]?.ToString(),
                XuatXu = r["XuatXu"]?.ToString(),
                GiaBan = Convert.ToDouble(r["GiaBan"]),
                TonKho = Convert.ToInt32(r["TonKho"]),
                LaUuDai = Convert.ToInt32(r["LaUuDai"]) == 1
            }).ToList();
        }

        // =========================
        // B) Tạo đơn online (transaction)
        // =========================
        public bool TaoDonHangOnline(string maDH, string tenKH, string sdtKH, string diaChi, DateTime ngayMua,
    List<CartItem> cart)
        {
            if (cart == null || cart.Count == 0) return false;

            using (var cn = CreateConnection())
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        // Insert DonHang
                        using (var cmd = new SqlCommand(@"
INSERT INTO DonHang(MaDH, TenKH, SDTKH, DiaChi, MaNV, NgayMua)
VALUES(@MaDH, @TenKH, @SDTKH, @DiaChi, NULL, @NgayMua)", cn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaDH", maDH);
                            cmd.Parameters.AddWithValue("@TenKH", tenKH);
                            cmd.Parameters.AddWithValue("@SDTKH", sdtKH);
                            cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                            cmd.Parameters.AddWithValue("@NgayMua", ngayMua);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (var item in cart)
                        {
                            // Check tồn kho
                            int ton;
                            using (var cmdTon = new SqlCommand("SELECT ISNULL(Soluong,0) FROM KhoHang WHERE MaSP=@MaSP", cn, tran))
                            {
                                cmdTon.Parameters.AddWithValue("@MaSP", item.MaSP);
                                ton = Convert.ToInt32(cmdTon.ExecuteScalar());
                            }
                            if (ton < item.SoLuong) throw new Exception("Không đủ tồn kho: " + item.MaSP);

                            // Insert ChiTiet
                            using (var cmdCT = new SqlCommand(@"
INSERT INTO ChiTietDonHang(MaDH, MaSP, SoLuong, DonGia)
VALUES(@MaDH, @MaSP, @SoLuong, @DonGia)", cn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaDH", maDH);
                                cmdCT.Parameters.AddWithValue("@MaSP", item.MaSP);
                                cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                                cmdCT.Parameters.AddWithValue("@DonGia", item.ThanhTien);
                                cmdCT.ExecuteNonQuery();
                            }

                            // Trừ kho
                            using (var cmdTru = new SqlCommand("UPDATE KhoHang SET Soluong = Soluong - @SL WHERE MaSP=@MaSP", cn, tran))
                            {
                                cmdTru.Parameters.AddWithValue("@SL", item.SoLuong);
                                cmdTru.Parameters.AddWithValue("@MaSP", item.MaSP);
                                cmdTru.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
                }
            }
        }


        // =========================
        // C) Hủy đơn online (transaction)
        // =========================
        public bool HuyDonHang(string maDH)
        {
            using (var cn = CreateConnection())
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        var details = new List<CartItem>();

                        using (var cmdGet = new SqlCommand("SELECT MaSP, SoLuong FROM ChiTietDonHang WHERE MaDH=@MaDH", cn, tran))
                        {
                            cmdGet.Parameters.AddWithValue("@MaDH", maDH);
                            using (var rd = cmdGet.ExecuteReader())
                            {
                                while (rd.Read())
                                {
                                    details.Add(new CartItem
                                    {
                                        MaSP = rd["MaSP"].ToString(),
                                        SoLuong = Convert.ToInt32(rd["SoLuong"]),
                                        ThanhTien = 0
                                    });
                                }
                            }
                        }

                        using (var cmdDelCT = new SqlCommand("DELETE FROM ChiTietDonHang WHERE MaDH=@MaDH", cn, tran))
                        {
                            cmdDelCT.Parameters.AddWithValue("@MaDH", maDH);
                            cmdDelCT.ExecuteNonQuery();
                        }

                        using (var cmdDelDH = new SqlCommand("DELETE FROM DonHang WHERE MaDH=@MaDH", cn, tran))
                        {
                            cmdDelDH.Parameters.AddWithValue("@MaDH", maDH);
                            cmdDelDH.ExecuteNonQuery();
                        }

                        foreach (var d in details)
                        {
                            using (var cmdHoan = new SqlCommand("UPDATE KhoHang SET Soluong = Soluong + @SL WHERE MaSP=@MaSP", cn, tran))
                            {
                                cmdHoan.Parameters.AddWithValue("@SL", d.SoLuong);
                                cmdHoan.Parameters.AddWithValue("@MaSP", d.MaSP);
                                cmdHoan.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
                }
            }
        }
        public class KhachHangInfoDTO
        {
            public string MaKH { get; set; }
            public string TenKH { get; set; }
            public string SDT { get; set; }
            public string DiaChi { get; set; }
        }

        public KhachHangInfoDTO GetThongTinKhachHangByTenTk(string tenTk)
        {
            if (string.IsNullOrWhiteSpace(tenTk)) return null;

            const string sql = @"
SELECT TOP 1 MaKH, TenKH, SDT, DiaChi
FROM dbo.KhachHang
WHERE Tentk = @TenTk;
";

            using (var cn = CreateConnection())
            {
                cn.Open();
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@TenTk", tenTk.Trim());
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) return null;

                        return new KhachHangInfoDTO
                        {
                            MaKH = rd["MaKH"]?.ToString(),
                            TenKH = rd["TenKH"]?.ToString(),
                            SDT = rd["SDT"]?.ToString(),
                            DiaChi = rd["DiaChi"]?.ToString()
                        };
                    }
                }
            }
        }

    }
}
