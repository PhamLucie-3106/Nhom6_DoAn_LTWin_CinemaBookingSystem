namespace CinemaBookingSystem.UI
{
    partial class frmPhim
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            btnTimKiem = new Button();
            cboLocTrangThai = new ComboBox();
            txtTimKiem = new TextBox();
            pnlRight = new Panel();
            btnSua = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            btnLamMoi = new Button();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            clbTheLoai = new CheckedListBox();
            lblTheLoai = new Label();
            cboTrangThai = new ComboBox();
            lblTrangThai = new Label();
            txtDienVien = new TextBox();
            lblDienVien = new Label();
            txtDaoDien = new TextBox();
            lblDaoDien = new Label();
            dtpNgayKhoiChieu = new DateTimePicker();
            lblNgayKC = new Label();
            numThoiLuong = new NumericUpDown();
            lblThoiLuong = new Label();
            txtTenPhim = new TextBox();
            lblTen = new Label();
            txtMaPhim = new TextBox();
            lblMa = new Label();
            lblFormTitle = new Label();
            pnlSpacer = new Panel();
            pnlCenter = new Panel();
            dgvPhim = new DataGridView();
            pnlTop.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).BeginInit();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnTimKiem);
            pnlTop.Controls.Add(cboLocTrangThai);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1020, 62);
            pnlTop.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(454, 14);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 34);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(290, 19);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(150, 29);
            cboLocTrangThai.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(260, 29);
            txtTimKiem.TabIndex = 0;
            // 
            // pnlRight
            // 
            pnlRight.AutoScroll = true;
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnXoa);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(txtMoTa);
            pnlRight.Controls.Add(lblMoTa);
            pnlRight.Controls.Add(clbTheLoai);
            pnlRight.Controls.Add(lblTheLoai);
            pnlRight.Controls.Add(cboTrangThai);
            pnlRight.Controls.Add(lblTrangThai);
            pnlRight.Controls.Add(txtDienVien);
            pnlRight.Controls.Add(lblDienVien);
            pnlRight.Controls.Add(txtDaoDien);
            pnlRight.Controls.Add(lblDaoDien);
            pnlRight.Controls.Add(dtpNgayKhoiChieu);
            pnlRight.Controls.Add(lblNgayKC);
            pnlRight.Controls.Add(numThoiLuong);
            pnlRight.Controls.Add(lblThoiLuong);
            pnlRight.Controls.Add(txtTenPhim);
            pnlRight.Controls.Add(lblTen);
            pnlRight.Controls.Add(txtMaPhim);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(660, 62);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(360, 608);
            pnlRight.TabIndex = 1;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(186, 526);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(76, 36);
            btnSua.TabIndex = 22;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(268, 526);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(76, 36);
            btnXoa.TabIndex = 21;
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
            btnThem.Location = new Point(104, 526);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(76, 36);
            btnThem.TabIndex = 20;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(24, 30, 44);
            btnLamMoi.Location = new Point(16, 526);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(89, 36);
            btnLamMoi.TabIndex = 19;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(16, 434);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(328, 29);
            txtMoTa.TabIndex = 18;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoTa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMoTa.Location = new Point(16, 414);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(50, 20);
            lblMoTa.TabIndex = 17;
            lblMoTa.Text = "Mô tả";
            // 
            // clbTheLoai
            // 
            clbTheLoai.FormattingEnabled = true;
            clbTheLoai.Location = new Point(16, 306);
            clbTheLoai.Name = "clbTheLoai";
            clbTheLoai.Size = new Size(328, 100);
            clbTheLoai.TabIndex = 16;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTheLoai.ForeColor = Color.FromArgb(24, 30, 44);
            lblTheLoai.Location = new Point(16, 288);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(64, 20);
            lblTheLoai.TabIndex = 15;
            lblTheLoai.Text = "Thể loại";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(136, 256);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(208, 29);
            cboTrangThai.TabIndex = 14;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.FromArgb(24, 30, 44);
            lblTrangThai.Location = new Point(16, 258);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(80, 20);
            lblTrangThai.TabIndex = 13;
            lblTrangThai.Text = "Trạng thái";
            // 
            // txtDienVien
            // 
            txtDienVien.Location = new Point(136, 222);
            txtDienVien.Name = "txtDienVien";
            txtDienVien.Size = new Size(208, 29);
            txtDienVien.TabIndex = 12;
            // 
            // lblDienVien
            // 
            lblDienVien.AutoSize = true;
            lblDienVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDienVien.ForeColor = Color.FromArgb(24, 30, 44);
            lblDienVien.Location = new Point(16, 224);
            lblDienVien.Name = "lblDienVien";
            lblDienVien.Size = new Size(74, 20);
            lblDienVien.TabIndex = 11;
            lblDienVien.Text = "Diễn viên";
            // 
            // txtDaoDien
            // 
            txtDaoDien.Location = new Point(136, 188);
            txtDaoDien.Name = "txtDaoDien";
            txtDaoDien.Size = new Size(208, 29);
            txtDaoDien.TabIndex = 10;
            // 
            // lblDaoDien
            // 
            lblDaoDien.AutoSize = true;
            lblDaoDien.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDaoDien.ForeColor = Color.FromArgb(24, 30, 44);
            lblDaoDien.Location = new Point(16, 190);
            lblDaoDien.Name = "lblDaoDien";
            lblDaoDien.Size = new Size(71, 20);
            lblDaoDien.TabIndex = 9;
            lblDaoDien.Text = "Đạo diễn";
            // 
            // dtpNgayKhoiChieu
            // 
            dtpNgayKhoiChieu.Location = new Point(136, 154);
            dtpNgayKhoiChieu.Name = "dtpNgayKhoiChieu";
            dtpNgayKhoiChieu.Size = new Size(208, 29);
            dtpNgayKhoiChieu.TabIndex = 8;
            // 
            // lblNgayKC
            // 
            lblNgayKC.AutoSize = true;
            lblNgayKC.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNgayKC.ForeColor = Color.FromArgb(24, 30, 44);
            lblNgayKC.Location = new Point(16, 156);
            lblNgayKC.Name = "lblNgayKC";
            lblNgayKC.Size = new Size(82, 20);
            lblNgayKC.TabIndex = 7;
            lblNgayKC.Text = "Khởi chiếu";
            // 
            // numThoiLuong
            // 
            numThoiLuong.Location = new Point(136, 120);
            numThoiLuong.Name = "numThoiLuong";
            numThoiLuong.Size = new Size(208, 29);
            numThoiLuong.TabIndex = 6;
            // 
            // lblThoiLuong
            // 
            lblThoiLuong.AutoSize = true;
            lblThoiLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThoiLuong.ForeColor = Color.FromArgb(24, 30, 44);
            lblThoiLuong.Location = new Point(16, 122);
            lblThoiLuong.Name = "lblThoiLuong";
            lblThoiLuong.Size = new Size(89, 20);
            lblThoiLuong.TabIndex = 5;
            lblThoiLuong.Text = "Thời lượng ";
            // 
            // txtTenPhim
            // 
            txtTenPhim.Location = new Point(136, 86);
            txtTenPhim.Name = "txtTenPhim";
            txtTenPhim.Size = new Size(208, 29);
            txtTenPhim.TabIndex = 4;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblTen.Location = new Point(16, 88);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(78, 20);
            lblTen.TabIndex = 3;
            lblTen.Text = "Tên phim ";
            // 
            // txtMaPhim
            // 
            txtMaPhim.Location = new Point(136, 52);
            txtMaPhim.Name = "txtMaPhim";
            txtMaPhim.Size = new Size(208, 29);
            txtMaPhim.TabIndex = 2;
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(16, 54);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(71, 20);
            lblMa.TabIndex = 1;
            lblMa.Text = "Mã phim";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(182, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN PHIM";
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(648, 62);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 608);
            pnlSpacer.TabIndex = 2;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvPhim);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(648, 608);
            pnlCenter.TabIndex = 3;
            // 
            // dgvPhim
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvPhim.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhim.BackgroundColor = Color.White;
            dgvPhim.BorderStyle = BorderStyle.None;
            dgvPhim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhim.Dock = DockStyle.Fill;
            dgvPhim.EnableHeadersVisualStyles = false;
            dgvPhim.Location = new Point(12, 12);
            dgvPhim.Name = "dgvPhim";
            dgvPhim.RowHeadersVisible = false;
            dgvPhim.RowHeadersWidth = 51;
            dgvPhim.RowTemplate.Height = 32;
            dgvPhim.Size = new Size(624, 584);
            dgvPhim.TabIndex = 0;
            // 
            // frmPhim
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1020, 670);
            Controls.Add(pnlCenter);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmPhim";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý phim";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).EndInit();
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnTimKiem;
        private ComboBox cboLocTrangThai;
        private TextBox txtTimKiem;
        private Panel pnlRight;
        private Panel pnlSpacer;
        private Panel pnlCenter;
        private DataGridView dgvPhim;
        private NumericUpDown numThoiLuong;
        private Label lblThoiLuong;
        private TextBox txtTenPhim;
        private Label lblTen;
        private TextBox txtMaPhim;
        private Label lblMa;
        private Label lblFormTitle;
        private TextBox txtDienVien;
        private Label lblDienVien;
        private TextBox txtDaoDien;
        private Label lblDaoDien;
        private DateTimePicker dtpNgayKhoiChieu;
        private Label lblNgayKC;
        private Button btnLamMoi;
        private TextBox txtMoTa;
        private Label lblMoTa;
        private CheckedListBox clbTheLoai;
        private Label lblTheLoai;
        private ComboBox cboTrangThai;
        private Label lblTrangThai;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
    }
}