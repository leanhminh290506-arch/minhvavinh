using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using QuanLyHoSoBenhNhan.BUS;
using QuanLyHoSoBenhNhan.DTO;

namespace QuanLyHoSoBenhNhan
{
    public partial class fLogin : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(
    IntPtr hWnd,
    int msg,
    int wParam,
    string lParam);
        public fLogin()
        {
            InitializeComponent();
        }
        private void FormLogin_Load(object sender, EventArgs e)
        {
            SendMessage(txtUsername.Handle, 0x1501, 0, "Tên đăng nhập");
            SendMessage(txtPassword.Handle, 0x1501, 0, "Mật khẩu");
            lblSlogan1.Parent = pictureBox4;
            lblSlogan1.BackColor = Color.Transparent;
            lblSlogan2.Parent = pictureBox4;
            lblSlogan2.BackColor = Color.Transparent;
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            NguoiDungBUS bus = new NguoiDungBUS();
            string message = "";

            // Form chỉ gọi duy nhất 1 hàm của BUS
            NguoiDungDTO NguoiDung = bus.DangNhap(username, password, out message);

            if (NguoiDung != null)
            {
                fMain formMain = new fMain(NguoiDung);
                this.Hide();
                formMain.ShowDialog();
                txtPassword.Clear();
                this.Show();
            }
            else
            {
                // Hiển thị thông báo lỗi mà BUS gửi về
                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            fCheckemail checkemail = new fCheckemail();
            this.Hide();
            checkemail.ShowDialog();
            this.Show();
        }
    }
}
