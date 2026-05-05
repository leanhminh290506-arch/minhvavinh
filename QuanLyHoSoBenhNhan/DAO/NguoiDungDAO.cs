using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyHoSoBenhNhan.DTO;

namespace QuanLyHoSoBenhNhan.DAO
{
    public class NguoiDungDAO
    {
        string connectionstring = @"Server=localhost\SQLEXPRESS;Database=QuanLyPhongKham_MTV;Integrated Security=True;TrustServerCertificate=True";

        public bool Login(string username, string password)
        {

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @username AND MatKhauHash = @password";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
                    return false;
                }
            }
        }

        public NguoiDungDTO GetNguoiDung(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT TenDangNhap, HoTen, VaiTro FROM NguoiDung WHERE TenDangNhap = @username";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new NguoiDungDTO
                                {
                                    TenDangNhap = reader["TenDangNhap"].ToString(),
                                    HoTen = reader["HoTen"].ToString(),
                                    VaiTro = reader["VaiTro"].ToString()
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
                }
            }
            return null;
        }
    }
}
