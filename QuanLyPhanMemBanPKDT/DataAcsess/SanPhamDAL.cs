using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class SanPhamDAL
    {
        QLPKDTEntities1 db = new QLPKDTEntities1();
        public double GetGiaBanHienTai(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP)) return 0;

            var sp = db.SanPham.FirstOrDefault(x => x.MaSP == maSP);
            if (sp == null) return 0;

            DateTime today = DateTime.Today;

            // Ưu đãi active theo ngày (và có thể thêm TrangThai nếu bạn muốn)
            var ud = db.UuDai
                .Where(u => u.MaSP == maSP
                         && DbFunctions.TruncateTime(u.NgayBD) <= today
                         && DbFunctions.TruncateTime(u.NgayKT) >= today)
                .OrderBy(u => u.GiaTriGiam)         // nếu 1 SP có nhiều ưu đãi, lấy giá thấp nhất
                .FirstOrDefault();

            // Online đang hiểu GiaTriGiam là "giá ưu đãi" => giữ nguyên như vậy
            if (ud != null && ud.GiaTriGiam != null)
                return (double)ud.GiaTriGiam;

            return (double)sp.Giaban;
        }

        public QLPKDTEntities1 Db { get => db; set => db = value; }

        public List<SanPham> GetListSP()
        {
            return Db.SanPham.ToList<SanPham>();
        }
        public bool KiemTraKhoaNgoai(string sanPhamId)
        {
            bool KetQua = Db.KhoHang.Any(o => o.MaSP == sanPhamId)|| Db.ChiTietDonHang.Any(o => o.MaSP == sanPhamId);
            return KetQua;
        }
        public void Add(SanPham sp)
        {
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    // 1) Thêm sản phẩm
                    db.SanPham.Add(sp);
                    db.SaveChanges();

                    // 2) Tạo dòng kho tương ứng (tồn = 0) nếu chưa có
                    bool daCoTrongKho = db.KhoHang.Any(k => k.MaSP == sp.MaSP);
                    if (!daCoTrongKho)
                    {
                        var kho = new KhoHang
                        {
                            MaSP = sp.MaSP,
                            Soluong = 0,
                            NgayNhap = DateTime.Now,

                            // Nếu bảng KhoHang của bạn có cột TenSP thì dùng dòng này
                            TenSP = sp.TenSP
                        };

                        db.KhoHang.Add(kho);
                        db.SaveChanges();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public void Delete(SanPham sp)
        {
            Db.SanPham.Remove(sp);
            Db.SaveChanges();
        }
        public void Replace(SanPham spnew)
        {
            SanPham spOld = Db.SanPham.FirstOrDefault(s => s.MaSP == spnew.MaSP);
            if (spOld != null)
            {
                spOld.MaSP = spnew.MaSP;
                spOld.MaNCC = spnew.MaNCC;
                spOld.TenSP = spnew.TenSP;
                spOld.TheLoai = spnew.TheLoai;
                spOld.HangSP = spnew.HangSP;
                spOld.XuatXu = spnew.XuatXu;
                spOld.Giaban = spnew.Giaban;
                spOld.GiaNhap = spnew.GiaNhap;
                Db.SaveChanges();
            }
        }
        public List<SanPham> InsertSP(string Keyword)
        {
            List<SanPham> Inserts = Db.SanPham.Where(s => s.MaSP.Contains(Keyword) || s.MaNCC.Contains(Keyword) || s.TenSP.Contains(Keyword) || s.XuatXu.Contains(Keyword) || s.HangSP.Contains(Keyword) || s.Giaban.ToString().Contains(Keyword)).ToList();
            return Inserts;
        }

    }
}
