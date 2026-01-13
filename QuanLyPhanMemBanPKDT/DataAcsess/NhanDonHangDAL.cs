using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class NhanDonHangDAL
    {
        public List<DonHangOnlineDTO> GetDanhSachDonHangOnline()
        {
            using (var db = new QLPKDTEntities1())
            {
                string sql = @"
SELECT 
    dh.MaDH,
    dh.TenKH,
    dh.DiaChi,
    dh.NgayMua,
    CAST(ISNULL(SUM(ISNULL(ct.SoLuong,0) * ISNULL(ct.DonGia,0)),0) AS BIGINT) AS TongHoaDon
FROM DonHang dh
LEFT JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH
WHERE dh.MaDH LIKE 'DHON%'
GROUP BY dh.MaDH, dh.TenKH, dh.DiaChi, dh.NgayMua
ORDER BY dh.NgayMua DESC;";

                return db.Database.SqlQuery<DonHangOnlineDTO>(sql).ToList();
            }
        }
    }
}
