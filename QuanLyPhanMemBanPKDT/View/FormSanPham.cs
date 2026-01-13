using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormSanPham : Form
    {
        SanPhamBUS ql = new SanPhamBUS();
        NCCBUS ncc = new NCCBUS();
        List<NhaCC> listncc;
        List<SanPham> listSP;

        private bool isAdmin;        // admin full quyền
        private bool isViewOnly;     // nhân viên/khách hàng chỉ xem
        private bool canSeeGiaNhap;  // CHỈ ADMIN mới được thấy giá nhập

        private dynamic GetDSNCC()
        {
            listncc = ncc.GetList();
            var returnMaNCC = listncc.Select(s => s.MaNCC).ToList();
            return returnMaNCC;
        }

        private void LoadComboBoxNCC()
        {
            cbbNCC.Items.Clear();
            foreach (var x in GetDSNCC())
            {
                cbbNCC.Items.Add(x);
            }
        }

        public FormSanPham()
        {
            InitializeComponent();
        }

        private void FormSanPham_Load(object sender, EventArgs e)
        {
            // Xác định quyền
            var role = (FormLogin.GetDataUser.phanquyen ?? "").Trim().ToLower();
            isAdmin = role.Contains("admin") || role.Contains("quản trị") || role.Contains("quan tri");
            isViewOnly = !isAdmin;         // nhân viên + khách hàng chỉ xem
            canSeeGiaNhap = isAdmin;       // nhân viên + khách hàng không thấy giá nhập

            LoadComboBoxNCC();
            LoadDataGridView();

            // Áp quyền sau khi form đã init
            this.BeginInvoke(new Action(() =>
            {
                ApplyPermissionUI();
                HideGiaNhapEverywhereIfNeeded();
            }));
        }

        // =========================
        // DATA (Ẩn/Hiện giá nhập theo quyền)
        // =========================
        public dynamic GetListSP()
        {
            listSP = ql.GetListSP().ToList();

            // Admin: thấy cả giá nhập
            if (canSeeGiaNhap)
            {
                return listSP.Select(p => new
                {
                    p.MaSP,
                    p.MaNCC,
                    p.HangSP,
                    p.TenSP,
                    p.TheLoai,
                    p.XuatXu,
                    p.Giaban,
                    p.GiaNhap
                }).ToList();
            }

            // Nhân viên/Khách hàng: KHÔNG có giá nhập
            return listSP.Select(p => new
            {
                p.MaSP,
                p.MaNCC,
                p.HangSP,
                p.TenSP,
                p.TheLoai,
                p.XuatXu,
                p.Giaban
            }).ToList();
        }

        public void LoadDataGridView()
        {
            dtgrvHienThiListSP.DataSource = GetListSP();
            HideGiaNhapColumnIfNeeded();
        }

        // =========================
        // PHÂN QUYỀN UI
        // =========================
        private void ApplyPermissionUI()
        {
            // Ẩn "Giá nhập" cho nhân viên + khách hàng (và cả khi sau này bạn cho nhân viên sửa, vẫn không thấy giá nhập)
            HideGiaNhapInputIfNeeded();

            if (!isViewOnly) // Admin => giữ nguyên giao diện
            {
                dtgrvHienThiListSP.ReadOnly = true;
                dtgrvHienThiListSP.AllowUserToAddRows = false;
                dtgrvHienThiListSP.AllowUserToDeleteRows = false;
                dtgrvHienThiListSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dtgrvHienThiListSP.MultiSelect = false;
                return;
            }

            // ViewOnly (Nhân viên + Khách hàng): ẩn tính năng không dùng
            btnAddNV.Visible = false;       // Thêm
            btnReplaceNV.Visible = false;   // Sửa
            btnDeleteNV.Visible = false;    // Xóa
            btnReset.Visible = false;       // Reset (nếu bạn dùng btnReset)

            // Ẩn hẳn "Thông tin sản phẩm"
            groupBox1.Visible = false;

            // Giữ lại tìm kiếm + danh sách
            Control listContainer = dtgrvHienThiListSP.Parent;

            var oldSearch = listContainer.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Name == "panelSearch_ViewOnly");
            if (oldSearch != null) listContainer.Controls.Remove(oldSearch);

            Panel panelSearch = new Panel
            {
                Name = "panelSearch_ViewOnly",
                Height = txtTimKiem.Height + 12,
                Dock = DockStyle.Top,
                BackColor = listContainer.BackColor
            };

            MoveControlToParent(txtTimKiem, panelSearch);
            MoveControlToParent(btnTimkiem, panelSearch);

            txtTimKiem.Left = 10;
            txtTimKiem.Top = (panelSearch.Height - txtTimKiem.Height) / 2;

            btnTimkiem.Left = txtTimKiem.Right + 10;
            btnTimkiem.Top = (panelSearch.Height - btnTimkiem.Height) / 2;

            listContainer.Controls.Add(panelSearch);
            panelSearch.BringToFront();

            dtgrvHienThiListSP.Dock = DockStyle.Fill;
            dtgrvHienThiListSP.BringToFront();

            dtgrvHienThiListSP.ReadOnly = true;
            dtgrvHienThiListSP.AllowUserToAddRows = false;
            dtgrvHienThiListSP.AllowUserToDeleteRows = false;
            dtgrvHienThiListSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgrvHienThiListSP.MultiSelect = false;

            ClearInputArea();
        }

        // Ẩn input giá nhập + label giá nhập cho nhân viên/khách hàng
        private void HideGiaNhapInputIfNeeded()
        {
            if (canSeeGiaNhap) return;

            if (txtGiaNhap != null) txtGiaNhap.Visible = false;
            if (labelGiaNhap != null) labelGiaNhap.Visible = false;

            // Nếu bạn có đơn vị tiền/label khác cho giá nhập thì ẩn thêm tại đây (nếu có)
            // vd: if (lblDonViGiaNhap != null) lblDonViGiaNhap.Visible = false;
        }

        // Ẩn cột giá nhập trên DataGridView
        private void HideGiaNhapColumnIfNeeded()
        {
            if (canSeeGiaNhap) return;

            // Nếu DataSource không có GiaNhap thì Columns["GiaNhap"] sẽ null -> an toàn
            if (dtgrvHienThiListSP.Columns.Contains("GiaNhap"))
                dtgrvHienThiListSP.Columns["GiaNhap"].Visible = false;

            // Trường hợp cột có HeaderText là "Giá nhập" (do bạn đặt tay)
            foreach (DataGridViewColumn col in dtgrvHienThiListSP.Columns)
            {
                if ((col.Name ?? "").Trim().Equals("GiaNhap", StringComparison.OrdinalIgnoreCase)
                    || (col.DataPropertyName ?? "").Trim().Equals("GiaNhap", StringComparison.OrdinalIgnoreCase)
                    || (col.HeaderText ?? "").Trim().ToLower().Contains("giá nhập")
                    || (col.HeaderText ?? "").Trim().ToLower().Contains("gia nhap"))
                {
                    col.Visible = false;
                }
            }
        }

        // Gom lại để gọi 1 lần sau ApplyPermissionUI
        private void HideGiaNhapEverywhereIfNeeded()
        {
            HideGiaNhapInputIfNeeded();
            HideGiaNhapColumnIfNeeded();
        }

        private void ClearInputArea()
        {
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            txtGiaBan.Text = "";

            // nếu không được xem giá nhập thì không cần set text (nhưng set cũng không sao)
            if (txtGiaNhap != null) txtGiaNhap.Text = "";

            cbbNCC.Text = "  Chọn nhà cung cấp";
            cbbHangSP.Text = "  Chọn hãng sản phẩm";
            cbbXuatxu.Text = "  Chọn xuất xứ";
            cbbTheloai.Text = "Chọn thể loại";
        }

        private void MoveControlToParent(Control c, Control newParent)
        {
            if (c == null || newParent == null) return;
            if (c.Parent == newParent) return;

            Point screenPos = c.Parent.PointToScreen(c.Location);
            Point newPos = newParent.PointToClient(screenPos);

            c.Parent.Controls.Remove(c);
            newParent.Controls.Add(c);
            c.Location = newPos;
            c.BringToFront();
        }

        // =========================
        // LOGIC CŨ (có chỉnh nhẹ để không bắt buộc giá nhập khi không được thấy)
        // =========================
        public bool CheckTextBox()
        {
            bool baseOk =
                txtMaSP.Text != "" &&
                cbbNCC.Text != "  Chọn nhà cung cấp" &&
                cbbHangSP.Text != "  Chọn hãng sản phẩm" &&
                cbbXuatxu.Text != "  Chọn xuất xứ" &&
                cbbTheloai.Text != "Chọn thể loại" &&
                txtGiaBan.Text != "";

            if (!baseOk) return false;

            //  Chỉ admin mới bắt buộc nhập giá nhập
            if (canSeeGiaNhap)
                return txtGiaNhap.Text != "";

            return true;
        }

        public SanPham ObjectSP()
        {
            SanPham sp = new SanPham();
            if (CheckTextBox())
            {
                sp.MaSP = txtMaSP.Text;
                sp.Giaban = float.Parse(txtGiaBan.Text);

                // admin mới set GiaNhap
                if (canSeeGiaNhap)
                    sp.GiaNhap = float.Parse(txtGiaNhap.Text);

                sp.MaNCC = cbbNCC.Text;
                sp.XuatXu = cbbXuatxu.Text;
                sp.TheLoai = cbbTheloai.Text;
                sp.HangSP = cbbHangSP.Text;
                sp.TenSP = txtTenSP.Text;
                return sp;
            }

            return null;
        }

        // =========================
        // CHẶN THAO TÁC THEO QUYỀN
        // =========================
        private void btnAddNV_Click(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            if (ObjectSP() != null)
            {
                SanPham a = ObjectSP();
                if (checkItemCombobox())
                {
                    if (ql.AddSP(a))
                    {
                        listSP.Add(a);
                        LoadDataGridView();
                        MessageBox.Show("Thêm sản phẩm thành công !");
                    }
                    else
                    {
                        MessageBox.Show("Mã sản phẩm này đã tồn tại !");
                    }
                }
                else
                {
                    MessageBox.Show("Chỉ chọn dữ liệu nhà cung cấp có trong cửa hàng !");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu !");
            }
        }

        private void btnDeleteNV_Click(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            if (txtMaSP.Text != "")
            {
                if (!ql.KiemTraKhoaNgoai(txtMaSP.Text))
                {
                    if (ql.DeleteSP(txtMaSP.Text))
                    {
                        var sp = listSP.FirstOrDefault(s => s.MaSP == txtMaSP.Text);
                        if (sp != null) listSP.Remove(sp);

                        LoadDataGridView();
                        MessageBox.Show("Xóa sản phẩm thành công !");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm cần xóa !");
                    }
                }
                else
                {
                    MessageBox.Show("Sản phẩm này đang là khóa ngoại của bảng khác nên không thể xóa vào lúc này !");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm cần xóa !");
            }
        }

        private void btnReplaceNV_Click(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            try
            {
                if (ObjectSP() != null)
                {
                    if (checkItemCombobox())
                    {
                        if (ql.ReplaceSP(ObjectSP()))
                        {
                            LoadDataGridView();
                            MessageBox.Show("Sửa sản phẩm thành công !");
                        }
                        else
                        {
                            MessageBox.Show("Sản phẩm này không tồn tại !");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Chỉ chọn dữ liệu nhà cung cấp có trong cửa hàng !");
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin của 1 sản phẩm !");
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi khi sửa sản phẩm !");
            }
        }

        public bool checkItemCombobox()
        {
            bool TestTG = false;

            foreach (var i in GetDSNCC())
            {
                if (cbbNCC.Text == i.ToString())
                {
                    TestTG = true;
                    break;
                }
            }

            return TestTG;
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTimKiem.Text != "")
                {
                    List<SanPham> list = ql.Insert(txtTimKiem.Text);
                    if (list.Count > 0)
                    {
                        // search cũng phải ẩn giá nhập cho nhân viên/khách hàng
                        if (canSeeGiaNhap)
                        {
                            var listTG = list.Select(p => new
                            {
                                p.MaSP,
                                p.MaNCC,
                                p.HangSP,
                                p.TenSP,
                                p.TheLoai,
                                p.XuatXu,
                                p.Giaban,
                                p.GiaNhap
                            });
                            dtgrvHienThiListSP.DataSource = listTG.ToList();
                        }
                        else
                        {
                            var listTG = list.Select(p => new
                            {
                                p.MaSP,
                                p.MaNCC,
                                p.HangSP,
                                p.TenSP,
                                p.TheLoai,
                                p.XuatXu,
                                p.Giaban
                            });
                            dtgrvHienThiListSP.DataSource = listTG.ToList();
                        }

                        HideGiaNhapColumnIfNeeded();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm nào !");
                    }
                }
                else
                {
                    MessageBox.Show("Hãy nhập từ khóa để tìm kiếm !");
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi khi tìm kiếm sản phẩm !");
            }
        }

        private void dtgrvHienThiListSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                // ViewOnly: chỉ chọn dòng, không đổ lên textbox
                if (isViewOnly) return;

                var row = dtgrvHienThiListSP.Rows[e.RowIndex];

                txtMaSP.Text = GetCellText(row, "MaSP");
                cbbNCC.Text = GetCellText(row, "MaNCC");
                cbbHangSP.Text = GetCellText(row, "HangSP");
                txtTenSP.Text = GetCellText(row, "TenSP");
                cbbTheloai.Text = GetCellText(row, "TheLoai");
                cbbXuatxu.Text = GetCellText(row, "XuatXu");
                txtGiaBan.Text = GetCellText(row, "Giaban");

                if (canSeeGiaNhap && HasColumn(dtgrvHienThiListSP, "GiaNhap"))
                    txtGiaNhap.Text = GetCellText(row, "GiaNhap");
                else
                    if (txtGiaNhap != null) txtGiaNhap.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi click sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                LoadDataGridView();
                return;
            }

            ClearInputArea();
            LoadDataGridView();
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            if (isViewOnly)
            {
                LoadDataGridView();
                return;
            }

            ClearInputArea();
            LoadDataGridView();
        }

        private void dtgrvHienThiListSP_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSP.CurrentCell = null;
            HideGiaNhapColumnIfNeeded();
        }

        // =========================
        // UI EVENTS CŨ (GIỮ NGUYÊN)
        // =========================
        private void comboBox2_Enter(object sender, EventArgs e)
        {
            if (cbbHangSP.Text == "  Chọn hãng sản phẩm")
            {
                cbbHangSP.ForeColor = Color.Black;
            }
        }

        private void cbbHangSP_Leave(object sender, EventArgs e)
        {
            if (cbbHangSP.Text == "  Chọn hãng sản phẩm")
            {
                cbbHangSP.ForeColor = Color.Gray;
            }
        }

        private void comboBox3_Enter(object sender, EventArgs e)
        {
            if (cbbTheloai.Text == "  Chọn thể loại")
            {
                cbbTheloai.ForeColor = Color.Black;
            }
        }

        private void cbbTheloai_Leave(object sender, EventArgs e)
        {
            if (cbbTheloai.Text == "  Chọn thể loại")
            {
                cbbTheloai.ForeColor = Color.Gray;
            }
        }

        private void cbbXuatxu_Enter(object sender, EventArgs e)
        {
            if (cbbXuatxu.Text == "  Chọn xuất xứ")
            {
                cbbXuatxu.ForeColor = Color.Black;
            }
        }

        private void cbbXuatxu_Leave(object sender, EventArgs e)
        {
            if (cbbXuatxu.Text == "  Chọn xuất xứ")
            {
                cbbXuatxu.ForeColor = Color.Gray;
            }
        }

        private void cbbNCC_Enter(object sender, EventArgs e)
        {
            if (cbbNCC.Text == "  Chọn nhà cung cấp")
            {
                cbbNCC.ForeColor = Color.Black;
            }
        }

        private void cbbNCC_Leave(object sender, EventArgs e)
        {
            if (cbbNCC.Text == "  Chọn nhà cung cấp")
            {
                cbbNCC.ForeColor = Color.Gray;
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "    Tìm kiếm")
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "")
            {
                txtTimKiem.Text = "    Tìm kiếm";
                txtTimKiem.ForeColor = Color.DarkGray;
            }
        }

        private void dtgrvHienThiListSP_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtTimKiem_TextChanged(object sender, EventArgs e) { }
        private void txtMaSP_TextChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void labelGiaNhap_Click(object sender, EventArgs e) { }
        private void txtGiaBan_TextChanged(object sender, EventArgs e) { }
        private void cbbXuatxu_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cbbHangSP_SelectedIndexChanged(object sender, EventArgs e) { }

        // =========================
        // HELPER (không dùng extension nữa)
        // =========================
        private bool HasColumn(DataGridView grid, string key)
        {
            if (grid == null || string.IsNullOrWhiteSpace(key)) return false;

            // check theo Name
            if (grid.Columns.Contains(key)) return true;

            // check theo DataPropertyName
            foreach (DataGridViewColumn col in grid.Columns)
                if (string.Equals(col.DataPropertyName, key, StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }

        private string GetCellText(DataGridViewRow row, string key)
        {
            if (row == null) return "";
            var grid = row.DataGridView;
            if (grid == null) return "";

            // ưu tiên theo Name
            if (grid.Columns.Contains(key))
                return row.Cells[key]?.Value?.ToString() ?? "";

            // fallback theo DataPropertyName
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (string.Equals(col.DataPropertyName, key, StringComparison.OrdinalIgnoreCase))
                    return row.Cells[col.Index]?.Value?.ToString() ?? "";
            }

            return "";
        }
    }
}
