using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormXuatHoaDon : Form
    {
        public FormXuatHoaDon()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void FormXuatHoaDon_Load(object sender, EventArgs e)
        {
            double tong = 0;

            var ttnv = FormDonhang.Inhoadon.dh;
            var listsps = FormDonhang.Inhoadon.listsp;

            if (ttnv == null || listsps == null)
            {
                MessageBox.Show("Không có dữ liệu hóa đơn!");
                this.Close();
                return;
            }

            lblMaHD.Text = ttnv.MaDH ?? "";

            // tránh lỗi null MaNV
            lblMaNV.Text = string.IsNullOrWhiteSpace(ttnv.MaNV) ? "Chưa gán / Online" : ttnv.MaNV;

            lblTenKH.Text = ttnv.TenKH ?? "";
            lblSDTKH.Text = ttnv.SDTKH ?? "";
            lblDiachi.Text = ttnv.DiaChi ?? "";
            lblNgaymua.Text = ttnv.NgayMua?.ToString() ?? "";

            dtgrvHienThiListSPChon.Rows.Clear();
            foreach (var i in listsps)
            {
                dtgrvHienThiListSPChon.Rows.Add(i.MaSP, i.TenSP, i.Soluong, i.Giaban, i.Thanhtien);
                tong += i.Thanhtien;
            }

            string epkieuTiente = tong.ToString("#,##0") + " VNĐ";
            lblTongtien.Text = epkieuTiente;
            lblPhaitra.Text = epkieuTiente;
        }



        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
