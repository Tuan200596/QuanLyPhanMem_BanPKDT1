using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormNhanDonHang : Form
    {
        private readonly ThongkeDAL tk = new ThongkeDAL();

        public FormNhanDonHang()
        {
            InitializeComponent();
            this.Load += FormNhanDonHang_Load;

            // nếu bạn đã gán event này trong Designer thì có thể bỏ dòng dưới
            this.dgvNhanDonHang.DataBindingComplete += dgvNhanDonHang_DataBindingComplete;
        }

        private void FormNhanDonHang_Load(object sender, EventArgs e)
        {
            LoadDataGridViewOnline();
        }

        private void LoadDataGridViewOnline()
        {
            try
            {
                dgvNhanDonHang.AutoGenerateColumns = true;
                dgvNhanDonHang.ReadOnly = true;
                dgvNhanDonHang.AllowUserToAddRows = false;
                dgvNhanDonHang.AllowUserToDeleteRows = false;
                dgvNhanDonHang.MultiSelect = false;
                dgvNhanDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNhanDonHang.RowHeadersVisible = false;
                dgvNhanDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Lấy tất cả đơn hàng giống FormThongke
                var all = tk.GetAllDonHang();

                // ======= TRƯỜNG HỢP 1: DAL trả về DataTable =======
                if (all is DataTable dt)
                {
                    // lọc online theo MaDH bắt đầu DHON
                    DataView view = dt.DefaultView;
                    view.RowFilter = "MaDH LIKE 'DHON%'";
                    dgvNhanDonHang.DataSource = view.ToTable();
                }
                // ======= TRƯỜNG HỢP 2: DAL trả về List<dynamic> / List<object> =======
                else if (all is IEnumerable enumerable)
                {
                    var list = enumerable.Cast<object>().ToList();

                    var filtered = list
                        .Where(x => GetMaDH(x).StartsWith("DHON", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    dgvNhanDonHang.DataSource = filtered;
                }
                else
                {
                    // fallback
                    dgvNhanDonHang.DataSource = all;
                }

                ApplyColumnFormat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load đơn hàng online: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // lấy MaDH từ object (hỗ trợ anonymous type, dynamic, entity)
        private string GetMaDH(object obj)
        {
            if (obj == null) return "";

            // nếu là DataRowView/Row
            if (obj is DataRowView drv && drv.Row.Table.Columns.Contains("MaDH"))
                return drv["MaDH"]?.ToString() ?? "";

            if (obj is DataRow dr && dr.Table.Columns.Contains("MaDH"))
                return dr["MaDH"]?.ToString() ?? "";

            // reflection property
            var prop = obj.GetType().GetProperty("MaDH");
            if (prop != null)
            {
                var val = prop.GetValue(obj);
                return val?.ToString() ?? "";
            }

            return "";
        }

        private void ApplyColumnFormat()
        {
            if (dgvNhanDonHang.Columns.Count == 0) return;

            // header giống ảnh
            if (dgvNhanDonHang.Columns["MaDH"] != null)
                dgvNhanDonHang.Columns["MaDH"].HeaderText = "Mã ĐH";

            if (dgvNhanDonHang.Columns["TenKH"] != null)
                dgvNhanDonHang.Columns["TenKH"].HeaderText = "Tên KH";

            if (dgvNhanDonHang.Columns["DiaChi"] != null)
                dgvNhanDonHang.Columns["DiaChi"].HeaderText = "Địa chỉ";

            if (dgvNhanDonHang.Columns["NgayMua"] != null)
            {
                dgvNhanDonHang.Columns["NgayMua"].HeaderText = "Ngày mua";
                dgvNhanDonHang.Columns["NgayMua"].DefaultCellStyle.Format = "g";
            }

            // Ẩn cột mã nhân viên (nếu DAL có trả về)
            if (dgvNhanDonHang.Columns["MaNV"] != null)
                dgvNhanDonHang.Columns["MaNV"].Visible = false;

            // tổng hóa đơn: có thể là "TongHoaDon" hoặc tên khác, bạn đang dùng cột thứ 6 ở FormThongke
            if (dgvNhanDonHang.Columns["TongHoaDon"] != null)
            {
                dgvNhanDonHang.Columns["TongHoaDon"].HeaderText = "Tổng hóa đơn (VND)";
                dgvNhanDonHang.Columns["TongHoaDon"].DefaultCellStyle.Format = "N0";
                dgvNhanDonHang.Columns["TongHoaDon"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvNhanDonHang_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvNhanDonHang.CurrentCell = null;
            dgvNhanDonHang.ClearSelection();
        }
    }
}
