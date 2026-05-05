namespace QuanLyHoSoBenhNhan
{
    partial class UCQuanlyhethong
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
            pnlDanhsach = new Panel();
            dgvServices = new DataGridView();
            pnlMenu = new TableLayoutPanel();
            pnlTaikhoan = new Panel();
            label8 = new Label();
            label7 = new Label();
            pictureBox4 = new PictureBox();
            pnlCadangcho = new Panel();
            label6 = new Label();
            label5 = new Label();
            pictureBox3 = new PictureBox();
            pnlHosokham = new Panel();
            pictureBox2 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            pnlTongbenhnhan = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            pnlDanhsach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            pnlMenu.SuspendLayout();
            pnlTaikhoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            pnlCadangcho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlHosokham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlTongbenhnhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pnlDanhsach);
            panel1.Controls.Add(pnlMenu);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(927, 503);
            panel1.TabIndex = 0;
            // 
            // pnlDanhsach
            // 
            pnlDanhsach.Controls.Add(dgvServices);
            pnlDanhsach.Dock = DockStyle.Fill;
            pnlDanhsach.Location = new Point(0, 94);
            pnlDanhsach.Margin = new Padding(3, 2, 3, 2);
            pnlDanhsach.Name = "pnlDanhsach";
            pnlDanhsach.Size = new Size(927, 409);
            pnlDanhsach.TabIndex = 1;
            // 
            // dgvServices
            // 
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServices.BackgroundColor = Color.White;
            dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServices.Dock = DockStyle.Fill;
            dgvServices.Location = new Point(0, 0);
            dgvServices.Margin = new Padding(3, 2, 3, 2);
            dgvServices.Name = "dgvServices";
            dgvServices.RowHeadersWidth = 51;
            dgvServices.Size = new Size(927, 409);
            dgvServices.TabIndex = 0;
            // 
            // pnlMenu
            // 
            pnlMenu.ColumnCount = 4;
            pnlMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlMenu.Controls.Add(pnlTaikhoan, 3, 0);
            pnlMenu.Controls.Add(pnlCadangcho, 2, 0);
            pnlMenu.Controls.Add(pnlHosokham, 1, 0);
            pnlMenu.Controls.Add(pnlTongbenhnhan, 0, 0);
            pnlMenu.Dock = DockStyle.Top;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Margin = new Padding(3, 2, 3, 2);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.RowCount = 1;
            pnlMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlMenu.Size = new Size(927, 94);
            pnlMenu.TabIndex = 0;
            // 
            // pnlTaikhoan
            // 
            pnlTaikhoan.BackColor = Color.White;
            pnlTaikhoan.BorderStyle = BorderStyle.FixedSingle;
            pnlTaikhoan.Controls.Add(label8);
            pnlTaikhoan.Controls.Add(label7);
            pnlTaikhoan.Controls.Add(pictureBox4);
            pnlTaikhoan.Dock = DockStyle.Fill;
            pnlTaikhoan.Location = new Point(696, 2);
            pnlTaikhoan.Margin = new Padding(3, 2, 3, 2);
            pnlTaikhoan.Name = "pnlTaikhoan";
            pnlTaikhoan.Size = new Size(228, 90);
            pnlTaikhoan.TabIndex = 5;
            pnlTaikhoan.Click += pnlTaikhoan_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(75, 64);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 5;
            label8.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(66, 8);
            label7.Name = "label7";
            label7.Size = new Size(136, 17);
            label7.TabIndex = 4;
            label7.Text = "Tài khoản đăng nhập";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.user_gear;
            pictureBox4.Location = new Point(10, 8);
            pictureBox4.Margin = new Padding(3, 2, 3, 2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(33, 24);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // pnlCadangcho
            // 
            pnlCadangcho.BackColor = Color.White;
            pnlCadangcho.BorderStyle = BorderStyle.FixedSingle;
            pnlCadangcho.Controls.Add(label6);
            pnlCadangcho.Controls.Add(label5);
            pnlCadangcho.Controls.Add(pictureBox3);
            pnlCadangcho.Dock = DockStyle.Fill;
            pnlCadangcho.Location = new Point(465, 2);
            pnlCadangcho.Margin = new Padding(3, 2, 3, 2);
            pnlCadangcho.Name = "pnlCadangcho";
            pnlCadangcho.Size = new Size(225, 90);
            pnlCadangcho.TabIndex = 4;
            pnlCadangcho.Click += pnlCadangcho_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(71, 64);
            label6.Name = "label6";
            label6.Size = new Size(91, 15);
            label6.TabIndex = 5;
            label6.Text = "Đang chờ khám";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(71, 8);
            label5.Name = "label5";
            label5.Size = new Size(84, 17);
            label5.TabIndex = 4;
            label5.Text = "Ca đang chờ";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.hourglass;
            pictureBox3.Location = new Point(17, 8);
            pictureBox3.Margin = new Padding(3, 2, 3, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(33, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // pnlHosokham
            // 
            pnlHosokham.BackColor = Color.White;
            pnlHosokham.BorderStyle = BorderStyle.FixedSingle;
            pnlHosokham.Controls.Add(pictureBox2);
            pnlHosokham.Controls.Add(label4);
            pnlHosokham.Controls.Add(label3);
            pnlHosokham.Dock = DockStyle.Fill;
            pnlHosokham.Location = new Point(234, 2);
            pnlHosokham.Margin = new Padding(3, 2, 3, 2);
            pnlHosokham.Name = "pnlHosokham";
            pnlHosokham.Size = new Size(225, 90);
            pnlHosokham.TabIndex = 3;
            pnlHosokham.Click += pnlHosokham_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.calendar;
            pictureBox2.Location = new Point(15, 8);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(33, 24);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 64);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 1;
            label4.Text = "Hồ sơ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(70, 8);
            label3.Name = "label3";
            label3.Size = new Size(109, 17);
            label3.TabIndex = 0;
            label3.Text = "Danh sách hồ sơ";
            // 
            // pnlTongbenhnhan
            // 
            pnlTongbenhnhan.BackColor = Color.White;
            pnlTongbenhnhan.BorderStyle = BorderStyle.FixedSingle;
            pnlTongbenhnhan.Controls.Add(pictureBox1);
            pnlTongbenhnhan.Controls.Add(label2);
            pnlTongbenhnhan.Controls.Add(label1);
            pnlTongbenhnhan.Dock = DockStyle.Fill;
            pnlTongbenhnhan.Location = new Point(3, 2);
            pnlTongbenhnhan.Margin = new Padding(3, 2, 3, 2);
            pnlTongbenhnhan.Name = "pnlTongbenhnhan";
            pnlTongbenhnhan.Size = new Size(225, 90);
            pnlTongbenhnhan.TabIndex = 2;
            pnlTongbenhnhan.Click += pnlTongbenhnhan_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.user;
            pictureBox1.Location = new Point(9, 8);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(33, 24);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(72, 64);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 1;
            label2.Text = "Bệnh nhân";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 8);
            label1.Name = "label1";
            label1.Size = new Size(141, 17);
            label1.TabIndex = 0;
            label1.Text = "Danh sách bệnh nhân";
            // 
            // UCQuanlyhethong
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UCQuanlyhethong";
            Size = new Size(927, 503);
            panel1.ResumeLayout(false);
            pnlDanhsach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            pnlMenu.ResumeLayout(false);
            pnlTaikhoan.ResumeLayout(false);
            pnlTaikhoan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            pnlCadangcho.ResumeLayout(false);
            pnlCadangcho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlHosokham.ResumeLayout(false);
            pnlHosokham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlTongbenhnhan.ResumeLayout(false);
            pnlTongbenhnhan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel pnlDanhsach;
        private TableLayoutPanel pnlMenu;
        private Panel pnlTongbenhnhan;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Panel pnlHosokham;
        private PictureBox pictureBox2;
        private Label label4;
        private Label label3;
        private Panel pnlCadangcho;
        private Label label6;
        private Label label5;
        private PictureBox pictureBox3;
        private Panel pnlTaikhoan;
        private Label label8;
        private Label label7;
        private PictureBox pictureBox4;
        private DataGridView dgvServices;
    }
}
