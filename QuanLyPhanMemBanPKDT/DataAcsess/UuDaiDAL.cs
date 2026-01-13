using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class UuDaiDAL
    {
        private QLPKDTEntities1 db = new QLPKDTEntities1();

        public List<UuDai> GetAll()
        {
            return db.UuDai.ToList();
        }

        public List<dynamic> GetListUuDaiView()
        {
            // join để hiện thông tin SP + ưu đãi
            var q = from ud in db.UuDai
                    join sp in db.SanPham on ud.MaSP equals sp.MaSP
                    where ud.TrangThai == true
                    select new
                    {
                        ud.MaUD,
                        sp.MaSP,
                        sp.TenSP,
                        sp.Giaban,
                        
                        ud.GiaTriGiam,
                        ud.NgayBD,
                        ud.NgayKT
                    };
            return q.ToList<dynamic>();
        }

        public UuDai FindById(int maUD)
        {
            return db.UuDai.FirstOrDefault(x => x.MaUD == maUD);
        }

        public UuDai FindActiveByMaSP(string maSP)
        {
            return db.UuDai.FirstOrDefault(x => x.MaSP == maSP && x.TrangThai == true);
        }

        public void Add(UuDai ud)
        {
            db.UuDai.Add(ud);
            db.SaveChanges();
        }

        public void Update(UuDai ud)
        {
            var old = FindById(ud.MaUD);
            if (old == null) return;

            old.MaSP = ud.MaSP;
            
            old.GiaTriGiam = ud.GiaTriGiam;
            old.NgayBD = ud.NgayBD;
            old.NgayKT = ud.NgayKT;
            old.TrangThai = ud.TrangThai;

            db.SaveChanges();
        }

        public void Delete(int maUD)
        {
            var old = FindById(maUD);
            if (old == null) return;

            db.UuDai.Remove(old);
            db.SaveChanges();
        }
    }
}
