using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormDatHangOnline : Form
    {
        private readonly DatHangOnlineBUS bus = new DatHangOnlineBUS();

        private BindingSource bsSanPham = new BindingSource();
        private List<DatHangOnlineBUS.SanPhamHienThiDTO> allSanPham = new List<DatHangOnlineBUS.SanPhamHienThiDTO>();

        private string _maDH;
        private bool _daTaoDon = false;

        private string _tenKH;
        private string _sdtKH;
        private string _diaChi;

        public List<ChiTietDonHang> listctdh = new List<ChiTietDonHang>();
        public List<ObjectSP> listctsp = new List<ObjectSP>();

        // Dùng để FormXuatHoaDonOnline lấy dữ liệu
        public static class Inhoadon
        {
            public static DonHang dh;
            public static List<ObjectSP> listsp;
        }

        public FormDatHangOnline()
        {
            InitializeComponent();
            btnXuatHoaDon.Click += btnXuatHoaDon_Click; 

            // đảm bảo event chạy
            this.Load += FormDatHangOnline_Load;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvSanPham.CellClick += dgvSanPham_CellClick;

            btnThemSP.Click += btnThemSP_Click;
            btnXoaSanPham.Click += btnXoaSanPham_Click;
            btnTaoDonHang.Click += btnTaoDonHang_Click;
            btnHuyDH.Click += btnHuyDH_Click;
            btnRefresh.Click += btnRefresh_Click;

            // nút xuất hóa đơn
            if (this.Controls.Find("btnXuatHoaDon", true).FirstOrDefault() is Button btnXuat)
            {
                btnXuat.Click += btnXuatHoaDon_Click;
            }

            cboSanPham.Enter += cboSanPham_Enter;
        }

        public FormDatHangOnline(string tenKH, string sdtKH, string diaChi) : this()
        {
            _tenKH = tenKH;
            _sdtKH = sdtKH;
            _diaChi = diaChi;
        }

        private TextBox TxtSoLuongMua => this.Controls.Find("txtSoLuongMua", true).FirstOrDefault() as TextBox
                                         ?? this.Controls.Find("txtSoLuong", true).FirstOrDefault() as TextBox
                                         ?? this.Controls.Find("txtSoluong", true).FirstOrDefault() as TextBox;

        private string GetTextIfExists(params string[] textBoxNames)
        {
            foreach (var n in textBoxNames)
            {
                var tb = this.Controls.Find(n, true).FirstOrDefault() as TextBox;
                if (tb != null) return tb.Text.Trim();
            }
            return null;
        }

        private void SetTextIfExists(string value, params string[] names)
        {
            foreach (var name in names)
            {
                var c = this.Controls.Find(name, true).FirstOrDefault();
                if (c != null) { c.Text = value; return; }
            }
        }

        private void SetupDgvSanPhamLeft()
        {
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Clear();

            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.RowHeadersVisible = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;

            // nhìn “full bảng” + không bị hở bên phải
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.BackgroundColor = Color.White;

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Mã SP",
                DataPropertyName = "MaSP",
                FillWeight = 12,
                MinimumWidth = 80
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên SP",
                DataPropertyName = "TenSP",
                FillWeight = 25,
                MinimumWidth = 150
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thể loại",
                DataPropertyName = "TheLoai",
                FillWeight = 18,
                MinimumWidth = 110
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Xuất xứ",
                DataPropertyName = "XuatXu",
                FillWeight = 18,
                MinimumWidth = 110
            });

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Giá bán",
                DataPropertyName = "GiaBan",
                FillWeight = 15,
                MinimumWidth = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }


        private void SetupDgvGioHang()
        {
            dtgrvHienThiListSPChon.Visible = true;
            dtgrvHienThiListSPChon.BringToFront();

            dtgrvHienThiListSPChon.Dock = DockStyle.Fill;

            dtgrvHienThiListSPChon.AllowUserToAddRows = false;
            dtgrvHienThiListSPChon.RowHeadersVisible = false;
            dtgrvHienThiListSPChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dtgrvHienThiListSPChon.AutoGenerateColumns = false;
            dtgrvHienThiListSPChon.Columns.Clear();

            dtgrvHienThiListSPChon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaSP",
                HeaderText = "Mã SP",
                DataPropertyName = "MaSP"
            });
            dtgrvHienThiListSPChon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenSP",
                HeaderText = "Tên SP",
                DataPropertyName = "TenSP"
            });
            dtgrvHienThiListSPChon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "Số lượng",
                DataPropertyName = "Soluong"
            });
            dtgrvHienThiListSPChon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GiaBan",
                HeaderText = "Giá bán",
                DataPropertyName = "Giaban",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dtgrvHienThiListSPChon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien",
                HeaderText = "Thành tiền",
                DataPropertyName = "Thanhtien",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private void LoadSanPham()
        {
            allSanPham = bus.GetSanPhamHienThi();

            bsSanPham.DataSource = allSanPham;
            dgvSanPham.DataSource = bsSanPham;

            cboSanPham.DataSource = null;
            cboSanPham.DisplayMember = "HienThiCombo";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.DataSource = allSanPham;

            cboSanPham.SelectedIndex = -1;
            cboSanPham.Text = "Chọn sản phẩm";
            cboSanPham.ForeColor = Color.DarkGray;
        }

        private DatHangOnlineBUS.SanPhamHienThiDTO GetSelectedSanPham()
        {
            if (cboSanPham.SelectedValue == null) return null;
            string ma = cboSanPham.SelectedValue.ToString();
            return allSanPham.FirstOrDefault(x => x.MaSP == ma);
        }

        private DonHang BuildDonHangOnline()
        {
            string ten = GetTextIfExists("txtTenKH", "txtTenKhachHang") ?? _tenKH;
            string sdt = GetTextIfExists("txtSDTKH", "txtSDT", "txtSoDienThoai") ?? _sdtKH;
            string dc = GetTextIfExists("txtDiaChi", "txtDiaChiKH") ?? _diaChi;

            if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(dc))
                return null;

            return new DonHang
            {
                MaDH = _maDH,
                TenKH = ten,
                SDTKH = sdt,
                DiaChi = dc,
                NgayMua = DateTime.Now,
                MaNV = null,

                KenhDat = "Online",
                TrangThai = "HoanTat"
            };
        }

        private void SetBtnXuatHoaDonState()
        {
            btnXuatHoaDon.Visible = true;
            btnXuatHoaDon.Enabled = _daTaoDon && listctsp.Count > 0;
            btnXuatHoaDon.BringToFront();
        }


        private void FormDatHangOnline_Load(object sender, EventArgs e)
        {
            SetupDgvSanPhamLeft();
            SetupDgvGioHang();

            _maDH = bus.TaoMaDonHangOnline();
            _daTaoDon = false;
            SetTextIfExists(_maDH, "lblMaDH", "txtMaDH");

            LoadSanPham();

            var pq = (QuanLyPhanMemBanPKDT.FormLogin.GetDataUser.phanquyen ?? "").Trim();
            if (pq == "Khách Hàng")
            {
                AutoFillKhachHangFromDB();
            }

            SetBtnXuatHoaDonState();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string key = (txtTimKiem.Text ?? "").Trim().ToLower();

            var filtered = allSanPham.Where(x =>
                   (x.MaSP ?? "").ToLower().Contains(key)
                || (x.TenSP ?? "").ToLower().Contains(key)
                || (x.TheLoai ?? "").ToLower().Contains(key)
                || (x.XuatXu ?? "").ToLower().Contains(key)
            ).ToList();

            bsSanPham.DataSource = filtered;
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var ma = dgvSanPham.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(ma))
            {
                cboSanPham.SelectedValue = ma;
                cboSanPham.ForeColor = Color.Black;
            }
        }

        private void cboSanPham_Enter(object sender, EventArgs e)
        {
            cboSanPham.ForeColor = Color.Black;
            if (cboSanPham.Text == "Chọn sản phẩm") cboSanPham.Text = "";
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            var tbSoLuong = TxtSoLuongMua;
            if (tbSoLuong == null)
            {
                MessageBox.Show("Không tìm thấy textbox số lượng (txtSoLuongMua/txtSoLuong).");
                return;
            }

            if (!int.TryParse(tbSoLuong.Text.Trim(), out int soLuongMua) || soLuongMua <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương!", "Thông báo");
                return;
            }

            var sp = GetSelectedSanPham();
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo");
                return;
            }

            if (sp.TonKho < soLuongMua)
            {
                MessageBox.Show("Số lượng mua vượt tồn kho!", "Thông báo");
                return;
            }

            var existRow = dtgrvHienThiListSPChon.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (r.Cells[0].Value?.ToString() ?? "") == sp.MaSP);

            if (existRow != null)
            {
                int oldQty = Convert.ToInt32(existRow.Cells[2].Value);
                int newQty = oldQty + soLuongMua;
                if (sp.TonKho < newQty)
                {
                    MessageBox.Show("Tổng số lượng trong giỏ vượt tồn kho!", "Thông báo");
                    return;
                }

                existRow.Cells[2].Value = newQty;
                existRow.Cells[3].Value = sp.GiaBan;
                existRow.Cells[4].Value = newQty * sp.GiaBan;

                var obj = listctsp.First(x => x.MaSP == sp.MaSP);
                obj.Soluong = newQty;
                obj.Giaban = sp.GiaBan;
                obj.Thanhtien = newQty * sp.GiaBan;

                var ct = listctdh.First(x => x.MaSP == sp.MaSP);
                ct.SoLuong = newQty;
                ct.DonGia = obj.Thanhtien; // giữ đúng theo bản thân đang dùng
            }
            else
            {
                double thanhTien = soLuongMua * sp.GiaBan;

                dtgrvHienThiListSPChon.Rows.Add(sp.MaSP, sp.TenSP, soLuongMua, sp.GiaBan, thanhTien);

                listctsp.Add(new ObjectSP
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    Soluong = soLuongMua,
                    Giaban = sp.GiaBan,
                    Thanhtien = thanhTien
                });

                listctdh.Add(new ChiTietDonHang
                {
                    MaDH = _maDH,
                    MaSP = sp.MaSP,
                    SoLuong = soLuongMua,
                    DonGia = thanhTien
                });
            }

            MessageBox.Show("Thêm thành công vào giỏ!", "Thông báo");
            SetBtnXuatHoaDonState();
        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dtgrvHienThiListSPChon.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Chưa chọn sản phẩm nào!", "Thông báo");
                return;
            }

            var row = dtgrvHienThiListSPChon.SelectedRows[0];
            var ma = row.Cells[0].Value?.ToString();

            if (!string.IsNullOrWhiteSpace(ma))
            {
                var obj = listctsp.FirstOrDefault(x => x.MaSP == ma);
                var ct = listctdh.FirstOrDefault(x => x.MaSP == ma);
                if (obj != null) listctsp.Remove(obj);
                if (ct != null) listctdh.Remove(ct);
            }

            dtgrvHienThiListSPChon.Rows.Remove(row);
            MessageBox.Show("Xóa khỏi giỏ thành công!", "Thông báo");
            SetBtnXuatHoaDonState();
        }

        private void btnTaoDonHang_Click(object sender, EventArgs e)
        {
            if (listctsp.Count < 1)
            {
                MessageBox.Show("Chưa có sản phẩm nào trong giỏ!", "Thông báo");
                return;
            }

            var dh = BuildDonHangOnline();
            if (dh == null)
            {
                AutoFillKhachHangFromDB();
                dh = BuildDonHangOnline();

                if (dh == null)
                {
                    MessageBox.Show("Thiếu thông tin khách hàng (Tên/SDT/Địa chỉ).\nHãy kiểm tra bảng KhachHang có dòng Tentk = tài khoản đang đăng nhập.");
                    return;
                }
            }

            bool ok = bus.TaoDonHangOnline(_maDH, dh.TenKH, dh.SDTKH, dh.DiaChi, listctsp);
            if (!ok)
            {
                MessageBox.Show("Tạo đơn thất bại (có thể tồn kho không đủ hoặc mã đơn đã tồn tại).", "Thông báo");
                return;
            }

            _daTaoDon = true;
            MessageBox.Show("Tạo đơn hàng online thành công!", "Thông báo");

            LoadSanPham();
            SetBtnXuatHoaDonState();
        }

        // Nút Xuất hóa đơn
        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            if (!_daTaoDon)
            {
                MessageBox.Show("Bạn phải tạo đơn hàng trước khi xuất hóa đơn!", "Thông báo");
                return;
            }

            if (listctsp == null || listctsp.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo");
                return;
            }

            // build lại dh để chắc chắn có đầy đủ Tên/SDT/Địa chỉ
            var dh = BuildDonHangOnline();
            if (dh == null)
            {
                AutoFillKhachHangFromDB();
                dh = BuildDonHangOnline();
                if (dh == null)
                {
                    MessageBox.Show("Thiếu thông tin khách hàng để in hóa đơn!", "Thông báo");
                    return;
                }
            }

            // đẩy dữ liệu sang form hóa đơn (clone list để tránh bị reset mất)
            Inhoadon.dh = dh;
            Inhoadon.listsp = listctsp.Select(x => new ObjectSP
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                Soluong = x.Soluong,
                Giaban = x.Giaban,
                Thanhtien = x.Thanhtien
            }).ToList();

            var f = new FormXuatHoaDonOnline();
            f.ShowDialog();
        }

        private void btnHuyDH_Click(object sender, EventArgs e)
        {
            if (!_daTaoDon)
            {
                ResetForm();
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng?", "Thông báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            bool ok = bus.HuyDonHang(_maDH);
            if (!ok)
            {
                MessageBox.Show("Hủy đơn thất bại!", "Thông báo");
                return;
            }

            MessageBox.Show("Hủy đơn hàng thành công!", "Thông báo");
            ResetForm();
            LoadSanPham();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadSanPham();
        }

        private void ResetForm()
        {
            _maDH = bus.TaoMaDonHangOnline();
            _daTaoDon = false;
            SetTextIfExists(_maDH, "lblMaDH", "txtMaDH");

            if (TxtSoLuongMua != null) TxtSoLuongMua.Text = "";
            cboSanPham.SelectedIndex = -1;
            cboSanPham.Text = "Chọn sản phẩm";
            cboSanPham.ForeColor = Color.DarkGray;

            dtgrvHienThiListSPChon.Rows.Clear();
            listctdh.Clear();
            listctsp.Clear();

            txtTimKiem.Text = "";

            SetBtnXuatHoaDonState();
        }

        private bool AutoFillKhachHangFromDB()
        {
            string tenTk = QuanLyPhanMemBanPKDT.FormLogin.GetDataUser.tentaikhoan;
            if (string.IsNullOrWhiteSpace(tenTk)) return false;

            var info = bus.LayThongTinKhachHangTheoTenTk(tenTk);
            if (info == null) return false;

            _tenKH = (info.TenKH ?? "").Trim();
            _sdtKH = (info.SDT ?? "").Trim();
            _diaChi = (info.DiaChi ?? "").Trim();

            SetTextIfExists(_tenKH, "txtTenKH", "txtTenKhachHang");
            SetTextIfExists(_sdtKH, "txtSDTKH", "txtSDT", "txtSoDienThoai");
            SetTextIfExists(_diaChi, "txtDiaChi", "txtDiaChiKH");

            return true;
        }
    }
}
