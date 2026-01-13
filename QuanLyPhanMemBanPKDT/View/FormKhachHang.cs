using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormKhachHang : Form
    {
        KhachHangBUS ql = new KhachHangBUS();
        KhachHangDAL dal = new KhachHangDAL();
        TaiKhoanBUS qltk = new TaiKhoanBUS();

        List<KhachHang> listKH;

        // ===== PHÂN QUYỀN =====
        private bool _isKhachHang = false;
        private bool _isNhanVien = false;
        private int? _currentMaKH = null;
        private string _currentUserName = "";

        // lưu mật khẩu hiện tại để biết có đổi hay không
        private string _oldPassword = "";

        public FormKhachHang()
        {
            InitializeComponent();
            BindEvents();
        }

        private void BindEvents()
        {
            this.Load -= FormKhachHang_Load;
            this.Load += FormKhachHang_Load;

            btnAddKH.Click -= btnAddKH_Click;
            btnAddKH.Click += btnAddKH_Click;

            btnReplaceKH.Click -= btnReplaceKH_Click;
            btnReplaceKH.Click += btnReplaceKH_Click;

            btnDeleteKH.Click -= btnDeleteKH_Click;
            btnDeleteKH.Click += btnDeleteKH_Click;

            btnReset.Click -= btnReset_Click;
            btnReset.Click += btnReset_Click;

            btnXuatExcel.Click -= btnXuatExcel_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;

            btnTimkiem.Click -= btnTimkiem_Click;
            btnTimkiem.Click += btnTimkiem_Click;

            dtgrvHienThiListKH.CellClick -= dtgrvHienThiListKH_CellClick;
            dtgrvHienThiListKH.CellClick += dtgrvHienThiListKH_CellClick;

            txtTimKiem.Enter -= txtTimKiem_Enter;
            txtTimKiem.Enter += txtTimKiem_Enter;

            txtTimKiem.Leave -= txtTimKiem_Leave;
            txtTimKiem.Leave += txtTimKiem_Leave;
        }

        // ===== ROLE =====
        private string NormalizeRole(string roleRaw)
        {
            if (string.IsNullOrWhiteSpace(roleRaw)) return "";
            return roleRaw.Trim().ToLower();
        }

        private void DetectRole()
        {
            _currentUserName = FormLogin.GetDataUser.tentaikhoan ?? "";
            string role = NormalizeRole(FormLogin.GetDataUser.phanquyen);

            _isKhachHang = role.Contains("khách") || role.Contains("khach hang") || role.Contains("khachhang");
            _isNhanVien = role.Contains("nhân") || role.Contains("nhan vien") || role.Contains("nhanvien");

            if (!_isKhachHang && !_isNhanVien)
                _isNhanVien = true;
        }

        private int? GetMyMaKH_ByCurrentUser()
        {
            try
            {
                var all = ql.GetList().ToList();
                var me = all.FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x.Tentk) &&
                    x.Tentk.Trim().Equals(_currentUserName.Trim(), StringComparison.OrdinalIgnoreCase));

                return me?.MaKH;
            }
            catch { return null; }
        }

        // ===== DATA =====
        private dynamic GetListKH_All()
        {
            listKH = ql.GetList().ToList();
            return listKH.Select(p => new
            {
                p.MaKH,
                p.TenKH,
                p.SDT,
                p.DiaChi,
                p.Tentk
            }).ToList();
        }

        private dynamic GetListKH_OnlyMe()
        {
            listKH = ql.GetList().ToList();
            return listKH
                .Where(p => p.MaKH == _currentMaKH)
                .Select(p => new
                {
                    p.MaKH,
                    p.TenKH,
                    p.SDT,
                    p.DiaChi,
                    p.Tentk
                }).ToList();
        }

        private void LoadDataGridView()
        {
            dtgrvHienThiListKH.DataSource = _isKhachHang ? GetListKH_OnlyMe() : GetListKH_All();
            dtgrvHienThiListKH.CurrentCell = null;
        }

        private void FillMyInfoToTextbox()
        {
            if (!_isKhachHang) return;
            if (_currentMaKH == null) return;

            var me = listKH?.FirstOrDefault(x => x.MaKH == _currentMaKH);
            if (me == null) return;

            // Dù ẩn txtMaKH, vẫn set Text để update
            txtMaKH.Text = me.MaKH.ToString();
            txtTenKH.Text = me.TenKH;
            txtSDT.Text = me.SDT;
            txtDiaChi.Text = me.DiaChi;
            txtTaiKhoan.Text = me.Tentk;

            var tk = qltk.TimkiemTK(_currentUserName);
            _oldPassword = tk?.MatKhau ?? "";
            txtMatKhau.Text = _oldPassword; // khách được sửa mật khẩu
        }

        // ===== UI PERMISSION =====
        private void ApplyPermissionUI()
        {
            if (_isKhachHang)
            {
                // chỉ được sửa
                btnReplaceKH.Visible = true;
                btnReplaceKH.Enabled = true;

                // ẩn phần khách không được làm
                btnAddKH.Visible = false;
                btnDeleteKH.Visible = false;
                btnReset.Visible = false;
                btnXuatExcel.Visible = false;
                btnTimkiem.Visible = false;

                txtTimKiem.Visible = false;
                txtTimKiem.Enabled = false;

                // grid chỉ xem bản thân
                dtgrvHienThiListKH.MultiSelect = false;
                dtgrvHienThiListKH.ReadOnly = true;
                dtgrvHienThiListKH.AllowUserToAddRows = false;
                dtgrvHienThiListKH.AllowUserToDeleteRows = false;

                // KHÁCH HÀNG: ẨN MÃ KH (label + textbox)
                txtMaKH.Visible = false;
                SetMaKHLabelVisible(false);

                // tài khoản không cho sửa
                txtTaiKhoan.ReadOnly = true;

                // mật khẩu khách được sửa
                txtMatKhau.Enabled = true;
                txtMatKhau.ReadOnly = false;

                // nếu bạn có panel/label tìm kiếm riêng thì ẩn thêm
                HideByName("lblTimKiem");
                HideByName("panelTimKiem");
                HideByName("groupTimKiem");
            }
            else
            {
                // nhân viên: full
                btnAddKH.Visible = true;
                btnReplaceKH.Visible = true;
                btnDeleteKH.Visible = true;
                btnReset.Visible = true;
                btnXuatExcel.Visible = true;
                btnTimkiem.Visible = true;

                txtTimKiem.Visible = true;
                txtTimKiem.Enabled = true;

                // NHÂN VIÊN: HIỆN LẠI MÃ KH (label + textbox)
                txtMaKH.Visible = true;
                SetMaKHLabelVisible(true);
                txtMaKH.ReadOnly = false;

                txtTaiKhoan.ReadOnly = false;

                txtMatKhau.Enabled = true;
                txtMatKhau.ReadOnly = false;

                // Grid chỉ để chọn dòng, chỉnh sửa bằng textbox
                dtgrvHienThiListKH.ReadOnly = true;
                dtgrvHienThiListKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dtgrvHienThiListKH.MultiSelect = false;
                dtgrvHienThiListKH.AllowUserToAddRows = false;
                dtgrvHienThiListKH.AllowUserToDeleteRows = false;
                dtgrvHienThiListKH.EditMode = DataGridViewEditMode.EditProgrammatically;

            }
        }

        // Ẩn control theo Name
        private void HideByName(string controlName)
        {
            if (string.IsNullOrWhiteSpace(controlName)) return;
            var all = GetAllControls(this);
            var c = all.FirstOrDefault(x => x.Name == controlName);
            if (c != null) c.Visible = false;
        }

        private List<Control> GetAllControls(Control root)
        {
            var list = new List<Control>();
            foreach (Control c in root.Controls)
            {
                list.Add(c);
                if (c.HasChildren) list.AddRange(GetAllControls(c));
            }
            return list;
        }

        // Ẩn/hiện tất cả Label có text "Mã KH" (hoặc "Ma KH")
        private void SetMaKHLabelVisible(bool visible)
        {
            var all = GetAllControls(this);
            foreach (var c in all)
            {
                if (c is Label lb)
                {
                    string t = (lb.Text ?? "").Trim().ToLower();
                    if (t.Contains("mã kh") || t.Contains("ma kh"))
                        lb.Visible = visible;
                }
            }
        }

        // ===== VALIDATION / OBJECT =====
        private bool CheckTextBoxAdd()
        {
            return txtTenKH.Text.Trim() != ""
                && txtSDT.Text.Trim() != ""
                && txtDiaChi.Text.Trim() != ""
                && txtTaiKhoan.Text.Trim() != ""
                && txtMatKhau.Text.Trim() != "";
        }

        private bool CheckTextBoxUpdate()
        {
            return txtMaKH.Text.Trim() != ""   // dù ẩn vẫn có Text để update
                && txtTenKH.Text.Trim() != ""
                && txtSDT.Text.Trim() != ""
                && txtDiaChi.Text.Trim() != "";
        }

        private KhachHang ObjKH_ForAdd()
        {
            if (!CheckTextBoxAdd()) return null;

            return new KhachHang
            {
                TenKH = txtTenKH.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Tentk = txtTaiKhoan.Text.Trim()
            };
        }

        private KhachHang ObjKH_ForUpdate()
        {
            if (!CheckTextBoxUpdate()) return null;

            int ma = int.Parse(txtMaKH.Text.Trim());
            if (_isKhachHang && _currentMaKH.HasValue)
                ma = _currentMaKH.Value;

            return new KhachHang
            {
                MaKH = ma,
                TenKH = txtTenKH.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Tentk = txtTaiKhoan.Text.Trim()
            };
        }

        private void ResetForm()
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtTaiKhoan.Text = "";
            txtMatKhau.Text = "";
            txtTenKH.Focus();
            LoadDataGridView();
        }

        // ===== UPDATE PASSWORD (2 tầng) =====
        private bool UpdatePasswordForCurrentUser(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(_currentUserName)) return false;
            return qltk.Doimatkhau(_currentUserName.Trim(), newPassword);
        }





        // ===== EVENTS =====
        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            DetectRole();

            if (_isKhachHang)
            {
                _currentMaKH = GetMyMaKH_ByCurrentUser();
                if (_currentMaKH == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng của tài khoản đang đăng nhập!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            LoadDataGridView();
            ApplyPermissionUI();

            if (_isKhachHang)
                FillMyInfoToTextbox();

            if (txtTimKiem.Text == "") txtTimKiem.Text = "    Tìm kiếm";
            txtTimKiem.ForeColor = Color.DarkGray;
        }

        private void dtgrvHienThiListKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                // dù txtMaKH có thể đang ẩn, vẫn set để phục vụ update
                txtMaKH.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells["MaKH"].Value?.ToString();
                txtTenKH.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells["TenKH"].Value?.ToString();
                txtSDT.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells["SDT"].Value?.ToString();
                txtDiaChi.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells["DiaChi"].Value?.ToString();

                var tentkCell = dtgrvHienThiListKH.Rows[e.RowIndex].Cells["Tentk"];
                if (tentkCell != null) txtTaiKhoan.Text = tentkCell.Value?.ToString();

                if (_isKhachHang)
                {
                    txtTaiKhoan.ReadOnly = true;
                    // txtMaKH ẩn rồi, không cần readonly
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_isKhachHang) return;
            ResetForm();
        }

        private void btnAddKH_Click(object sender, EventArgs e)
        {
            if (_isKhachHang)
            {
                MessageBox.Show("Bạn không có quyền thêm khách hàng!");
                return;
            }

            try
            {
                var kh = ObjKH_ForAdd();
                if (kh == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                    return;
                }

                TaiKhoan tkExists = qltk.TimkiemTK(txtTaiKhoan.Text.Trim());
                if (tkExists != null)
                {
                    MessageBox.Show("Tên tài khoản đã tồn tại, hãy nhập lại!");
                    return;
                }

                TaiKhoan tk = new TaiKhoan
                {
                    TaiKhoan1 = txtTaiKhoan.Text.Trim(),
                    MatKhau = txtMatKhau.Text.Trim(),
                    PhanQuyen = "Khách Hàng"
                };
                qltk.AddTaiKhoan(tk);

                ql.Add(kh);

                MessageBox.Show("Thêm khách hàng thành công!");
                LoadDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReplaceKH_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isKhachHang)
                {
                    if (_currentMaKH == null)
                    {
                        MessageBox.Show("Không xác định được khách hàng hiện tại!");
                        return;
                    }

                    // ép đúng bản thân
                    txtMaKH.Text = _currentMaKH.Value.ToString();
                    txtTaiKhoan.Text = _currentUserName;
                }

                var kh = ObjKH_ForUpdate();
                if (kh == null)
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin!");
                    return;
                }

                // 1) Update thông tin khách hàng
                ql.Update(kh);

                // 2) Khách được đổi mật khẩu
                if (_isKhachHang)
                {
                    string newPass = txtMatKhau.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(newPass) && newPass != _oldPassword)
                    {
                        bool ok = UpdatePasswordForCurrentUser(newPass);
                        if (!ok)
                        {
                            MessageBox.Show("Đổi mật khẩu thất bại (không tìm thấy tài khoản hoặc lỗi lưu dữ liệu).",
                                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            _oldPassword = newPass;
                        }
                    }
                }

                MessageBox.Show("Sửa khách hàng thành công!");
                LoadDataGridView();

                if (_isKhachHang)
                    FillMyInfoToTextbox();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteKH_Click(object sender, EventArgs e)
        {
            if (_isKhachHang)
            {
                MessageBox.Show("Bạn không có quyền xóa!");
                return;
            }

            try
            {
                if (txtMaKH.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                    return;
                }

                int maKH = int.Parse(txtMaKH.Text.Trim());
                string tentk = txtTaiKhoan.Text.Trim();

                ql.Delete(maKH);
                if (tentk != "") qltk.DeleteTaiKhoan(tentk);

                MessageBox.Show("Xóa khách hàng thành công!");
                LoadDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (_isKhachHang) return;

            try
            {
                string key = txtTimKiem.Text.Trim();
                if (key == "" || key == "Tìm kiếm" || key == "    Tìm kiếm")
                {
                    LoadDataGridView();
                    return;
                }

                var list = dal.Search(key);
                if (list.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng nào!");
                    return;
                }

                dtgrvHienThiListKH.DataSource = list.Select(x => new
                {
                    x.MaKH,
                    x.TenKH,
                    x.SDT,
                    x.DiaChi,
                    x.Tentk
                }).ToList();

                dtgrvHienThiListKH.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (_isKhachHang) return;

            if (txtTimKiem.Text == "    Tìm kiếm")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (_isKhachHang) return;

            if (txtTimKiem.Text.Trim() == "")
            {
                txtTimKiem.Text = "    Tìm kiếm";
                txtTimKiem.ForeColor = Color.DarkGray;
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (_isKhachHang) return;

            try
            {
                XuatExcel xuatExcel = new XuatExcel();
                string[] tieude = { "Mã KH", "Họ Tên", "SĐT", "Địa chỉ", "Tài khoản" };
                xuatExcel.ExportToExcel(dtgrvHienThiListKH, "Danh Sách Khách Hàng", tieude, "danhsachkhachhang.xlsx");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
