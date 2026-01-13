using System;
using System.Linq;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormUuDai : Form
    {
        private readonly UuDaiBUS bus = new UuDaiBUS();
        private readonly QLPKDTEntities1 db = new QLPKDTEntities1();
        private bool isAdmin;

        public FormUuDai()
        {
            InitializeComponent();

            // Gắn event cho chắc
            this.Load += FormUuDai_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            dtgrvUuDai.CellClick += dtgrvUuDai_CellClick;
        }

        private void FormUuDai_Load(object sender, EventArgs e)
        {
            var role = (FormLogin.GetDataUser.phanquyen ?? "").ToLower();
            isAdmin = role.Contains("admin") || role.Contains("quản trị") || role.Contains("quan tri");

            LoadSanPhamToCombo();
            LoadPhanTram();
            LoadGrid();

            ApplyPermissionUI();

            // Chặn ngày kết thúc < ngày bắt đầu
            dtNgayKT.MinDate = dtNgayBD.Value.Date;
            dtNgayBD.ValueChanged += (s, ev) =>
            {
                dtNgayKT.MinDate = dtNgayBD.Value.Date;
                if (dtNgayKT.Value.Date < dtNgayBD.Value.Date)
                    dtNgayKT.Value = dtNgayBD.Value.Date;
            };

            if (!isAdmin)
            {
                ClearInputAreaForViewOnly();
                dtgrvUuDai.ClearSelection();
            }
        }

        // Admin thao tác, nhân viên/khách hàng chỉ xem
        private void ApplyPermissionUI()
        {
            bool canEdit = isAdmin;

            panel1.Visible = canEdit;
            groupBox1.Visible = canEdit;

            dtgrvUuDai.ReadOnly = true;
            dtgrvUuDai.AllowUserToAddRows = false;
            dtgrvUuDai.AllowUserToDeleteRows = false;
            dtgrvUuDai.MultiSelect = false;
            dtgrvUuDai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ClearInputAreaForViewOnly()
        {
            txtMaUD.Text = "";

            if (cboSanPham.Items.Count > 0) cboSanPham.SelectedIndex = -1;
            if (cbbKieuGiam.Items.Count > 0) cbbKieuGiam.SelectedIndex = -1;

            dtNgayBD.Value = DateTime.Now;
            dtNgayKT.Value = DateTime.Now;
        }

        private void LoadSanPhamToCombo()
        {
            var sp = db.SanPham
                .Select(x => new
                {
                    x.MaSP,
                    Display = x.MaSP + " - " + x.TenSP
                })
                .ToList();

            cboSanPham.DataSource = sp;
            cboSanPham.DisplayMember = "Display";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.SelectedIndex = sp.Count > 0 ? 0 : -1;
        }

        // Combo % giảm 10..70
        private void LoadPhanTram()
        {
            cbbKieuGiam.Items.Clear();
            for (int i = 10; i <= 70; i += 10)
                cbbKieuGiam.Items.Add(i);

            cbbKieuGiam.SelectedIndex = cbbKieuGiam.Items.Count > 0 ? 0 : -1;
        }

        private void LoadGrid()
        {
            dtgrvUuDai.DataSource = bus.GetUuDaiView();
            dtgrvUuDai.CurrentCell = null;
            dtgrvUuDai.ClearSelection();

            // Đổi tên cột để đúng nghĩa mới (GiaTriGiam = giá sau giảm)
            if (dtgrvUuDai.Columns["GiaTriGiam"] != null)
                dtgrvUuDai.Columns["GiaTriGiam"].HeaderText = "Giá sau giảm";

            // Format tiền (nếu bạn muốn)
            if (dtgrvUuDai.Columns["GiaBan"] != null)
                dtgrvUuDai.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            if (dtgrvUuDai.Columns["GiaTriGiam"] != null)
                dtgrvUuDai.Columns["GiaTriGiam"].DefaultCellStyle.Format = "N0";
        }

        private void ResetForm()
        {
            txtMaUD.Text = "";
            if (cbbKieuGiam.Items.Count > 0) cbbKieuGiam.SelectedIndex = 0;

            dtNgayBD.Value = DateTime.Now;
            dtNgayKT.Value = DateTime.Now;

            LoadGrid();
        }

        // ===================== PHẦN SỬA LOGIC GIÁ TRỊ GIẢM =====================

        // Lấy giá bán theo MaSP
        // Lấy giá bán theo MaSP (tự dò tên cột giá trong entity SanPham)
        private decimal GetGiaBanByMaSP(string maSP)
        {
            var sp = db.SanPham.FirstOrDefault(x => x.MaSP == maSP);
            if (sp == null) return -1;

            var t = sp.GetType();

            // Ưu tiên các property có tên giống "giá bán" / "đơn giá" (không phải giá nhập)
            var candidates = t.GetProperties()
                .Where(p =>
                    p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?) ||
                    p.PropertyType == typeof(double) || p.PropertyType == typeof(double?) ||
                    p.PropertyType == typeof(float) || p.PropertyType == typeof(float?) ||
                    p.PropertyType == typeof(int) || p.PropertyType == typeof(int?) ||
                    p.PropertyType == typeof(long) || p.PropertyType == typeof(long?)
                )
                .Where(p =>
                {
                    string name = p.Name.ToLower();
                    bool containsGia = name.Contains("gia") || name.Contains("dongia") || name.Contains("don_gia");
                    bool isGiaNhap = name.Contains("nhap");               // loại giá nhập
                    bool likelyGiaBan = name.Contains("ban") || name.Contains("sell") || name.Contains("dongia");
                    return containsGia && !isGiaNhap && (likelyGiaBan || name == "gia");
                })
                .ToList();

            foreach (var p in candidates)
            {
                var val = p.GetValue(sp, null);
                if (val == null) continue;
                try
                {
                    var price = Convert.ToDecimal(val);
                    if (price > 0) return price;
                }
                catch { }
            }

            // Nếu vẫn không thấy, bạn có thể tạm thời show ra để biết entity có những field nào
            // MessageBox.Show(string.Join(", ", t.GetProperties().Select(x => x.Name)));

            return -1;
        }



        private UuDai BuildObj(bool includeId)
        {
            if (cboSanPham.SelectedValue == null) return null;
            if (cbbKieuGiam.SelectedItem == null) return null;

            string maSP = cboSanPham.SelectedValue.ToString();
            int phanTram = Convert.ToInt32(cbbKieuGiam.SelectedItem); // 10..70

            decimal giaBan = GetGiaBanByMaSP(maSP);
            if (giaBan <= 0)
            {
                MessageBox.Show("Không lấy được Giá bán của sản phẩm " + maSP +
                                ". Hãy kiểm tra tên cột giá trong bảng SanPham/EDMX.");
                return null;
            }


            decimal giaSauGiam = CalcGiaSauGiam(giaBan, phanTram);

            var ud = new UuDai
            {
                MaSP = maSP,

                // CHỖ SỬA: GiaTriGiam giờ là GIÁ SAU GIẢM
                GiaTriGiam = giaSauGiam,

                NgayBD = dtNgayBD.Value.Date,
                NgayKT = dtNgayKT.Value.Date,
                TrangThai = true
            };

            if (includeId)
            {
                if (!int.TryParse(txtMaUD.Text.Trim(), out int maUD)) return null;
                ud.MaUD = maUD;
            }

            return ud;
        }

        // =====================================================================

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            var ud = BuildObj(false);
            if (ud == null)
            {
                MessageBox.Show("Nhập chưa đúng dữ liệu ưu đãi!");
                return;
            }

            // chặn trùng ưu đãi đang bật theo MaSP
            var exists = bus.FindActiveByMaSP(ud.MaSP);
            if (exists != null)
            {
                MessageBox.Show("Sản phẩm này đã có ưu đãi đang hoạt động. Hãy sửa hoặc xóa ưu đãi cũ.");
                return;
            }

            bus.Add(ud);
            MessageBox.Show("Thêm ưu đãi thành công!");
            LoadGrid();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            var ud = BuildObj(true);
            if (ud == null)
            {
                MessageBox.Show("Chọn 1 ưu đãi và nhập đúng dữ liệu!");
                return;
            }

            bus.Update(ud);
            MessageBox.Show("Sửa ưu đãi thành công!");
            LoadGrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                MessageBox.Show("Bạn không có quyền thao tác chức năng này!");
                return;
            }

            if (!int.TryParse(txtMaUD.Text.Trim(), out int maUD))
            {
                MessageBox.Show("Chọn ưu đãi cần xóa!");
                return;
            }

            bus.Delete(maUD);
            MessageBox.Show("Xóa ưu đãi thành công!");
            LoadGrid();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
            {
                LoadGrid();
                return;
            }

            ResetForm();
        }

        private void dtgrvUuDai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Nhân viên/khách hàng: chỉ highlight, không đổ input
            if (!isAdmin) return;

            txtMaUD.Text = dtgrvUuDai.Rows[e.RowIndex].Cells["MaUD"].Value?.ToString();

            var maSP = dtgrvUuDai.Rows[e.RowIndex].Cells["MaSP"].Value?.ToString();
            if (!string.IsNullOrEmpty(maSP))
                cboSanPham.SelectedValue = maSP;

            // Vì GiaTriGiam giờ là GIÁ SAU GIẢM → tính ngược % để set combobox
            decimal giaBan = 0m;
            if (dtgrvUuDai.Columns["GiaBan"] != null &&
                dtgrvUuDai.Rows[e.RowIndex].Cells["GiaBan"].Value != null)
            {
                giaBan = Convert.ToDecimal(dtgrvUuDai.Rows[e.RowIndex].Cells["GiaBan"].Value);
            }
            else if (!string.IsNullOrEmpty(maSP))
            {
                giaBan = GetGiaBanByMaSP(maSP);
            }

            decimal giaSauGiam = 0m;
            if (dtgrvUuDai.Rows[e.RowIndex].Cells["GiaTriGiam"].Value != null)
            {
                giaSauGiam = Convert.ToDecimal(dtgrvUuDai.Rows[e.RowIndex].Cells["GiaTriGiam"].Value);
            }

            if (giaBan > 0 && giaSauGiam > 0)
            {
                decimal phanTramThuc = (1m - (giaSauGiam / giaBan)) * 100m;

                // Chọn % gần nhất trong list 10..70
                int phanTramGanNhat = cbbKieuGiam.Items
                    .Cast<int>()
                    .OrderBy(x => Math.Abs(x - phanTramThuc))
                    .FirstOrDefault();

                cbbKieuGiam.SelectedItem = phanTramGanNhat;
            }
            else
            {
                // fallback
                if (cbbKieuGiam.Items.Count > 0) cbbKieuGiam.SelectedIndex = 0;
            }

            if (dtgrvUuDai.Rows[e.RowIndex].Cells["NgayBD"].Value != null)
                dtNgayBD.Value = Convert.ToDateTime(dtgrvUuDai.Rows[e.RowIndex].Cells["NgayBD"].Value);

            if (dtgrvUuDai.Rows[e.RowIndex].Cells["NgayKT"].Value != null)
                dtNgayKT.Value = Convert.ToDateTime(dtgrvUuDai.Rows[e.RowIndex].Cells["NgayKT"].Value);
        }
        // Tính giá sau giảm từ giá bán và % giảm
        private decimal CalcGiaSauGiam(decimal giaBan, int phanTram)
        {
            decimal giaSau = giaBan * (100 - phanTram) / 100m;
            return Math.Round(giaSau, 0); // làm tròn 0 chữ số
        }

    }
}
