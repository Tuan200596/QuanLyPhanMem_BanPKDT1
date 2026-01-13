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
    public partial class FormQuanLy : Form
    {
        private Form _activeForm;
        private Button _btnNow;

        public FormQuanLy()
        {
            InitializeComponent();

            // Nếu lỡ chưa tạo panelContent trong Designer thì tạo tự động
            if (this.Controls["panelContent"] == null)
            {
                var pnl = new Panel
                {
                    Name = "panelContent",
                    Dock = DockStyle.Fill
                };
                this.Controls.Add(pnl);
                pnl.BringToFront();
                panelButton.BringToFront();
            }

            // Auto-gán event (đỡ quên trong Designer)
            // Nếu nút tên khác (vbButton1/vbButton2) thì đổi đúng tên ở đây.
            btnNhanVien.Click -= btnNhanVien_Click;
            btnNhanVien.Click += btnNhanVien_Click;

            btnThongKe.Click -= btnThongKe_Click;
            btnThongKe.Click += btnThongKe_Click;

            _btnNow = btnNhanVien;
        }

        private void OpenChildForm(Form child)
        {
            if (_activeForm != null) _activeForm.Close();
            _activeForm = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            child.Margin = Padding.Empty;
            child.Padding = Padding.Empty;

            panelContent.Dock = DockStyle.Fill;
            panelContent.Margin = Padding.Empty;
            panelContent.Padding = Padding.Empty;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(child);
            child.BringToFront();
            child.Show();
        }


        private void ActiveColor(Button btnNew)
        {
            if (_btnNow != null) _btnNow.ForeColor = Color.White;
            _btnNow = btnNew;
            if (btnNew != null) btnNew.ForeColor = Color.DarkGreen;
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhanVien());
            ActiveColor(btnNhanVien);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongke());
            ActiveColor(btnThongKe);
        }
    }
}
