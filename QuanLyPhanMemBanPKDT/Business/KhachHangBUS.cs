using System.Collections.Generic;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.Business
{
    public class KhachHangBUS
    {
        private KhachHangDAL dal = new KhachHangDAL();

        public List<KhachHang> GetList() => dal.GetList();
        public List<KhachHang> Search(string keyword) => dal.Search(keyword);

        public void Add(KhachHang kh) => dal.Add(kh);
        public void Update(KhachHang kh) => dal.Update(kh);
        public void Delete(int maKH) => dal.Delete(maKH);
    }
}
