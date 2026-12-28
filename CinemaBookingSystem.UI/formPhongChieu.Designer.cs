namespace CinemaBookingSystem.UI
{
    partial class formPhongChieu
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            pnlCenter = new Panel();
            dgvPhongChieu = new DataGridView();
            lblListTitle = new Label();
            label5 = new Label();
            pnlRight = new Panel();
            numPhuThuDoi = new NumericUpDown();
            numPhuThuVIP = new NumericUpDown();
            numSoCot = new NumericUpDown();
            numSoHang = new NumericUpDown();
            cboLoaiPhong = new ComboBox();
            txtTenPhong = new TextBox();
            txtMaPhong = new TextBox();
            lblVip = new Label();
            lblGhiChu = new Label();
            lblCot = new Label();
            this.lblDoi = new Label();
            lblHang = new Label();
            lblLoai = new Label();
            lblTen = new Label();
            lblMa = new Label();
            lblFormTitle = new Label();
            pnlSpacer = new Panel();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnXoa = new Button();
            pnlTop.SuspendLayout();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongChieu).BeginInit();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPhuThuDoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPhuThuVIP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoCot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoHang).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(btnTimKiem);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1002, 62);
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
            btnTimKiem.Location = new Point(310, 14);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 34);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(280, 27);
            txtTimKiem.TabIndex = 0;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvPhongChieu);
            pnlCenter.Controls.Add(lblListTitle);
            pnlCenter.Controls.Add(label5);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(1002, 561);
            pnlCenter.TabIndex = 1;
            // 
            // dgvPhongChieu
            // 
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dgvPhongChieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvPhongChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongChieu.BackgroundColor = Color.White;
            dgvPhongChieu.BorderStyle = BorderStyle.None;
            dgvPhongChieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongChieu.Dock = DockStyle.Fill;
            dgvPhongChieu.EnableHeadersVisualStyles = false;
            dgvPhongChieu.Location = new Point(12, 37);
            dgvPhongChieu.Name = "dgvPhongChieu";
            dgvPhongChieu.RowHeadersVisible = false;
            dgvPhongChieu.RowHeadersWidth = 51;
            dgvPhongChieu.RowTemplate.Height = 32;
            dgvPhongChieu.Size = new Size(978, 512);
            dgvPhongChieu.TabIndex = 1;
            // 
            // lblListTitle
            // 
            lblListTitle.AutoSize = true;
            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblListTitle.ForeColor = Color.FromArgb(24, 30, 44);
            lblListTitle.Location = new Point(12, 12);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(332, 25);
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách phòng chiếu & số lượng ghế";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(310, 371);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 0;
            label5.Text = "label1";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(btnXoa);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(numPhuThuDoi);
            pnlRight.Controls.Add(numPhuThuVIP);
            pnlRight.Controls.Add(numSoCot);
            pnlRight.Controls.Add(numSoHang);
            pnlRight.Controls.Add(cboLoaiPhong);
            pnlRight.Controls.Add(txtTenPhong);
            pnlRight.Controls.Add(txtMaPhong);
            pnlRight.Controls.Add(lblVip);
            pnlRight.Controls.Add(lblGhiChu);
            pnlRight.Controls.Add(lblCot);
            pnlRight.Controls.Add(this.lblDoi);
            pnlRight.Controls.Add(lblHang);
            pnlRight.Controls.Add(lblLoai);
            pnlRight.Controls.Add(lblTen);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(642, 62);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(360, 561);
            pnlRight.TabIndex = 2;
            // 
            // numPhuThuDoi
            // 
            numPhuThuDoi.Location = new Point(136, 284);
            numPhuThuDoi.Name = "numPhuThuDoi";
            numPhuThuDoi.Size = new Size(208, 27);
            numPhuThuDoi.TabIndex = 5;
            // 
            // numPhuThuVIP
            // 
            numPhuThuVIP.Location = new Point(136, 246);
            numPhuThuVIP.Name = "numPhuThuVIP";
            numPhuThuVIP.Size = new Size(208, 27);
            numPhuThuVIP.TabIndex = 5;
            // 
            // numSoCot
            // 
            numSoCot.Location = new Point(136, 208);
            numSoCot.Name = "numSoCot";
            numSoCot.Size = new Size(208, 27);
            numSoCot.TabIndex = 4;
            // 
            // numSoHang
            // 
            numSoHang.Location = new Point(136, 170);
            numSoHang.Name = "numSoHang";
            numSoHang.Size = new Size(208, 27);
            numSoHang.TabIndex = 3;
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FormattingEnabled = true;
            cboLoaiPhong.Location = new Point(136, 132);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(208, 28);
            cboLoaiPhong.TabIndex = 2;
            // 
            // txtTenPhong
            // 
            txtTenPhong.Location = new Point(136, 94);
            txtTenPhong.Name = "txtTenPhong";
            txtTenPhong.Size = new Size(208, 27);
            txtTenPhong.TabIndex = 1;
            // 
            // txtMaPhong
            // 
            txtMaPhong.Location = new Point(136, 56);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(208, 27);
            txtMaPhong.TabIndex = 1;
            // 
            // lblVip
            // 
            lblVip.AutoSize = true;
            lblVip.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVip.ForeColor = Color.FromArgb(24, 30, 44);
            lblVip.Location = new Point(16, 248);
            lblVip.Name = "lblVip";
            lblVip.Size = new Size(92, 20);
            lblVip.TabIndex = 0;
            lblVip.Text = "Phụ thu VIP";
            // 
            // lblGhiChu
            // 
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            lblGhiChu.ForeColor = Color.FromArgb(100, 116, 139);
            lblGhiChu.Location = new Point(16, 324);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(328, 40);
            lblGhiChu.TabIndex = 0;
            lblGhiChu.Text = "Khi thêm phòng mới, hệ thống tự sinh toàn bộ ghế (2 hàng giữa là VIP, hàng cuối là Ghế đôi)";
            // 
            // lblCot
            // 
            lblCot.AutoSize = true;
            lblCot.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCot.ForeColor = Color.FromArgb(24, 30, 44);
            lblCot.Location = new Point(16, 210);
            lblCot.Name = "lblCot";
            lblCot.Size = new Size(107, 20);
            lblCot.TabIndex = 0;
            lblCot.Text = "Ghế mỗi hàng";
            // 
            // lblDoi
            // 
            this.lblDoi.AutoSize = true;
            this.lblDoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblDoi.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblDoi.Location = new Point(16, 286);
            this.lblDoi.Name = "lblDoi";
            this.lblDoi.Size = new Size(122, 20);
            this.lblDoi.TabIndex = 0;
            this.lblDoi.Text = "Phụ thu Ghế đôi";
            // 
            // lblHang
            // 
            lblHang.AutoSize = true;
            lblHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHang.ForeColor = Color.FromArgb(24, 30, 44);
            lblHang.Location = new Point(16, 172);
            lblHang.Name = "lblHang";
            lblHang.Size = new Size(95, 20);
            lblHang.TabIndex = 0;
            lblHang.Text = "Số hàng ghế";
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoai.ForeColor = Color.FromArgb(24, 30, 44);
            lblLoai.Location = new Point(16, 134);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(87, 20);
            lblLoai.TabIndex = 0;
            lblLoai.Text = "Loại phòng";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblTen.Location = new Point(16, 96);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(87, 20);
            lblTen.TabIndex = 0;
            lblTen.Text = "Tên phòng ";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(16, 58);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(80, 20);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã phòng";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(266, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN PHÒNG CHIẾU";
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(630, 62);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 561);
            pnlSpacer.TabIndex = 3;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(24, 30, 44);
            btnLamMoi.Location = new Point(16, 378);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(184, 378);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(100, 378);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(268, 378);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // formPhongChieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1002, 623);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlCenter);
            Controls.Add(pnlTop);
            Name = "formPhongChieu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "uản lý phòng chiếu & ghế";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlCenter.ResumeLayout(false);
            pnlCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongChieu).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPhuThuDoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPhuThuVIP).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoCot).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private Panel pnlCenter;
        private Panel pnlRight;
        private Panel pnlSpacer;
        private DataGridView dgvPhongChieu;
        private Label lblListTitle;
        private Label label5;
        private ComboBox cboLoaiPhong;
        private TextBox txtTenPhong;
        private TextBox txtMaPhong;
        private Label label7;
        private Label lblHang;
        private Label lblLoai;
        private Label lblTen;
        private Label lblMa;
        private Label lblFormTitle;
        private NumericUpDown numPhuThuDoi;
        private NumericUpDown numPhuThuVIP;
        private NumericUpDown numSoCot;
        private NumericUpDown numSoHang;
        private Label lblVip;
        private Label lblGhiChu;
        private Label lblCot;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnLamMoi;
    }
}