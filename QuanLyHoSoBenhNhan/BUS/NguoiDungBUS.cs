using QuanLyHoSoBenhNhan.DAO;
using QuanLyHoSoBenhNhan.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHoSoBenhNhan.BUS
{
    public class NguoiDungBUS
    {
        private NguoiDungDAO dao = new NguoiDungDAO();

        public NguoiDungDTO DangNhap(string username, string password, out string errorMsg)
        {
            errorMsg = ""; // Biến để chứa thông báo lỗi trả về cho Form

            if (string.IsNullOrEmpty(username))
            {
                errorMsg = "Chưa nhập tài khoản!";
                return null;
            }
            if (string.IsNullOrEmpty(password))
            {
                errorMsg = "Chưa nhập mật khẩu!";
                return null;
            }

            // BUS gọi xuống DAO để kiểm tra CSDL
            bool result = dao.Login(username, password);

            if (!result)
            {
                errorMsg = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return null;
            }

            return dao.GetNguoiDung(username);
        }
    }
}
