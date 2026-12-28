namespace CinemaBookingSystem.UI
{
    partial class frmKhuyeMai
        : Form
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSpacer = new Panel();
            pnlRight = new Panel();
            btnXoa = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnLamMoi = new Button();
            txtTenDichVu = new TextBox();
            txtMaDichVu = new TextBox();
            lblGhiChu = new Label();
            lblMoTa = new Label();
            lblHinhAnh = new Label();
            lblGia = new Label();
            lblTen = new Label();
            lblMa = new Label();
            lblFormTitle = new Label();
            pnlCenter = new Panel();
            dgvDichVu = new DataGridView();
            pnlTop = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            numericUpDown1 = new NumericUpDown();
            textBox1 = new TextBox();
            txtMoTa = new TextBox();
            pnlRight.SuspendLayout();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            //SuspendLayout();
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(648, 62);
            pnlSpacer.Margin = new Padding(3, 2, 3, 2);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 608);
            pnlSpacer.TabIndex = 7;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(txtMoTa);
            pnlRight.Controls.Add(textBox1);
            pnlRight.Controls.Add(numericUpDown1);
            pnlRight.Controls.Add(btnXoa);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(txtTenDichVu);
            pnlRight.Controls.Add(txtMaDichVu);
            pnlRight.Controls.Add(lblGhiChu);
            pnlRight.Controls.Add(lblMoTa);
            pnlRight.Controls.Add(lblHinhAnh);
            pnlRight.Controls.Add(lblGia);
            pnlRight.Controls.Add(lblTen);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(660, 62);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14);
            pnlRight.Size = new Size(360, 608);
            pnlRight.TabIndex = 6;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(268, 334);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(76, 36);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(100, 334);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(76, 36);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(184, 334);
            btnSua.Margin = new Padding(3, 2, 3, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(76, 36);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(24, 30, 44);
            btnLamMoi.Location = new Point(16, 334);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(76, 36);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // txtTenDichVu
            // 
            txtTenDichVu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTenDichVu.Location = new Point(136, 94);
            txtTenDichVu.Margin = new Padding(3, 2, 3, 2);
            txtTenDichVu.Name = "txtTenDichVu";
            txtTenDichVu.Size = new Size(208, 23);
            txtTenDichVu.TabIndex = 1;
            // 
            // txtMaDichVu
            // 
            txtMaDichVu.Location = new Point(136, 56);
            txtMaDichVu.Margin = new Padding(3, 2, 3, 2);
            txtMaDichVu.Name = "txtMaDichVu";
            txtMaDichVu.Size = new Size(208, 24);
            txtMaDichVu.TabIndex = 1;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            lblGhiChu.ForeColor = Color.FromArgb(100, 116, 139);
            lblGhiChu.Location = new Point(14, 275);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(287, 34);
            lblGhiChu.TabIndex = 0;
            lblGhiChu.Text = "Khi thêm phòng mới, hệ thống tự sinh toàn bộ ghế (2 hàng giữa là VIP, hàng cuối là Ghế đôi)";
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoTa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMoTa.Location = new Point(16, 208);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(39, 15);
            lblMoTa.TabIndex = 0;
            lblMoTa.Text = "Mô tả";
            // 
            // lblHinhAnh
            // 
            lblHinhAnh.AutoSize = true;
            lblHinhAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHinhAnh.ForeColor = Color.FromArgb(24, 30, 44);
            lblHinhAnh.Location = new Point(16, 172);
            lblHinhAnh.Name = "lblHinhAnh";
            lblHinhAnh.Size = new Size(80, 15);
            lblHinhAnh.TabIndex = 0;
            lblHinhAnh.Text = "URL hình ảnh";
            // 
            // lblGia
            // 
            lblGia.AutoSize = true;
            lblGia.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGia.ForeColor = Color.FromArgb(24, 30, 44);
            lblGia.Location = new Point(16, 134);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(69, 15);
            lblGia.TabIndex = 0;
            lblGia.Text = "Đơn giá (đ)";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblTen.Location = new Point(16, 96);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(73, 15);
            lblTen.TabIndex = 0;
            lblTen.Text = "Tên dịch vụ ";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(16, 58);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(67, 15);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã dịch vụ";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(168, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN DỊCH VỤ";
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvDichVu);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Margin = new Padding(3, 2, 3, 2);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(1020, 608);
            pnlCenter.TabIndex = 5;
            // 
            // dgvDichVu
            // 
            dgvDichVu.BackgroundColor = Color.White;
            dgvDichVu.BorderStyle = BorderStyle.None;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.EnableHeadersVisualStyles = false;
            dgvDichVu.Location = new Point(12, 0);
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.RowHeadersWidth = 32;
            dgvDichVu.Size = new Size(624, 584);
            dgvDichVu.TabIndex = 0;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnTimKiem);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 2, 3, 2);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1020, 62);
            pnlTop.TabIndex = 4;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(310, 14);
            btnTimKiem.Margin = new Padding(3, 2, 3, 2);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 34);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 19);
            txtTimKiem.Margin = new Padding(3, 2, 3, 2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm tên dịch vụ...";
            txtTimKiem.Size = new Size(280, 24);
            txtTimKiem.TabIndex = 0;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(136, 132);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(208, 24);
            numericUpDown1.TabIndex = 7;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(136, 170);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(208, 24);
            textBox1.TabIndex = 8;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(16, 230);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(328, 24);
            txtMoTa.TabIndex = 9;
            // 
            // frmDichVu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1020, 670);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlCenter);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmDichVu";
            Text = "Quản lý dịch vụ bắp nước";
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSpacer;
        private Panel pnlRight;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnLamMoi;
        private TextBox txtTenDichVu;
        private TextBox txtMaDichVu;
        private Label lblGhiChu;
        private Label lblMoTa;
        private Label lblHinhAnh;
        private Label lblGia;
        private Label lblTen;
        private Label lblMa;
        private Label lblFormTitle;
        private Panel pnlCenter;
        private Panel pnlTop;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvDichVu;
        private NumericUpDown numericUpDown1;
        private TextBox textBox1;
        private TextBox txtMoTa;

    
    }
}