using QuanLyHoSoBenhNhan.DAO;
using QuanLyHoSoBenhNhan.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyHoSoBenhNhan.BUS
{
    public class BenhNhanBUS
    {
        private BenhNhanDAO dao = new BenhNhanDAO();

        public bool LuuBenhNhan(BenhNhanDTO benhNhan)
        {
            if (string.IsNullOrEmpty(benhNhan.MaSoBenhNhan))
            {
                if (benhNhan.NgayKham == DateTime.MinValue)
                    benhNhan.NgayKham = DateTime.Now;

                string maSinh = dao.Insert(benhNhan);   // DAO dùng OUTPUT INSERTED

                benhNhan.MaSoBenhNhan = maSinh;          // cập nhật DTO để UI hiển thị
                return true;
            }
            else if (dao.CheckExists(benhNhan.MaSoBenhNhan))
            {
                // ─── Cập nhật bản ghi đã tồn tại ─────────────────────────
                return dao.Update(benhNhan);
            }
            else
            {
                throw new InvalidOperationException("Bệnh nhân không tồn tại trong hệ thống!");
            }
        }

        public System.Data.DataTable GetHoSo(string maSoBenhNhan)
        {
            return dao.GetHoSo(maSoBenhNhan);
        }

        public System.Data.DataTable GetCaKham(string maSoBenhNhan)
        {
            return dao.GetCaKham(maSoBenhNhan);
        }

        public System.Data.DataTable SearchBenhNhan(string maBN, string tuKhoa, DateTime tuNgay, DateTime denNgay)
        {
            return dao.SearchBenhNhan(maBN, tuKhoa, tuNgay, denNgay);
        }

    public bool XoaBenhNhan(string maSoBenhNhan)
        {
            if (string.IsNullOrWhiteSpace(maSoBenhNhan))
                throw new ArgumentException("Mã bệnh nhân không hợp lệ!");

            if (!dao.CheckExists(maSoBenhNhan))
                throw new InvalidOperationException("Bệnh nhân không tồn tại trong hệ thống!");

            return dao.Delete(maSoBenhNhan);
        }
    }
}