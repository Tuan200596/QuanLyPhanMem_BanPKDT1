using QuanLyPhanMemBanPKDT.DataAcsess;
using System.Collections.Generic;
using QuanLyPhanMemBanPKDT.Business;


namespace QuanLyPhanMemBanPKDT.Business
{
    public class NhanDonHangBUS
    {
        private readonly NhanDonHangDAL dal = new NhanDonHangDAL();

        public List<DonHangOnlineDTO> LayDanhSachDonHangOnline()
        {
            return dal.GetDanhSachDonHangOnline();
        }
    }
}
