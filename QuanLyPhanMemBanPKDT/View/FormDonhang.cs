using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhanMemBanPKDT.Business;
using QuanLyPhanMemBanPKDT.DataAcsess;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;



using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyPhanMemBanPKDT.View
{
    public partial class FormDonhang : Form

    {
        NhanVienBUS qlnv = new NhanVienBUS();
        KhoHangBUS qlkh = new KhoHangBUS();
        DonHangBUS qldh = new DonHangBUS();
        SanPhamBUS qlsp = new SanPhamBUS();


        public FormDonhang()
        {
            InitializeComponent();
        }

        public string ReturnMaSP(string Thongtin)
        {
            string[] parts = Thongtin.Split('|');
            string MaSP = parts[0].Trim();
            return MaSP;
        }
        public bool TestTextBox()
        {
            if (txtMaDH.Text == "" || txtTenKH.Text == "" && txtDiaChi.Text == "" || txtSDTKH.Text == "" || cboMaNV.Text == "")
            {
                return false;
            }
            return true;
        }
        public DonHang GetDataTextBox()
        {
            DonHang dhnew = new DonHang();
            if (TestTextBox())
            {
                dhnew.MaDH = txtMaDH.Text;
                dhnew.TenKH = txtTenKH.Text;
                dhnew.SDTKH = txtSDTKH.Text;
                dhnew.DiaChi = txtDiaChi.Text;
                dhnew.MaNV = cboMaNV.Text;
                dhnew.NgayMua = dateTimePicker1.Value;
                return dhnew;
            }
            else
            {

                return null;
            }

        }
        public List<ChiTietDonHang> listctdh = new List<ChiTietDonHang>();
        public List<ObjectSP> listctsp = new List<ObjectSP>();


        public ObjectSP LaydulieuSP(string soluong)
        {
            string ma = ReturnMaSP(cboSanPham.Text);

            var chitietSP = qlsp.GetListSP().ToList().Find(s => s.MaSP == ma);
            if (chitietSP == null) return null;

            double giaHienTai = qlsp.GetGiaBanHienTai(ma); // giá có ưu đãi nếu đang chạy

            ObjectSP a = new ObjectSP();
            a.MaSP = chitietSP.MaSP;
            a.TenSP = chitietSP.TenSP;
            a.Soluong = int.Parse(soluong);
            a.Giaban = giaHienTai;                         // dùng giá hiện tại
            a.Thanhtien = a.Soluong * a.Giaban;
            return a;
        }
        public void GetDSNV()
        {
            var listMaNV = qlnv.GetListNV().ToList().Select(s => s.MaNV);
            foreach (var nv in listMaNV)
            {
                cboMaNV.Items.Add(nv);
            }

        }
        public void GetSPTrongKho()
        {
            var listSP = qlkh.GetAllSP().ToList().Select(s => s.MaSP + " | " + s.TenSP + " | Số lượng còn:" + s.Soluong).ToList();
            foreach (var x in listSP)
            {
                cboSanPham.Items.Add(x);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void vbButton2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void FormDonhang_Load(object sender, EventArgs e)
        {
            GetDSNV();
            GetSPTrongKho();

            txtMaDH.ReadOnly = true;              // khóa nhập tay
            txtMaDH.Text = qldh.TaoMaDonHangOffline();  // tự sinh mã
        }


        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboSanPham_SelectedValueChanged(object sender, EventArgs e)
        {

        }



        private void btnThemSP_Click(object sender, EventArgs e)
        {
            try
            {

                if (cboSanPham.Text != null && txtSoluong.Text != null)
                {
                    if (LaydulieuSP(txtSoluong.Text) != null)
                    {
                        if (txtMaDH.Text != "")

                        {
                            var lispKho = qlkh.GetAllSP();
                            var a = LaydulieuSP(txtSoluong.Text);
                            ChiTietDonHang b = new ChiTietDonHang();
                            b.MaDH = txtMaDH.Text;
                            b.MaSP = a.MaSP;
                            b.SoLuong = a.Soluong;
                            b.DonGia = a.Thanhtien;

                            ObjectSP c = new ObjectSP();//Tạo đội tượng sản phẩm để thêm danh vào danh sách sản phẩm và xuaát hóa đơn
                            c.MaSP = a.MaSP;
                            c.TenSP = a.TenSP;
                            c.Soluong = a.Soluong;
                            c.Giaban = a.Giaban;
                            c.Thanhtien = a.Thanhtien;
                            if (int.Parse(txtSoluong.Text) > 0)
                            {
                                if (lispKho.Find(s => s.MaSP == a.MaSP).Soluong >= int.Parse(txtSoluong.Text))
                                {
                                    dtgrvHienThiListSPChon.Rows.Add(a.MaSP, a.TenSP, a.Soluong, a.Giaban, a.Thanhtien);
                                    dtgrvHienThiListSPChon.Visible = true;
                                    dtgrvHienThiListSPChon.BringToFront();

                                   

                                    listctdh.Add(b);
                                    listctsp.Add(c);
                                    MessageBox.Show("Thêm thành công đơn hàng vào giỏ !");
                                }
                                else
                                {
                                    MessageBox.Show("Số lượng mua phải bé hơn số lượng tồn trong kho");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Số lượng mua phải là số dương");
                            }


                        }
                        else
                        {
                            MessageBox.Show("Hãy nhập đầy đủ thông tin đơn hàng trước khi chọn sản phẩm");
                        }

                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chỉ chọn sản phẩm có sẵn trong kho", "Thông báo");
                    }
                }
            }
            catch { MessageBox.Show("Số lượng sản phẩm phải là kiểu int", "Thông báo"); }
        }
        public class Inhoadon
        {
            static public DonHang dh;
            static public List<ObjectSP> listsp;
        }




        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell = null;
        }

        private void dtgrvHienThiListSPChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dtgrvHienThiListSPChon.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Chưa chọn sản phẩm nào !");
                return;
            }

            // lấy đúng dòng đang chọn
            DataGridViewRow selectedRow = dtgrvHienThiListSPChon.SelectedRows[0];

            // lấy MaSP trước khi remove
            string masp = selectedRow.Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(masp))
            {
                MessageBox.Show("Không lấy được Mã SP của dòng đang chọn!");
                return;
            }

            // remove trong list trước (an toàn)
            var spObj = listctsp.FirstOrDefault(s => s.MaSP == masp);
            if (spObj != null) listctsp.Remove(spObj);

            var spCt = listctdh.FirstOrDefault(s => s.MaSP == masp);
            if (spCt != null) listctdh.Remove(spCt);

            // cuối cùng mới remove row
            dtgrvHienThiListSPChon.Rows.Remove(selectedRow);

            MessageBox.Show("Xóa thành công khỏi giỏ hàng");
        }


        private void btnTaoDonHang_Click_1(object sender, EventArgs e)
        {
            // Nếu đang dùng mã tự động thì đảm bảo luôn có mã
            if (string.IsNullOrWhiteSpace(txtMaDH.Text))
                txtMaDH.Text = qldh.TaoMaDonHangOffline(); // nhớ đã tạo hàm này trong DonHangBUS

            var dh = GetDataTextBox();
            if (dh == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu");
                return;
            }

            if (!CheckNVcbb())
            {
                MessageBox.Show("Chỉ chọn nhân viên đang làm việc tại cửa hàng !");
                return;
            }

            if (listctdh.Count < 1)
            {
                MessageBox.Show("Chưa có sản phẩm nào");
                return;
            }

            // Thêm đơn hàng
            if (!qldh.AddDH(dh))
            {
                // bị trùng mã -> sinh mã mới (tránh trùng theo giây)
                txtMaDH.Text = qldh.TaoMaDonHangOffline();
                MessageBox.Show("Mã đơn hàng bị trùng, hệ thống đã tạo mã mới. Bấm tạo đơn lại.");
                return;
            }

            // Thêm chi tiết + trừ kho
            foreach (var x in listctdh)
            {
                qldh.AddChiTietDH(x);
                qlkh.GiamSoLuongQL(x.MaSP, (int)x.SoLuong);
            }

            btnXemchitiet.Visible = true;
            btnXuatHoadon.Visible = true;
            MessageBox.Show("Thêm thành công đơn hàng");

            listctdh.Clear();
        }


        private void vbButton1_Click(object sender, EventArgs e)
        {
            txtDiaChi.Text = "";
            txtSDTKH.Text = "";
            txtSoluong.Text = "";
            txtTenKH.Text = "";
            cboMaNV.Text = "";
            cboSanPham.Text = " Chọn sản phẩm";
            cboSanPham.ForeColor = Color.DarkGray;

            //  sinh mã mới
            txtMaDH.ReadOnly = true;
            txtMaDH.Text = qldh.TaoMaDonHangOffline();

            cboMaNV.Items.Clear();
            cboSanPham.Items.Clear();
            GetDSNV();
            GetSPTrongKho();
            listctdh.Clear();
            dtgrvHienThiListSPChon.Rows.Clear();
            btnXemchitiet.Visible = false;
            btnXuatHoadon.Visible = false;
        }


        private void cboSanPham_Enter(object sender, EventArgs e)
        {
            cboSanPham.Text = "";
            cboSanPham.ForeColor = Color.Black;
        }

        private void btnXuatHoadon_Click(object sender, EventArgs e)
        {

            Inhoadon.dh = GetDataTextBox();
            Inhoadon.listsp = listctsp;
            FormXuatHoaDon a = new FormXuatHoaDon();
            a.ShowDialog();
        }

        private void btnXemchitiet_Click(object sender, EventArgs e)
        {
            // Lấy thông tin khách hàng từ các điều khiển trên form
            Inhoadon.dh = GetDataTextBox();
            Inhoadon.listsp = listctsp;
            FormChiTietDH a = new FormChiTietDH(Inhoadon.dh, Inhoadon.listsp);
            a.ShowDialog();
        }

        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHuyDH_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (txtMaDH.Text != "")
                {
                    var listAllCTDH = qldh.getALLCTDH(txtMaDH.Text);
                    if (qldh.DeleteCTDH(txtMaDH.Text))
                    {
                        qldh.DeleteDH(txtMaDH.Text);
                        //Cập nhật lại số lượng sản phẩm
                        if (listAllCTDH.Count > 0)
                        {
                            foreach (var i in listAllCTDH)
                            {
                                qlkh.TangSoLuongQL(i.MaSP, (int)i.Soluong);


                            }
                            MessageBox.Show("Xóa đơn hàng thành công !", "Thông báo", MessageBoxButtons.OK);
                        }
                        else
                        {
                            MessageBox.Show("Thất bại do đơn hàng này không tìm thấy sản phẩm!", "Thông báo", MessageBoxButtons.OK);
                        }

                    }
                    else
                    {
                        MessageBox.Show("Đơn hàng không tồn tại !", "Thông báo", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("Hãy nhập mã đơn hàng cần hủy !", "Thông báo", MessageBoxButtons.OK);
                }
            }
        }
        public bool CheckNVcbb()
        {
            bool tg = false;
            var listMaNV = qlnv.GetListNV().ToList().Select(s => s.MaNV);
            foreach (var item in listMaNV)
            {
                if (cboMaNV.Text == item)
                {
                    tg = true; break;
                }
            }
            return tg;

        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
