namespace QuanLyHoSoBenhNhan
{
    partial class UCQuanlybenhnhan
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel4 = new Panel();
            panel7 = new Panel();
            dgvBenhnhan = new DataGridView();
            colMasobenhnhan = new DataGridViewTextBoxColumn();
            colHoten = new DataGridViewTextBoxColumn();
            colGioitinh = new DataGridViewTextBoxColumn();
            colNgaysinh = new DataGridViewTextBoxColumn();
            colSdt = new DataGridViewTextBoxColumn();
            colDiachi = new DataGridViewTextBoxColumn();
            colTiensu = new DataGridViewTextBoxColumn();
            colNgaykham = new DataGridViewTextBoxColumn();
            colXoa = new DataGridViewButtonColumn();
            panel16 = new Panel();
            label2 = new Label();
            panel5 = new Panel();
            panel19 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel14 = new Panel();
            panel15 = new Panel();
            dgvDsHoSo = new DataGridView();
            panel20 = new Panel();
            txtChitietBN = new TextBox();
            label8 = new Label();
            panel21 = new Panel();
            txtHoten = new TextBox();
            label9 = new Label();
            panel22 = new Panel();
            cbxGioitinh = new ComboBox();
            dtpNgaysinh = new DateTimePicker();
            label11 = new Label();
            label10 = new Label();
            panel23 = new Panel();
            txtDiachi = new TextBox();
            label12 = new Label();
            panel24 = new Panel();
            txtSDT = new TextBox();
            label13 = new Label();
            panel25 = new Panel();
            txtTiensubenh = new TextBox();
            label14 = new Label();
            panel26 = new Panel();
            dtpNgayKham = new DateTimePicker();
            lblNgayKham = new Label();
            panel18 = new Panel();
            btnThem = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            panel17 = new Panel();
            label15 = new Label();
            panel3 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            panel6 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel11 = new Panel();
            dtpTungay = new DateTimePicker();
            label6 = new Label();
            panel10 = new Panel();
            panel8 = new Panel();
            txtLocMaBN = new TextBox();
            label3 = new Label();
            panel12 = new Panel();
            txtTimkiem = new TextBox();
            panel9 = new Panel();
            panel13 = new Panel();
            panel27 = new Panel();
            dtpDenngay = new DateTimePicker();
            label7 = new Label();
            panel28 = new Panel();
            btnLammoi = new Button();
            btnTimkiem = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhnhan).BeginInit();
            panel16.SuspendLayout();
            panel5.SuspendLayout();
            panel19.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel14.SuspendLayout();
            panel15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDsHoSo).BeginInit();
            panel20.SuspendLayout();
            panel21.SuspendLayout();
            panel22.SuspendLayout();
            panel23.SuspendLayout();
            panel24.SuspendLayout();
            panel25.SuspendLayout();
            panel26.SuspendLayout();
            panel18.SuspendLayout();
            panel17.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel11.SuspendLayout();
            panel8.SuspendLayout();
            panel12.SuspendLayout();
            panel27.SuspendLayout();
            panel28.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1059, 671);
            panel1.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Controls.Add(panel7);
            panel4.Controls.Add(panel16);
            panel4.Controls.Add(panel5);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 139);
            panel4.Name = "panel4";
            panel4.Size = new Size(1059, 511);
            panel4.TabIndex = 2;
            // 
            // panel7
            // 
            panel7.Controls.Add(dgvBenhnhan);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(0, 35);
            panel7.Name = "panel7";
            panel7.Size = new Size(627, 476);
            panel7.TabIndex = 3;
            // 
            // dgvBenhnhan
            // 
            dgvBenhnhan.AllowUserToAddRows = false;
            dgvBenhnhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhnhan.BackgroundColor = Color.White;
            dgvBenhnhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhnhan.Columns.AddRange(new DataGridViewColumn[] { colMasobenhnhan, colHoten, colGioitinh, colNgaysinh, colSdt, colDiachi, colTiensu, colNgaykham, colXoa });
            dgvBenhnhan.Dock = DockStyle.Fill;
            dgvBenhnhan.Location = new Point(0, 0);
            dgvBenhnhan.Name = "dgvBenhnhan";
            dgvBenhnhan.RowHeadersWidth = 51;
            dgvBenhnhan.Size = new Size(627, 476);
            dgvBenhnhan.TabIndex = 0;
            dgvBenhnhan.CellFormatting += dgvBenhnhan_CellFormatting;
            // 
            // colMasobenhnhan
            // 
            colMasobenhnhan.DataPropertyName = "MaSoBenhNhan";
            colMasobenhnhan.HeaderText = "Mã Bệnh Nhân";
            colMasobenhnhan.MinimumWidth = 6;
            colMasobenhnhan.Name = "colMasobenhnhan";
            colMasobenhnhan.Resizable = DataGridViewTriState.True;
            // 
            // colHoten
            // 
            colHoten.DataPropertyName = "HoTen";
            colHoten.HeaderText = "Họ Tên";
            colHoten.MinimumWidth = 6;
            colHoten.Name = "colHoten";
            // 
            // colGioitinh
            // 
            colGioitinh.DataPropertyName = "GioiTinh";
            colGioitinh.HeaderText = "Giới Tính";
            colGioitinh.MinimumWidth = 6;
            colGioitinh.Name = "colGioitinh";
            // 
            // colNgaysinh
            // 
            colNgaysinh.DataPropertyName = "NgaySinh";
            colNgaysinh.HeaderText = "Ngày Sinh";
            colNgaysinh.MinimumWidth = 6;
            colNgaysinh.Name = "colNgaysinh";
            // 
            // colSdt
            // 
            colSdt.DataPropertyName = "SoDienThoai";
            colSdt.HeaderText = "Số Điện Thoại";
            colSdt.MinimumWidth = 6;
            colSdt.Name = "colSdt";
            // 
            // colDiachi
            // 
            colDiachi.DataPropertyName = "DiaChi";
            colDiachi.HeaderText = "Địa Chỉ";
            colDiachi.MinimumWidth = 6;
            colDiachi.Name = "colDiachi";
            // 
            // colTiensu
            // 
            colTiensu.DataPropertyName = "TienSuBenh";
            colTiensu.HeaderText = "Tiền Sử Bệnh";
            colTiensu.MinimumWidth = 6;
            colTiensu.Name = "colTiensu";
            // 
            // colNgaykham
            // 
            colNgaykham.DataPropertyName = "NgayTao";
            colNgaykham.HeaderText = "Ngày Khám";
            colNgaykham.MinimumWidth = 6;
            colNgaykham.Name = "colNgaykham";
            // 
            // colXoa
            // 
            colXoa.FlatStyle = FlatStyle.Flat;
            colXoa.HeaderText = "Thao tác";
            colXoa.MinimumWidth = 6;
            colXoa.Name = "colXoa";
            colXoa.Resizable = DataGridViewTriState.True;
            colXoa.SortMode = DataGridViewColumnSortMode.Automatic;
            colXoa.Text = "🗑";
            // 
            // panel16
            // 
            panel16.Controls.Add(label2);
            panel16.Dock = DockStyle.Top;
            panel16.Location = new Point(0, 0);
            panel16.Name = "panel16";
            panel16.Size = new Size(627, 35);
            panel16.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 5);
            label2.Name = "label2";
            label2.Size = new Size(178, 23);
            label2.TabIndex = 0;
            label2.Text = "Danh sách bệnh nhân";
            // 
            // panel5
            // 
            panel5.Controls.Add(panel19);
            panel5.Controls.Add(panel18);
            panel5.Controls.Add(panel17);
            panel5.Dock = DockStyle.Right;
            panel5.Location = new Point(627, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(432, 511);
            panel5.TabIndex = 0;
            // 
            // panel19
            // 
            panel19.BorderStyle = BorderStyle.FixedSingle;
            panel19.Controls.Add(tableLayoutPanel2);
            panel19.Dock = DockStyle.Fill;
            panel19.Location = new Point(0, 35);
            panel19.Name = "panel19";
            panel19.Size = new Size(432, 431);
            panel19.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel14, 0, 7);
            tableLayoutPanel2.Controls.Add(panel20, 0, 0);
            tableLayoutPanel2.Controls.Add(panel21, 0, 1);
            tableLayoutPanel2.Controls.Add(panel22, 0, 2);
            tableLayoutPanel2.Controls.Add(panel23, 0, 3);
            tableLayoutPanel2.Controls.Add(panel24, 0, 4);
            tableLayoutPanel2.Controls.Add(panel25, 0, 5);
            tableLayoutPanel2.Controls.Add(panel26, 0, 6);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 8;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8477688F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8477688F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8477688F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8477688F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.847765F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8501015F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.8503284F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 24.0607281F));
            tableLayoutPanel2.Size = new Size(430, 429);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // panel14
            // 
            panel14.Controls.Add(panel15);
            panel14.Dock = DockStyle.Fill;
            panel14.Location = new Point(3, 325);
            panel14.Name = "panel14";
            panel14.Size = new Size(424, 101);
            panel14.TabIndex = 7;
            // 
            // panel15
            // 
            panel15.Controls.Add(dgvDsHoSo);
            panel15.Dock = DockStyle.Fill;
            panel15.Location = new Point(0, 0);
            panel15.Name = "panel15";
            panel15.Size = new Size(424, 101);
            panel15.TabIndex = 0;
            // 
            // dgvDsHoSo
            // 
            dgvDsHoSo.AllowUserToAddRows = false;
            dgvDsHoSo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDsHoSo.BackgroundColor = Color.White;
            dgvDsHoSo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDsHoSo.Dock = DockStyle.Fill;
            dgvDsHoSo.Location = new Point(0, 0);
            dgvDsHoSo.Name = "dgvDsHoSo";
            dgvDsHoSo.RowHeadersWidth = 51;
            dgvDsHoSo.Size = new Size(424, 101);
            dgvDsHoSo.TabIndex = 0;
            // 
            // panel20
            // 
            panel20.Controls.Add(txtChitietBN);
            panel20.Controls.Add(label8);
            panel20.Dock = DockStyle.Fill;
            panel20.Location = new Point(3, 3);
            panel20.Name = "panel20";
            panel20.Size = new Size(424, 40);
            panel20.TabIndex = 0;
            // 
            // txtChitietBN
            // 
            txtChitietBN.Location = new Point(131, 3);
            txtChitietBN.Name = "txtChitietBN";
            txtChitietBN.Size = new Size(118, 27);
            txtChitietBN.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(3, 7);
            label8.Name = "label8";
            label8.Size = new Size(122, 23);
            label8.TabIndex = 0;
            label8.Text = "Mã bệnh nhân";
            // 
            // panel21
            // 
            panel21.Controls.Add(txtHoten);
            panel21.Controls.Add(label9);
            panel21.Dock = DockStyle.Fill;
            panel21.Location = new Point(3, 49);
            panel21.Name = "panel21";
            panel21.Size = new Size(424, 40);
            panel21.TabIndex = 1;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(131, 5);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(205, 27);
            txtHoten.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(3, 9);
            label9.Name = "label9";
            label9.Size = new Size(84, 23);
            label9.TabIndex = 0;
            label9.Text = "Họ và tên";
            // 
            // panel22
            // 
            panel22.Controls.Add(cbxGioitinh);
            panel22.Controls.Add(dtpNgaysinh);
            panel22.Controls.Add(label11);
            panel22.Controls.Add(label10);
            panel22.Dock = DockStyle.Fill;
            panel22.Location = new Point(3, 95);
            panel22.Name = "panel22";
            panel22.Size = new Size(424, 40);
            panel22.TabIndex = 2;
            // 
            // cbxGioitinh
            // 
            cbxGioitinh.FormattingEnabled = true;
            cbxGioitinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cbxGioitinh.Location = new Point(360, 5);
            cbxGioitinh.Name = "cbxGioitinh";
            cbxGioitinh.Size = new Size(61, 28);
            cbxGioitinh.TabIndex = 4;
            // 
            // dtpNgaysinh
            // 
            dtpNgaysinh.Location = new Point(95, 5);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(178, 27);
            dtpNgaysinh.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(279, 7);
            label11.Name = "label11";
            label11.Size = new Size(75, 23);
            label11.TabIndex = 2;
            label11.Text = "Giới tính";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 7);
            label10.Name = "label10";
            label10.Size = new Size(86, 23);
            label10.TabIndex = 1;
            label10.Text = "Ngày sinh";
            // 
            // panel23
            // 
            panel23.Controls.Add(txtDiachi);
            panel23.Controls.Add(label12);
            panel23.Dock = DockStyle.Fill;
            panel23.Location = new Point(3, 141);
            panel23.Name = "panel23";
            panel23.Size = new Size(424, 40);
            panel23.TabIndex = 3;
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(131, 5);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(202, 27);
            txtDiachi.TabIndex = 2;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(3, 9);
            label12.Name = "label12";
            label12.Size = new Size(62, 23);
            label12.TabIndex = 1;
            label12.Text = "Địa chỉ";
            // 
            // panel24
            // 
            panel24.Controls.Add(txtSDT);
            panel24.Controls.Add(label13);
            panel24.Dock = DockStyle.Fill;
            panel24.Location = new Point(3, 187);
            panel24.Name = "panel24";
            panel24.Size = new Size(424, 40);
            panel24.TabIndex = 4;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(131, 5);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(202, 27);
            txtSDT.TabIndex = 2;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(3, 9);
            label13.Name = "label13";
            label13.Size = new Size(111, 23);
            label13.TabIndex = 1;
            label13.Text = "Số điện thoại";
            // 
            // panel25
            // 
            panel25.Controls.Add(txtTiensubenh);
            panel25.Controls.Add(label14);
            panel25.Dock = DockStyle.Fill;
            panel25.Location = new Point(3, 233);
            panel25.Name = "panel25";
            panel25.Size = new Size(424, 40);
            panel25.TabIndex = 5;
            // 
            // txtTiensubenh
            // 
            txtTiensubenh.Location = new Point(131, 5);
            txtTiensubenh.Name = "txtTiensubenh";
            txtTiensubenh.Size = new Size(202, 27);
            txtTiensubenh.TabIndex = 2;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(3, 9);
            label14.Name = "label14";
            label14.Size = new Size(108, 23);
            label14.TabIndex = 1;
            label14.Text = "Tiền sử bệnh";
            // 
            // panel26
            // 
            panel26.Controls.Add(dtpNgayKham);
            panel26.Controls.Add(lblNgayKham);
            panel26.Dock = DockStyle.Fill;
            panel26.Location = new Point(3, 279);
            panel26.Name = "panel26";
            panel26.Size = new Size(424, 40);
            panel26.TabIndex = 6;
            // 
            // dtpNgayKham
            // 
            dtpNgayKham.Location = new Point(131, 8);
            dtpNgayKham.Name = "dtpNgayKham";
            dtpNgayKham.Size = new Size(183, 27);
            dtpNgayKham.TabIndex = 4;
            // 
            // lblNgayKham
            // 
            lblNgayKham.AutoSize = true;
            lblNgayKham.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNgayKham.Location = new Point(3, 12);
            lblNgayKham.Name = "lblNgayKham";
            lblNgayKham.Size = new Size(99, 23);
            lblNgayKham.TabIndex = 2;
            lblNgayKham.Text = "Ngày Khám";
            // 
            // panel18
            // 
            panel18.BorderStyle = BorderStyle.FixedSingle;
            panel18.Controls.Add(btnThem);
            panel18.Controls.Add(btnHuy);
            panel18.Controls.Add(btnLuu);
            panel18.Dock = DockStyle.Bottom;
            panel18.Location = new Point(0, 466);
            panel18.Name = "panel18";
            panel18.Size = new Size(432, 45);
            panel18.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(157, 3);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 36);
            btnThem.TabIndex = 6;
            btnThem.Text = "➕Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Right;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(341, 3);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(86, 36);
            btnHuy.TabIndex = 3;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Right;
            btnLuu.BackColor = Color.FromArgb(0, 123, 255);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(249, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 36);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // panel17
            // 
            panel17.Controls.Add(label15);
            panel17.Dock = DockStyle.Top;
            panel17.Location = new Point(0, 0);
            panel17.Name = "panel17";
            panel17.Size = new Size(432, 35);
            panel17.TabIndex = 0;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(1, 7);
            label15.Name = "label15";
            label15.Size = new Size(172, 23);
            label15.TabIndex = 0;
            label15.Text = "Thông tin bệnh nhân";
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 650);
            panel3.Name = "panel3";
            panel3.Size = new Size(1059, 21);
            panel3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Controls.Add(panel6);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1059, 139);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 27);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 2;
            label1.Text = "Bộ lọc thông tin";
            // 
            // panel6
            // 
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(tableLayoutPanel1);
            panel6.Dock = DockStyle.Bottom;
            panel6.Location = new Point(0, 36);
            panel6.Name = "panel6";
            panel6.Size = new Size(1059, 103);
            panel6.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(panel11, 2, 0);
            tableLayoutPanel1.Controls.Add(panel10, 1, 0);
            tableLayoutPanel1.Controls.Add(panel8, 0, 0);
            tableLayoutPanel1.Controls.Add(panel12, 0, 1);
            tableLayoutPanel1.Controls.Add(panel9, 3, 0);
            tableLayoutPanel1.Controls.Add(panel13, 3, 1);
            tableLayoutPanel1.Controls.Add(panel27, 2, 1);
            tableLayoutPanel1.Controls.Add(panel28, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1057, 101);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel11
            // 
            panel11.Controls.Add(dtpTungay);
            panel11.Controls.Add(label6);
            panel11.Dock = DockStyle.Fill;
            panel11.Location = new Point(531, 3);
            panel11.Name = "panel11";
            panel11.Size = new Size(258, 44);
            panel11.TabIndex = 2;
            // 
            // dtpTungay
            // 
            dtpTungay.Location = new Point(91, 15);
            dtpTungay.Name = "dtpTungay";
            dtpTungay.Size = new Size(163, 27);
            dtpTungay.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 19);
            label6.Name = "label6";
            label6.Size = new Size(71, 23);
            label6.TabIndex = 1;
            label6.Text = "Từ ngày";
            // 
            // panel10
            // 
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(267, 3);
            panel10.Name = "panel10";
            panel10.Size = new Size(258, 44);
            panel10.TabIndex = 1;
            // 
            // panel8
            // 
            panel8.Controls.Add(txtLocMaBN);
            panel8.Controls.Add(label3);
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(3, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(258, 44);
            panel8.TabIndex = 0;
            // 
            // txtLocMaBN
            // 
            txtLocMaBN.Location = new Point(110, 12);
            txtLocMaBN.Name = "txtLocMaBN";
            txtLocMaBN.Size = new Size(147, 27);
            txtLocMaBN.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(5, 17);
            label3.Name = "label3";
            label3.Size = new Size(103, 23);
            label3.TabIndex = 0;
            label3.Text = "Mã ca khám";
            // 
            // panel12
            // 
            panel12.Controls.Add(txtTimkiem);
            panel12.Dock = DockStyle.Fill;
            panel12.Location = new Point(3, 53);
            panel12.Name = "panel12";
            panel12.Size = new Size(258, 45);
            panel12.TabIndex = 3;
            // 
            // txtTimkiem
            // 
            txtTimkiem.Location = new Point(3, 13);
            txtTimkiem.Name = "txtTimkiem";
            txtTimkiem.Size = new Size(393, 27);
            txtTimkiem.TabIndex = 0;
            // 
            // panel9
            // 
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(795, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(259, 44);
            panel9.TabIndex = 5;
            // 
            // panel13
            // 
            panel13.Dock = DockStyle.Fill;
            panel13.Location = new Point(795, 53);
            panel13.Name = "panel13";
            panel13.Size = new Size(259, 45);
            panel13.TabIndex = 6;
            // 
            // panel27
            // 
            panel27.Controls.Add(dtpDenngay);
            panel27.Controls.Add(label7);
            panel27.Dock = DockStyle.Fill;
            panel27.Location = new Point(531, 53);
            panel27.Name = "panel27";
            panel27.Size = new Size(258, 45);
            panel27.TabIndex = 7;
            // 
            // dtpDenngay
            // 
            dtpDenngay.Location = new Point(91, 11);
            dtpDenngay.Name = "dtpDenngay";
            dtpDenngay.Size = new Size(163, 27);
            dtpDenngay.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 13);
            label7.Name = "label7";
            label7.Size = new Size(83, 23);
            label7.TabIndex = 1;
            label7.Text = "Đến ngày";
            // 
            // panel28
            // 
            panel28.Controls.Add(btnLammoi);
            panel28.Controls.Add(btnTimkiem);
            panel28.Dock = DockStyle.Fill;
            panel28.Location = new Point(267, 53);
            panel28.Name = "panel28";
            panel28.Size = new Size(258, 45);
            panel28.TabIndex = 8;
            // 
            // btnLammoi
            // 
            btnLammoi.Location = new Point(117, 9);
            btnLammoi.Name = "btnLammoi";
            btnLammoi.Size = new Size(107, 35);
            btnLammoi.TabIndex = 0;
            btnLammoi.Text = "↺ Làm mới";
            btnLammoi.UseVisualStyleBackColor = true;
            // 
            // btnTimkiem
            // 
            btnTimkiem.BackColor = Color.DeepSkyBlue;
            btnTimkiem.ForeColor = Color.White;
            btnTimkiem.Location = new Point(3, 9);
            btnTimkiem.Name = "btnTimkiem";
            btnTimkiem.Size = new Size(107, 35);
            btnTimkiem.TabIndex = 1;
            btnTimkiem.Text = "🔍Tìm kiếm";
            btnTimkiem.UseVisualStyleBackColor = false;
            // 
            // UCQuanlybenhnhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "UCQuanlybenhnhan";
            Size = new Size(1059, 671);
            Load += UCQuanlybenhnhan_Load_1;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBenhnhan).EndInit();
            panel16.ResumeLayout(false);
            panel16.PerformLayout();
            panel5.ResumeLayout(false);
            panel19.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel14.ResumeLayout(false);
            panel15.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDsHoSo).EndInit();
            panel20.ResumeLayout(false);
            panel20.PerformLayout();
            panel21.ResumeLayout(false);
            panel21.PerformLayout();
            panel22.ResumeLayout(false);
            panel22.PerformLayout();
            panel23.ResumeLayout(false);
            panel23.PerformLayout();
            panel24.ResumeLayout(false);
            panel24.PerformLayout();
            panel25.ResumeLayout(false);
            panel25.PerformLayout();
            panel26.ResumeLayout(false);
            panel26.PerformLayout();
            panel18.ResumeLayout(false);
            panel17.ResumeLayout(false);
            panel17.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel27.ResumeLayout(false);
            panel27.PerformLayout();
            panel28.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel4;
        private Panel panel7;
        private DataGridView dgvBenhnhan;
        private Panel panel16;
        private Panel panel5;
        private Panel panel3;
        private Panel panel2;
        private Label label1;
        private Panel panel6;
        private Label label2;
        private Panel panel17;
        private Panel panel19;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel20;
        private TextBox txtChitietBN;
        private Label label8;
        private Panel panel21;
        private TextBox txtHoten;
        private Label label9;
        private Panel panel22;
        private ComboBox cbxGioitinh;
        private DateTimePicker dtpNgaysinh;
        private Label label11;
        private Label label10;
        private Panel panel23;
        private TextBox txtDiachi;
        private Label label12;
        private Panel panel24;
        private TextBox txtSDT;
        private Label label13;
        private Panel panel25;
        private TextBox txtTiensubenh;
        private Label label14;
        private Panel panel18;
        private Label label15;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThem;
        private Panel panel14;
        private Panel panel15;
        private DataGridView dgvDsHoSo;
        private Panel panel26;
        private DateTimePicker dtpNgayKham;
        private Label lblNgayKham;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel11;
        private Panel panel10;
        private Panel panel8;
        private TextBox txtLocMaBN;
        private Label label3;
        private Panel panel12;
        private TextBox txtTimkiem;
        private Panel panel9;
        private DateTimePicker dtpTungay;
        private Label label6;
        private Panel panel13;
        private DateTimePicker dtpDenngay;
        private Label label7;
        private Panel panel27;
        private Panel panel28;
        private Button btnLammoi;
        private Button btnTimkiem;
        private DataGridViewTextBoxColumn colMasobenhnhan;
        private DataGridViewTextBoxColumn colHoten;
        private DataGridViewTextBoxColumn colGioitinh;
        private DataGridViewTextBoxColumn colNgaysinh;
        private DataGridViewTextBoxColumn colSdt;
        private DataGridViewTextBoxColumn colDiachi;
        private DataGridViewTextBoxColumn colTiensu;
        private DataGridViewTextBoxColumn colNgaykham;
        private DataGridViewButtonColumn colXoa;
    }
}
