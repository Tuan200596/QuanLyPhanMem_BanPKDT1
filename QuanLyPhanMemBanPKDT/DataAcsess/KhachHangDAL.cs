using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class KhachHangDAL
    {
        private QLPKDTEntities1 db = new QLPKDTEntities1(); 

        public List<KhachHang> GetList()
        {
            return db.KhachHang.ToList();
        }

        public List<KhachHang> Search(string keyword)
        {
            keyword = (keyword ?? "").Trim();
            return db.KhachHang
                     .Where(x => x.TenKH.Contains(keyword)
                              || x.SDT.Contains(keyword)
                              || x.DiaChi.Contains(keyword)
                              || x.Tentk.Contains(keyword))
                     .ToList();
        }

        public KhachHang FindById(int maKH)
        {
            return db.KhachHang.FirstOrDefault(x => x.MaKH == maKH);
        }

        public void Add(KhachHang kh)
        {
            db.KhachHang.Add(kh);
            db.SaveChanges();
        }

        public void Update(KhachHang kh)
        {
            var old = db.KhachHang.FirstOrDefault(x => x.MaKH == kh.MaKH);
            if (old == null) return;

            old.TenKH = kh.TenKH;
            old.SDT = kh.SDT;
            old.DiaChi = kh.DiaChi;
            old.Tentk = kh.Tentk;

            db.SaveChanges();
        }

        public void Delete(int maKH)
        {
            var old = db.KhachHang.FirstOrDefault(x => x.MaKH == maKH);
            if (old == null) return;

            db.KhachHang.Remove(old);
            db.SaveChanges();
        }
    }
}
