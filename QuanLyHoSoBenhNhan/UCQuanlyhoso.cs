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
    public partial class UCQuanlyhoso : UserControl
    {
        private string _maHoSo = null;
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(
        IntPtr hWnd,
        int msg,
        int wParam,
        string lParam);
        public UCQuanlyhoso(string maHoSo = null)
        {
            InitializeComponent();
            _maHoSo = maHoSo;
        }
        private void UCQuanlyhoso_Load(object sender, EventArgs e)
        {
            SendMessage(txtTimkiem.Handle, 0x1501, 0, "🔍Tìm kiếm bệnh nhân theo thông tin cá nhân");
            if (!string.IsNullOrEmpty(_maHoSo))
            {
                txtTimkiem.Text = _maHoSo;
                // Nếu có nút tìm kiếm, bạn có thể gọi hàm click tìm kiếm ở đây:
                // btnTimkiem.PerformClick();
            }
        }
    }
}
