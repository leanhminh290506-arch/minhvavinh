using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHoSoBenhNhan.DTO
{
    public class NguoiDungDTO
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; } = string.Empty;
        public int TrangThai { get; set; }
        public string NgayTao { get; set; }

        public string MaBacSi { get; set; }
    }
}
