using ClosedXML.Excel;
using QuanLyHoSoBenhNhan.BUS;
using QuanLyHoSoBenhNhan.DTO;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyHoSoBenhNhan
{
    public partial class UCQuanlybenhnhan : UserControl
    {
        BenhNhanBUS bus = new BenhNhanBUS();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        public UCQuanlybenhnhan()
        {
            InitializeComponent();

            // Không cho phép sửa mã bệnh nhân
            txtChitietBN.ReadOnly = true;

            this.Load += UCQuanlybenhnhan_Load;
            btnTimkiem.Click += btnTimkiem_Click;
            btnLammoi.Click += btnLammoi_Click;
            btnThem.Click += btnThem_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnInDS.Click += btnInDS_Click;

            dgvBenhnhan.CellClick += dgvBenhnhan_CellClick;
            // Lưu ý: CellFormatting đã được đăng ký trong Designer – không cần đăng ký lại ở đây
        }

        // ═══════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════

        private void UCQuanlybenhnhan_Load_1(object sender, EventArgs e)
        {
            SendMessage(txtTimkiem.Handle, 0x1501, 0, "🔍Tìm kiếm bệnh nhân theo họ tên và số điện thoại");
        }

        private void UCQuanlybenhnhan_Load(object sender, EventArgs e)
        {
            dtpTungay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenngay.Value = DateTime.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            LoadData();
        }

        // ═══════════════════════════════════════════════════════
        // HELPER – Xóa trắng form chi tiết
        // ═══════════════════════════════════════════════════════

        /// <summary>Xóa trắng toàn bộ form chi tiết bệnh nhân, đưa về trạng thái "thêm mới".</summary>
        private void XoaForm()
        {
            txtChitietBN.Clear();
            txtHoten.Clear();
            cbxGioitinh.SelectedIndex = -1;
            dtpNgaysinh.Value = DateTime.Now;
            dtpNgayKham.Value = DateTime.Now;
            txtSDT.Clear();
            txtDiachi.Clear();
            txtTiensubenh.Clear();
            dgvDsHoSo.DataSource = null;
            dgvDsCaKham.DataSource = null;
        }

        // ═══════════════════════════════════════════════════════
        // TẢI / TÌM KIẾM
        // ═══════════════════════════════════════════════════════

        private void LoadData()
        {
            try
            {
                DataTable dt = bus.SearchBenhNhan(
                    txtLocMaBN.Text.Trim(),
                    txtTimkiem.Text.Trim(),
                    dtpTungay.Value,
                    dtpDenngay.Value);

                lblTongBN.Text = $"Tổng số: {dt.Rows.Count} bệnh nhân";
                dgvBenhnhan.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e) => LoadData();

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtLocMaBN.Clear();
            txtTimkiem.Clear();
            XoaForm();
            UCQuanlybenhnhan_Load(sender, e);
        }

        // ═══════════════════════════════════════════════════════
        // VALIDATE & GHI DỮ LIỆU
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Kiểm tra dữ liệu đầu vào, chuẩn hóa chuỗi, sau đó gọi BUS để INSERT/UPDATE.
        /// Trả về true nếu lưu thành công.
        /// </summary>
        private bool ThucHienGhiDuLieu()
        {
            string hoten = txtHoten.Text.Trim();
            string sdt = txtSDT.Text.Trim();

            // ── Validate bắt buộc ────────────────────────────────
            if (string.IsNullOrWhiteSpace(hoten))
            {
                MessageBox.Show("Vui lòng nhập họ tên bệnh nhân!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoten.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cbxGioitinh.Text))
            {
                MessageBox.Show("Vui lòng chọn giới tính bệnh nhân!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbxGioitinh.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại bệnh nhân!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            // FIX #6 – Validate định dạng VÀ độ dài SĐT (chuẩn Việt Nam: 10 chữ số)
            if (!sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            if (sdt.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải đủ 10 chữ số!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            // ── Chuẩn hóa họ tên ────────────────────────────────
            hoten = Regex.Replace(hoten, @"\s+", " ").Trim();
            hoten = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(hoten.ToLower());
            txtHoten.Text = hoten;

            // ── Gọi BUS ─────────────────────────────────────────
            try
            {
                BenhNhanDTO dto = new BenhNhanDTO
                {
                    MaSoBenhNhan = txtChitietBN.Text.Trim(),
                    HoTen = hoten,
                    GioiTinh = cbxGioitinh.Text,
                    NgaySinh = dtpNgaysinh.Value,
                    SoDienThoai = sdt,
                    DiaChi = txtDiachi.Text.Trim(),
                    TienSuBenh = txtTiensubenh.Text.Trim(),
                    NgayKham = dtpNgayKham.Value
                };

                if (bus.LuuBenhNhan(dto))
                {
                    // FIX #3 – Cập nhật txtChitietBN sau khi INSERT thành công
                    // (BUS đã gán dto.MaSoBenhNhan = mã mới sinh ra từ DB)
                    if (string.IsNullOrEmpty(txtChitietBN.Text))
                        txtChitietBN.Text = dto.MaSoBenhNhan;

                    MessageBox.Show("Lưu thông tin bệnh nhân thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    return true;
                }
                else
                {
                    MessageBox.Show("Lưu thông tin bệnh nhân thất bại!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════
        // CÁC NÚT CHỨC NĂNG CHÍNH
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// btnThem – Chỉ thực hiện INSERT bệnh nhân mới.
        /// Yêu cầu: form phải đang trống mã (tức là đã nhấn Hủy trước đó để xóa trắng).
        /// Nếu form đang có mã → cảnh báo đang chọn bệnh nhân, cần nhấn Hủy trước.
        /// </summary>
        /// <summary>
        /// btnThem – Thêm bệnh nhân mới (INSERT).
        /// • Nếu form đang có mã (đang chọn bệnh nhân) → tự động xóa trắng form,
        ///   focus vào Họ tên để người dùng nhập thông tin mới rồi nhấn Thêm lần nữa.
        /// • Nếu form đang trống mã → kiểm tra dữ liệu và INSERT ngay.
        /// </summary>
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtChitietBN.Text.Trim()))
            {
                // Đang có mã → thông báo đã tồn tại, rồi tự động xóa trắng form
                MessageBox.Show(
                    "Bệnh nhân đã tồn tại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                XoaForm();
                txtHoten.Focus();
                return;
            }

            // Form trống mã → tiến hành INSERT
            ThucHienGhiDuLieu();
        }

        /// <summary>
        /// btnLuu – Chỉ thực hiện UPDATE bệnh nhân đã tồn tại.
        /// Yêu cầu: form phải đang có mã (tức là đã chọn dòng trên lưới).
        /// </summary>
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtChitietBN.Text.Trim()))
            {
                MessageBox.Show(
                    "Chưa chọn bệnh nhân nào để cập nhật!\n", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Có mã → tiến hành UPDATE
            ThucHienGhiDuLieu();
        }

        /// <summary>
        /// btnHuy:
        ///   • Có mã đang hiển thị → lấy lại dữ liệu gốc từ dòng đang chọn trên lưới
        ///                            (hủy chỉnh sửa đang gõ dở).
        ///   • Không có mã         → xóa trắng form để chuẩn bị nhập bệnh nhân mới.
        /// </summary>
        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtChitietBN.Text.Trim()))
            {
                // Đang sửa → khôi phục dữ liệu gốc từ dòng đang chọn
                if (dgvBenhnhan.CurrentRow != null && dgvBenhnhan.CurrentRow.Index >= 0)
                    DienThongTinTuRow(dgvBenhnhan.CurrentRow);
            }
            else
            {
                // Đang thêm mới hoặc form đã trống → xóa trắng hoàn toàn
                XoaForm();
            }
        }

        // ═══════════════════════════════════════════════════════
        // DATAGRIDVIEW – CHỌN DÒNG & XÓA
        // ═══════════════════════════════════════════════════════

        private void dgvBenhnhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBenhnhan.Rows.Count) return;

            DataGridViewRow row = dgvBenhnhan.Rows[e.RowIndex];

            // ── Xử lý nút Xóa ─────────────────────────────────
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
                    $"Bạn có chắc chắn muốn xóa bệnh nhân?\n\nMã BN : {maBN}\nHọ tên: {hoTen}",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                try
                {
                    bus.XoaBenhNhan(maBN);
                    MessageBox.Show("Xóa bệnh nhân thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // FIX #1 – Dùng XoaForm() thay vì gọi btnThem_Click để reset form
                    XoaForm();
                    LoadData();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Không thể xóa",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return; // Không xử lý tiếp phần chọn dòng
            }

            // ── Chọn dòng → điền thông tin vào form ──────────
            DienThongTinTuRow(row);
        }

        /// <summary>Điền thông tin từ một dòng DataGridView vào form chi tiết.</summary>
        private void DienThongTinTuRow(DataGridViewRow row)
        {
            txtChitietBN.Text = row.Cells["colMasobenhnhan"].Value?.ToString();
            txtHoten.Text = row.Cells["colHoten"].Value?.ToString();
            cbxGioitinh.Text = row.Cells["colGioitinh"].Value?.ToString();
            txtSDT.Text = row.Cells["colSdt"].Value?.ToString();
            txtDiachi.Text = row.Cells["colDiachi"].Value?.ToString();
            txtTiensubenh.Text = row.Cells["colTiensu"].Value?.ToString();

            if (row.Cells["colNgaysinh"].Value != null &&
                DateTime.TryParse(row.Cells["colNgaysinh"].Value.ToString(), out DateTime ngaySinh))
                dtpNgaysinh.Value = ngaySinh;

            if (row.Cells["colNgaykham"].Value != null &&
                DateTime.TryParse(row.Cells["colNgaykham"].Value.ToString(), out DateTime ngayKham))
                dtpNgayKham.Value = ngayKham;

            if (!string.IsNullOrEmpty(txtChitietBN.Text))
                dgvDsHoSo.DataSource = bus.GetHoSo(txtChitietBN.Text);

            if(!string.IsNullOrEmpty(txtChitietBN.Text))
                dgvDsCaKham.DataSource = bus.GetCaKham(txtChitietBN.Text);
        }

        private void dgvBenhnhan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBenhnhan.Columns[e.ColumnIndex].Name == "colXoa")
                e.Value = "🗑 Xóa";
        }

        // ═══════════════════════════════════════════════════════
        // XUẤT EXCEL
        // ═══════════════════════════════════════════════════════

        private void btnInDS_Click(object sender, EventArgs e)
        {
            if (dgvBenhnhan.DataSource == null || ((DataTable)dgvBenhnhan.DataSource).Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    DataTable dt = (DataTable)dgvBenhnhan.DataSource;
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add(dt, "DanhSachBenhNhan");
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất file Excel thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi khi xuất Excel: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}