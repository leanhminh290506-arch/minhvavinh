using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Presentation;
using QuanLyHoSoBenhNhan.BUS;
using QuanLyHoSoBenhNhan.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace QuanLyHoSoBenhNhan
{
    public partial class UCQuanlybenhnhan : UserControl
    {
        BenhNhanBUS bus = new BenhNhanBUS();
        //List<BenhNhanDTO> list = new List<BenhNhanDTO>();
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(
        IntPtr hWnd,
        int msg,
        int wParam,
        string lParam);
        public UCQuanlybenhnhan()
        {
            InitializeComponent();

            // Không cho phép sửa mã bệnh nhân
            txtChitietBN.ReadOnly = true;

            this.Load += UCQuanlybenhnhan_Load;
            btnTimkiem.Click += btnTimkiem_Click;
            btnLammoi.Click += btnLammoi_Click;
            dgvBenhnhan.CellClick += dgvBenhnhan_CellClick;

            btnThem.Click += btnThem_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;

        }
        private void UCQuanlybenhnhan_Load_1(object sender, EventArgs e)
        {
            SendMessage(txtTimkiem.Handle, 0x1501, 0, "🔍Tìm kiếm bệnh nhân theo thông tin cá nhân");
        }

        private void UCQuanlybenhnhan_Load(object sender, EventArgs e)
        {

            // Mặc định từ ngày xa trong quá khứ để lấy tất cả bệnh nhân
            dtpTungay.Value = new DateTime(2000, 1, 1);
            dtpDenngay.Value = DateTime.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string maBN = txtLocMaBN.Text.Trim();
                string tuKhoa = txtTimkiem.Text.Trim();
                DateTime tuNgay = dtpTungay.Value;
                DateTime denNgay = dtpDenngay.Value;

                DataTable dt = bus.SearchBenhNhan(maBN, tuKhoa, tuNgay, denNgay);
                dgvBenhnhan.DataSource = dt;

                if (dt == null || dt.Rows.Count == 0)
                    Console.WriteLine("Dữ liệu từ Database trả về trống!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtLocMaBN.Clear();
            txtTimkiem.Clear();
            dtpTungay.Value = new DateTime(2000, 1, 1);
            dtpDenngay.Value = DateTime.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtChitietBN.Clear();
            txtHoten.Clear();
            cbxGioitinh.SelectedIndex = -1;
            dtpNgaysinh.Value = DateTime.Now;
            dtpNgayKham.Value = DateTime.Now;
            txtSDT.Clear();
            txtDiachi.Clear();
            txtTiensubenh.Clear();
            txtHoten.Focus();

            // Xóa DataGridView Hồ sơ khám bệnh vì là bệnh nhân mới
            dgvDsHoSo.DataSource = null;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra thông tin bắt buộc
            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên bệnh nhân!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoten.Focus();
                return;
            }

            try
            {
                BenhNhanDTO dto = new BenhNhanDTO
                {
                    MaSoBenhNhan = txtChitietBN.Text.Trim(),
                    HoTen = txtHoten.Text.Trim(),
                    GioiTinh = cbxGioitinh.Text,
                    NgaySinh = dtpNgaysinh.Value,
                    SoDienThoai = txtSDT.Text.Trim(),
                    DiaChi = txtDiachi.Text.Trim(),
                    TienSuBenh = txtTiensubenh.Text.Trim()
                };

                if (bus.LuuBenhNhan(dto))
                {
                    MessageBox.Show("Lưu thông tin bệnh nhân thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(); // Tải lại danh sách
                }
                else
                {
                    MessageBox.Show("Lưu thông tin bệnh nhân thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Nếu có dòng đang chọn trên DataGridView thì nạp lại dữ liệu của dòng đó
            if (dgvBenhnhan.CurrentRow != null && dgvBenhnhan.CurrentRow.Index >= 0)
            {
                DataGridViewRow row = dgvBenhnhan.CurrentRow;
                txtChitietBN.Text = row.Cells["colMasobenhnhan"].Value?.ToString();
                txtHoten.Text = row.Cells["colHoten"].Value?.ToString();
                cbxGioitinh.Text = row.Cells["colGioitinh"].Value?.ToString();

                if (row.Cells["colNgaysinh"].Value != null && DateTime.TryParse(row.Cells["colNgaysinh"].Value.ToString(), out DateTime ngaySinh))
                {
                    dtpNgaysinh.Value = ngaySinh;
                }

                txtSDT.Text = row.Cells["colSdt"].Value?.ToString();
                txtDiachi.Text = row.Cells["colDiachi"].Value?.ToString();
                txtTiensubenh.Text = row.Cells["colTiensu"].Value?.ToString();

                if (row.Cells["colNgaykham"].Value != null && DateTime.TryParse(row.Cells["colNgaykham"].Value.ToString(), out DateTime ngayTao))
                {
                    dtpNgayKham.Value = ngayTao;
                }

                if (!string.IsNullOrEmpty(txtChitietBN.Text))
                {
                    dgvDsHoSo.DataSource = bus.GetHoSoByMaSoBenhNhan(txtChitietBN.Text);
                }
            }
            else
            {
                // Nếu chưa chọn dòng nào thì gọi lại lệnh xóa trắng như Thêm mới
                btnThem_Click(sender, e);
            }
        }

        private void dgvBenhnhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBenhnhan.Rows.Count)
                return;

            DataGridViewRow row = dgvBenhnhan.Rows[e.RowIndex];

            // ─── Xử lý nút Xóa ───────────────────────────────────────────
            if (e.ColumnIndex == dgvBenhnhan.Columns["colXoa"].Index)
            {
                string maBN = row.Cells["colMasobenhnhan"].Value?.ToString();
                string hoTen = row.Cells["colHoten"].Value?.ToString();

                if (string.IsNullOrEmpty(maBN))
                {
                    MessageBox.Show("Không xác định được bệnh nhân cần xóa!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa bệnh nhân?\n\n" +
                    $"Mã BN : {maBN}\nHọ tên: {hoTen}\n",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                try
                {
                    bus.XoaBenhNhan(maBN);
                    MessageBox.Show("Xóa bệnh nhân thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnThem_Click(sender, e); // reset form
                    LoadData();               // tải lại danh sách
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Không thể xóa",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return; // không xử lý tiếp phần chọn dòng bên dưới
            }

            // ─── Xử lý chọn dòng (giữ nguyên logic cũ) ───────────────────
            txtChitietBN.Text = row.Cells["colMasobenhnhan"].Value?.ToString();
            txtHoten.Text = row.Cells["colHoten"].Value?.ToString();
            cbxGioitinh.Text = row.Cells["colGioitinh"].Value?.ToString();

            if (row.Cells["colNgaysinh"].Value != null &&
                DateTime.TryParse(row.Cells["colNgaysinh"].Value.ToString(), out DateTime ngaySinh))
                dtpNgaysinh.Value = ngaySinh;

            txtSDT.Text = row.Cells["colSdt"].Value?.ToString();
            txtDiachi.Text = row.Cells["colDiachi"].Value?.ToString();
            txtTiensubenh.Text = row.Cells["colTiensu"].Value?.ToString();

            if (row.Cells["colNgaykham"].Value != null &&
                DateTime.TryParse(row.Cells["colNgaykham"].Value.ToString(), out DateTime ngayTao))
                dtpNgayKham.Value = ngayTao;

            if (!string.IsNullOrEmpty(txtChitietBN.Text))
                dgvDsHoSo.DataSource = bus.GetHoSoByMaSoBenhNhan(txtChitietBN.Text);
        }

        private void dgvBenhnhan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBenhnhan.Columns[e.ColumnIndex].Name == "colXoa")
            {
                e.Value = "🗑 Xóa";
            }
        }
    }
}
