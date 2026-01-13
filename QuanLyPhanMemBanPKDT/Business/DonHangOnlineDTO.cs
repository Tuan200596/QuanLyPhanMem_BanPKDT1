using System;

namespace QuanLyPhanMemBanPKDT.Business
{
    public class DonHangOnlineDTO
    {
        public string MaDH { get; set; }
        public string TenKH { get; set; }
        public string DiaChi { get; set; }
        public DateTime? NgayMua { get; set; }
        public long TongHoaDon { get; set; }
    }
}
