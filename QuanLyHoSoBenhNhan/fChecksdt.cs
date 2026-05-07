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
    public partial class fChecksdt : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(
IntPtr hWnd,
int msg,
int wParam,
string lParam);
        public fChecksdt()
        {
            InitializeComponent();
        }

        private void fCheckemail_Load(object sender, EventArgs e)
        {
            SendMessage(txtEmail.Handle, 0x1501, 0, "Số điện thoại");
        }
    }
}
