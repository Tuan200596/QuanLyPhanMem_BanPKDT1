using QuanLyPhanMemBanPKDT.DataAcsess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormChiTietDH : Form
    {
        private DonHang donHang;
        private List<ObjectSP> listSanPham;
        public FormChiTietDH(DonHang dh, List<ObjectSP> listsp)
        {
            InitializeComponent();
            donHang= dh;
            listSanPham= listsp;
        }


        private void FormChiTietDH_Load(object sender, EventArgs e)
        {
            var ttnv = donHang;
            var listSps = listSanPham;

            if (ttnv == null)
            {
                MessageBox.Show("Không có dữ liệu đơn hàng!");
                this.Close();
                return;
            }

            lblMaHD.Text = ttnv.MaDH ?? "";
            lblMaNV.Text = string.IsNullOrWhiteSpace(ttnv.MaNV) ? "Chưa gán / Online" : ttnv.MaNV;
            lblTenKH.Text = ttnv.TenKH ?? "";
            lblSDTKH.Text = ttnv.SDTKH ?? "";
            lblDiachi.Text = ttnv.DiaChi ?? "";
            lblNgaymua.Text = ttnv.NgayMua?.ToString() ?? "";

            // nếu list sản phẩm null thì tránh foreach lỗi
            if (listSps == null) return;

            foreach (var i in listSps)
            {
                // add grid...
            }
        }


        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell= null;
        }

        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
