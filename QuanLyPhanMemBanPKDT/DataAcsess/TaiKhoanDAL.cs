using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhanMemBanPKDT.DataAcsess
{
    public class TaiKhoanDAL
    {
        QLPKDTEntities1 db = new QLPKDTEntities1();
        public void AddTaiKhoan(TaiKhoan taiKhoan)
        {
            db.TaiKhoan.Add(taiKhoan);
            db.SaveChanges();
        }
        
        public void DeleteTaiKhoan(TaiKhoan taiKhoan)
        {
            db.TaiKhoan.Remove(taiKhoan);
            db.SaveChanges();
        }
        public bool Doimatkhau(string tentk, string mknew)
        {
            var tk = db.TaiKhoan.FirstOrDefault(s => s.TaiKhoan1 == tentk);
            if (tk == null) return false;

            tk.MatKhau = mknew;
            db.SaveChanges();
            return true;
        }

        public TaiKhoan TimkiemTK(string tentk)
        {
            return db.TaiKhoan.FirstOrDefault(s=>s.TaiKhoan1== tentk);
        }

    }
}
