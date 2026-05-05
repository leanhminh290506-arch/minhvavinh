using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHoSoBenhNhan
{
    public partial class fDoiMatKhau : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(
        IntPtr hWnd,
        int msg,
        int wParam,
        string lParam);
        public fDoiMatKhau()
        {
            InitializeComponent();
        }
        private void fDoiMatKhau_Load(object sender, EventArgs e)
        {
            SendMessage(txtMKN1.Handle, 0x1501, 0, "Mật khẩu cũ");
            SendMessage(txtMKN2.Handle, 0x1501, 0, "Mật khẩu mới");
            SendMessage(txtMKN3.Handle, 0x1501, 0, "Nhập lại mật khẩu mới");
            lblSlogan1.Parent = pictureBox4;
            lblSlogan1.BackColor = Color.Transparent;
            lblSlogan2.Parent = pictureBox4;
            lblSlogan2.BackColor = Color.Transparent;
        }
    }
}
