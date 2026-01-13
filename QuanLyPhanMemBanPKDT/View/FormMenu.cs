using QuanLyPhanMemBanPKDT.DataAcsess;
using QuanLyPhanMemBanPKDT.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
           

        }
        static string GetTimeNow()
        {
            DateTime date = DateTime.Now; // Lấy thời điểm hiện tại

            string dayOfWeek = date.ToString("dddd"); // Lấy thứ trong tuần
            string dayOfMonth = date.Day.ToString(); // Lấy ngày trong tháng
            string month = date.Month.ToString(); // Lấy tên của tháng
            string year = date.Year.ToString(); // Lấy năm

            return $"{dayOfWeek}, ngày {dayOfMonth}/{month}/{year}";
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        
        private Form formNow;
        private void LoadForm(Form formnew)
        {
            if (formNow != null) formNow.Close();

            formNow = formnew;
            formnew.TopLevel = false;
            formnew.FormBorderStyle = FormBorderStyle.None;
            formnew.Dock = DockStyle.Fill;

            panelBody.Controls.Clear();       // quan trọng
            panelBody.Controls.Add(formnew);

            panelBody.Tag = formnew;
            formnew.BringToFront();
            formnew.Show();
        }

        private string NormalizeRole(string roleRaw)
        {
            if (string.IsNullOrWhiteSpace(roleRaw)) return "";
            return roleRaw.Trim().ToLower();
        }

        private void ApplyRoleUI(string roleRaw)
        {
            string role = NormalizeRole(roleRaw);

            bool isAdmin = role.Contains("admin") || role.Contains("quan tri") || role.Contains("quản trị");
            bool isNhanVien = role.Contains("nhân") || role.Contains("nhan vien") || role.Contains("nhanvien");
            bool isKhachHang = role.Contains("khách") || role.Contains("khach hang") || role.Contains("khachhang");

            if (!isAdmin && !isNhanVien && !isKhachHang)
                isNhanVien = true;

            // luôn có
            btnTrangchu.Visible = true;
            btnSanPham.Visible = true;

            // ===== Admin =====
            if (isAdmin)
            {
                btnNhacc.Visible = true;
                btnAddDH.Visible = false;
                btnKhohang.Visible = true;

                // chỉ còn nút Quản Lý (NV + Thống kê nằm trong FormQuanLy)
                btnQuanLy.Visible = true;

                // nút mới
                btnUuDai.Visible = true;
                

            
                
                btnDatHangOnline.Visible = false;
                btnKhachHang.Visible = false;
            }

            // ===== Nhân viên =====
            if (isNhanVien)
            {
                btnNhacc.Visible = false;
                btnAddDH.Visible = true;
                btnKhohang.Visible = true;

                // NV không có quyền quản lý (theo logic cũ của bạn)
                btnQuanLy.Visible = false;

                btnKhachHang.Visible = true;

                btnUuDai.Visible = true;
                
                
                
                btnDatHangOnline.Visible = false;
            }

            // ===== Khách hàng =====
            if (isKhachHang)
            {
                btnNhacc.Visible = false;
                btnAddDH.Visible = false;
                btnKhohang.Visible = false;

                btnQuanLy.Visible = false;

                
                
                btnUuDai.Visible = true;
                
                btnDatHangOnline.Visible = true;

                btnKhachHang.Visible = true;
            }

            ReflowMenu();
        }
        // ===== TÙY CHỈNH MENU THEO Ý =====
        private int MENU_BTN_HEIGHT = 44;      // chiều cao mỗi nút
        private int MENU_GAP = 8;              // khoảng cách giữa 2 nút
        private int MENU_PADDING_LEFT = 36;    // giãn icon -> text (tăng lên là chữ xa icon hơn)
        private int ICON_SIZE = 26;            // đồng bộ kích thước icon
        private int MENU_LEFT_OFFSET = 0;      // muốn đẩy cả menu qua phải thì tăng (thường để 0)



        private void FormMenu_Load(object sender, EventArgs e)
        {
            this.Height = 900;
            this.Width = 1620;

            lblUserName.Text = FormLogin.GetDataUser.tentaikhoan;
            lblPhanQuyen.Text = FormLogin.GetDataUser.phanquyen;
            lblDateTime.Text = GetTimeNow();

            // GỌI Ở ĐÂY
            NormalizeMenuButtons();
            NormalizeMenuLayoutAndStyle();

            // Sau đó mới áp phân quyền (hàm này sẽ gọi ReflowMenu)
            ApplyRoleUI(lblPhanQuyen.Text);

            ButtonNow = btnTrangchu;
            ButtonNow.ForeColor = Color.DarkGreen;
        }





        private void btnLogout_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất tài khoản không  ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                FormLogin a=new FormLogin();
                a.ShowDialog();
            }
        }

        private void FormMenu_FormClosed(object sender, FormClosedEventArgs e)
        {     
                Application.Exit();            
        }
        private Button ButtonNow;
       
      
        private void ActiveColor(Button ButtonNew)
        {
            if(ButtonNow!=null)
            {
                ButtonNow.ForeColor = Color.White;
                ButtonNow = ButtonNew;
                ButtonNew.ForeColor = Color.DarkGreen;

            }
        }
        private void NormalizeMenuButtons()
        {
            Control[] buttons =
            {
        btnTrangchu, btnSanPham,
        btnUuDai,  btnDatHangOnline, btnKhachHang,
        btnNhacc, btnAddDH, btnKhohang,
        btnQuanLy
    };

            foreach (var c in buttons)
            {
                if (c == null) continue;

                // Nếu bạn dùng CustomButton.VBButton thì vẫn là Button kế thừa -> cast được
                var b = c as Button;
                if (b == null) continue;

                if (b.Parent != panel1) b.Parent = panel1;

                // Đồng bộ size / vị trí cơ bản
                b.Dock = DockStyle.None;
                b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                b.Height = MENU_BTN_HEIGHT;
                b.Width = btnTrangchu.Width;
                b.Left = btnTrangchu.Left + MENU_LEFT_OFFSET;

                // Căn icon và text thẳng hàng + giãn theo ý
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextAlign = ContentAlignment.MiddleLeft;

                // GIÃN ICON - TEXT (chỉnh MENU_PADDING_LEFT)
                b.Padding = new Padding(MENU_PADDING_LEFT, 0, 0, 0);

                // Đồng bộ icon size (tránh icon mỗi nút 1 kiểu)
                if (b.Image != null)
                    b.Image = ResizeImage(b.Image, ICON_SIZE, ICON_SIZE);
            }
        }




        
        private void NormalizeMenuLayoutAndStyle()
        {
            panel1.AutoScroll = true;

            var buttons = new Button[]
            {
        btnTrangchu, btnSanPham, btnUuDai, 
        btnNhacc, btnAddDH, btnKhohang, btnKhachHang, btnQuanLy,
         btnDatHangOnline
            };

            foreach (var b in buttons)
            {
                if (b == null) continue;

                // ép text về 1 dòng
                if (!string.IsNullOrEmpty(b.Text))
                    b.Text = b.Text.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Trim();

                // đồng bộ size
                b.AutoSize = false;
                b.Height = 50;
                b.Width = btnTrangchu.Width;
                b.Left = btnTrangchu.Left;

                // icon + text cùng 1 cột
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(18, 0, 0, 0);

                b.AutoEllipsis = true;

                // icon cùng size
                if (b.Image != null)
                    b.Image = ResizeImage(b.Image, 26, 26);

                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
            }
        }

        private Image ResizeImage(Image img, int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, width, height);
            }
            return bmp;
        }




        private void ReflowMenu()
        {
            panel1.SuspendLayout();
            try
            {
                int left = btnTrangchu.Left + MENU_LEFT_OFFSET;
                int top = btnTrangchu.Top;
                int gap = MENU_GAP;

                Control[] buttons =
                {
            btnTrangchu,
            btnSanPham,

            // nhóm khách hàng
           
           
            btnUuDai,
            
            btnDatHangOnline,

            // nhóm nhân viên
            btnKhachHang,

            // hệ thống cũ
            btnNhacc,
            btnAddDH,
            btnKhohang,

            // quản lý
            btnQuanLy
        };

                foreach (var c in buttons)
                {
                    if (c == null || !c.Visible) continue;

                    var b = c as Button;
                    if (b == null) continue;

                    b.Dock = DockStyle.None;
                    b.Left = left;
                    b.Top = top;
                    b.Width = btnTrangchu.Width;
                    b.Height = MENU_BTN_HEIGHT;

                    top += b.Height + gap;
                }
            }
            finally
            {
                panel1.ResumeLayout(true);
            }
        }




        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            panelBody.Controls.Clear();
            
            ActiveColor(btnTrangchu);
        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FormSanPham a=new FormSanPham();
            LoadForm(a);
            ActiveColor(btnSanPham);
        }
       

        private void btnNhacc_Click(object sender, EventArgs e)
        {
            FormNhaCC a = new FormNhaCC();
            LoadForm(a);
            ActiveColor(btnNhacc);
        }

        private void btnAddDH_Click(object sender, EventArgs e)
        {
            FormDonhang a = new FormDonhang();
            LoadForm(a);
            ActiveColor(btnAddDH);
        }

        private void btnKhohang_Click(object sender, EventArgs e)
        {
            FormKhoHang a = new FormKhoHang();
            LoadForm(a);
            ActiveColor(btnKhohang);
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblUserName_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblPhanQuyen_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTTCaNhan_Click(object sender, EventArgs e)
        {

        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            LoadForm(new FormQuanLy());
            ActiveColor(btnQuanLy);
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            LoadForm(new FormKhachHang());
            ActiveColor(btnKhachHang);
        }

        private void btnUuDai_Click(object sender, EventArgs e)
        {
            LoadForm(new FormUuDai());
            ActiveColor(btnUuDai);
        }

        private void btnDatHangOnline_Click(object sender, EventArgs e)
        {
            LoadForm(new FormDatHangOnline());
            ActiveColor(btnDatHangOnline);
        }
    }
}
