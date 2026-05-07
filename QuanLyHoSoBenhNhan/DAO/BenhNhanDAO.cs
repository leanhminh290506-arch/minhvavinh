using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.Data.SqlClient;
using QuanLyHoSoBenhNhan.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHoSoBenhNhan.DAO
{
    internal class BenhNhanDAO
    {

        private string connectionstring = @"Server=localhost\SQLEXPRESS;Database=QuanLyPhongKham_MTV;Integrated Security=True;TrustServerCertificate=True";

        public string Insert(BenhNhanDTO benhNhan)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = @"INSERT INTO BenhNhan (HoTen, GioiTinh, NgaySinh, SoDienThoai, DiaChi, TienSuBenh, NgayTao) 
                                 VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @DiaChi, @TienSuBenh, @NgayTao);
                                    SELECT SCOPE_IDENTITY()"; // Lấy ID vừa mới chèn
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@HoTen", benhNhan.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", benhNhan.GioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", benhNhan.NgaySinh);
                cmd.Parameters.AddWithValue("@SoDienThoai", benhNhan.SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", benhNhan.DiaChi ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienSuBenh", benhNhan.TienSuBenh ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayTao", benhNhan.NgayKham);

                con.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        public bool Update(BenhNhanDTO benhNhan)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = @"UPDATE BenhNhan SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, 
                                 SoDienThoai = @SoDienThoai, DiaChi = @DiaChi, TienSuBenh = @TienSuBenh 
                                 WHERE MaSoBenhNhan = @MaSoBenhNhan";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaSoBenhNhan", benhNhan.MaSoBenhNhan);
                cmd.Parameters.AddWithValue("@HoTen", benhNhan.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", benhNhan.GioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", benhNhan.NgaySinh);
                cmd.Parameters.AddWithValue("@SoDienThoai", benhNhan.SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", benhNhan.DiaChi ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienSuBenh", benhNhan.TienSuBenh ?? (object)DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CheckExists(string maBN)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = "SELECT COUNT(1) FROM BenhNhan WHERE MaSoBenhNhan = @MaSoBenhNhan";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaSoBenhNhan", maBN);
                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
        public DataTable GetHoSo(string maSoBenhNhan)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = @"SELECT h.MaHoSo as [Mã Hồ Sơ], h.NgayThamKham as [Ngày Khám]
                                 FROM HoSoBenhAn h
                                 JOIN BenhNhan b ON h.MaBenhNhan = b.MaBenhNhan
                                 WHERE b.MaSoBenhNhan = @MaSoBenhNhan
                                 ORDER BY h.NgayThamKham DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaSoBenhNhan", maSoBenhNhan);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetCaKham(string maSoBenhNhan)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = @"SELECT l.MaCaKham as [Mã Ca Khám], l.NgayKham as [Ngày Khám]
                                 FROM LichHen l
                                 JOIN BenhNhan b ON l.MaBenhNhan = b.MaBenhNhan
                                 WHERE b.MaSoBenhNhan = @MaSoBenhNhan
                                 ORDER BY l.NgayKham DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaSoBenhNhan", maSoBenhNhan);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable SearchBenhNhan(string maBN, string tuKhoa, DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                string query = @"SELECT MaSoBenhNhan, HoTen, GioiTinh, 
                                        NgaySinh, SoDienThoai, DiaChi, 
                                        TienSuBenh, NgayTao
                                 FROM BenhNhan
                                 WHERE (@MaBN = '' OR MaSoBenhNhan LIKE '%' + @MaBN + '%')
                                   AND (@TuKhoa = '' OR HoTen LIKE N'%' + @TuKhoa + '%' OR SoDienThoai LIKE '%' + @TuKhoa + '%')
                                   AND (CAST(NgayTao AS DATE) >= CAST(@TuNgay AS DATE) AND CAST(NgayTao AS DATE) <= CAST(@DenNgay AS DATE))";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaBN", maBN ?? "");
                cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa ?? "");
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public bool Delete(string maSoBenhNhan)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                // Kiểm tra xem bệnh nhân có hồ sơ khám bệnh không
                string checkQuery = @"SELECT COUNT(1) FROM HoSoBenhAn h
                              JOIN BenhNhan b ON h.MaBenhNhan = b.MaBenhNhan
                              WHERE b.MaSoBenhNhan = @MaSoBenhNhan";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@MaSoBenhNhan", maSoBenhNhan);
                con.Open();
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                    throw new InvalidOperationException("Không thể xóa vì bệnh nhân đang có hồ sơ khám bệnh!");

                string query = "DELETE FROM BenhNhan WHERE MaSoBenhNhan = @MaSoBenhNhan";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MaSoBenhNhan", maSoBenhNhan);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
