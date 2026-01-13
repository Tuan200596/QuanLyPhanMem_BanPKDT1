using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyPhanMemBanPKDT.DataAcsess;


namespace QuanLyPhanMemBanPKDT.Business
{
    public class DatHangOnlineBUS
    {
        private readonly DatHangOnlineDAL dal = new DatHangOnlineDAL();

        public class SanPhamHienThiDTO
        {
            public string MaSP { get; set; }
            public string TenSP { get; set; }
            public string TheLoai { get; set; }
            public string XuatXu { get; set; }
            public double GiaBan { get; set; }
            public int TonKho { get; set; }
            public bool LaUuDai { get; set; }
            public string HienThiCombo => $"{MaSP} | {TenSP} | Số lượng còn:{TonKho}";
        }

        public string TaoMaDonHangOnline()
        {
            return "DHON" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        public List<SanPhamHienThiDTO> GetSanPhamHienThi()
        {
            var list = dal.GetDanhSachSanPhamUuTienUuDai();

            return list.Select(x => new SanPhamHienThiDTO
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                TheLoai = x.TheLoai,
                XuatXu = x.XuatXu,
                GiaBan = x.GiaBan,
                TonKho = x.TonKho,
                LaUuDai = x.LaUuDai
            })
            .OrderByDescending(x => x.LaUuDai)
            .ThenBy(x => x.TenSP)
            .ToList();
        }

        public bool TaoDonHangOnline(string maDH, string tenKH, string sdtKH, string diaChi,
            List<ObjectSP> cart)
        {
            if (string.IsNullOrWhiteSpace(maDH)) return false;
            if (string.IsNullOrWhiteSpace(tenKH)) return false;
            if (string.IsNullOrWhiteSpace(sdtKH)) return false;
            if (string.IsNullOrWhiteSpace(diaChi)) return false;
            if (cart == null || cart.Count == 0) return false;

            var items = cart.Select(x => new DatHangOnlineDAL.CartItem
            {
                MaSP = x.MaSP,
                SoLuong = x.Soluong,
                ThanhTien = x.Thanhtien
            }).ToList();

            return dal.TaoDonHangOnline(maDH, tenKH, sdtKH, diaChi, DateTime.Now, items);
        }

        public bool HuyDonHang(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH)) return false;
            return dal.HuyDonHang(maDH);
        }
        public DatHangOnlineDAL.KhachHangInfoDTO LayThongTinKhachHangTheoTenTk(string tenTk)
        {
            return dal.GetThongTinKhachHangByTenTk(tenTk);
        }

    }
}
