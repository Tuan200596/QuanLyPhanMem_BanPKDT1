using System.Collections.Generic;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.Business
{
    public class UuDaiBUS
    {
        private UuDaiDAL dal = new UuDaiDAL();

        public List<dynamic> GetUuDaiView() => dal.GetListUuDaiView();

        public UuDai FindActiveByMaSP(string maSP) => dal.FindActiveByMaSP(maSP);

        public void Add(UuDai ud) => dal.Add(ud);
        public void Update(UuDai ud) => dal.Update(ud);
        public void Delete(int maUD) => dal.Delete(maUD);
    }
}
