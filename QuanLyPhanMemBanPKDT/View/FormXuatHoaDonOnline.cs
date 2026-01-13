using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormXuatHoaDonOnline : Form
    {
        public FormXuatHoaDonOnline()
        {
            InitializeComponent();
            this.Load += FormXuatHoaDonOnline_Load; // đảm bảo Load chạy
        }

        private void FormXuatHoaDonOnline_Load(object sender, EventArgs e)
        {
            // lấy dữ liệu đã truyền từ FormDatHangOnline
            var dh = FormDatHangOnline.Inhoadon.dh;
            var listsp = FormDatHangOnline.Inhoadon.listsp;

            if (dh == null || listsp == null || listsp.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu hóa đơn.\nHãy tạo đơn hàng và bấm 'Xuất hóa đơn' từ FormĐặtHàngOnline.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                this.Close();
                return;
            }

            // Ẩn phần ngày mua (cả label value và label title nếu có)
            HideNgayMuaRow();

            // Set thông tin khách hàng
            lblTenKH.Text = dh.TenKH ?? "";
            lblSDTKH.Text = dh.SDTKH ?? "";
            lblDiachi.Text = dh.DiaChi ?? "";

            // Setup Grid (chỉ xem)
            SetupGrid();

            // Đổ dữ liệu sản phẩm
            dtgrvHienThiListSPChon.Rows.Clear();

            double tong = 0;
            foreach (var i in listsp)
            {
                // 5 cột: Mã SP | Tên SP | Số lượng | Giá bán | Thành tiền
                dtgrvHienThiListSPChon.Rows.Add(i.MaSP, i.TenSP, i.Soluong, i.Giaban, i.Thanhtien);
                tong += i.Thanhtien;
            }

            // Format tổng tiền
            string tien = tong.ToString("#,##0") + " VNĐ";
            lblTongtien.Text = tien;
            lblPhaitra.Text = tien;

            // bỏ chọn cell hiện tại
            dtgrvHienThiListSPChon.ClearSelection();
        }

        // Ẩn dòng Ngày mua (không cần biết chính xác tên label title)
        private void HideNgayMuaRow()
        {
            // Ẩn label value nếu có
            

            // Ẩn label chữ "Ngày mua" (tìm theo text)
            // Nếu bạn dùng "Ngày mua :" hay "Ngày mua" đều bắt được
            foreach (Control c in this.Controls)
            {
                HideNgayMuaLabelRecursive(c);
            }
        }

        private void HideNgayMuaLabelRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lb)
                {
                    string t = (lb.Text ?? "").Trim().ToLower();
                    if (t.Contains("ngày mua"))
                    {
                        lb.Visible = false;
                    }
                }

                if (c.HasChildren)
                    HideNgayMuaLabelRecursive(c);
            }
        }

        // Setup DataGridView chỉ xem + format tiền
        private void SetupGrid()
        {
            dtgrvHienThiListSPChon.AllowUserToAddRows = false;
            dtgrvHienThiListSPChon.AllowUserToDeleteRows = false;
            dtgrvHienThiListSPChon.ReadOnly = true;
            dtgrvHienThiListSPChon.MultiSelect = false;
            dtgrvHienThiListSPChon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgrvHienThiListSPChon.RowHeadersVisible = false;
            dtgrvHienThiListSPChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Format cột Giá bán + Thành tiền nếu có cột
            // (Designer của bạn đã có 5 cột, nên set theo index là ok)
            if (dtgrvHienThiListSPChon.Columns.Count >= 5)
            {
                dtgrvHienThiListSPChon.Columns[3].DefaultCellStyle.Format = "N0"; // Giá bán
                dtgrvHienThiListSPChon.Columns[4].DefaultCellStyle.Format = "N0"; // Thành tiền
                dtgrvHienThiListSPChon.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtgrvHienThiListSPChon.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dtgrvHienThiListSPChon.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell = null;
        }

        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
