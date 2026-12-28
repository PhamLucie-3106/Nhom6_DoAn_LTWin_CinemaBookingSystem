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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            pnlCenter = new Panel();
            dgvPhongChieu = new DataGridView();
            lblListTitle = new Label();
            label5 = new Label();
            pnlRight = new Panel();
            btnXoa = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnLamMoi = new Button();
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
            lblDoi = new Label();
            lblHang = new Label();
            lblLoai = new Label();
            lblTen = new Label();
            lblMa = new Label();
            lblFormTitle = new Label();
            pnlSpacer = new Panel();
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
            pnlTop.Margin = new Padding(3, 2, 3, 2);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(877, 46);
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
            btnTimKiem.Location = new Point(271, 10);
            btnTimKiem.Margin = new Padding(3, 2, 3, 2);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(88, 26);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(14, 14);
            txtTimKiem.Margin = new Padding(3, 2, 3, 2);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(246, 23);
            txtTimKiem.TabIndex = 0;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvPhongChieu);
            pnlCenter.Controls.Add(lblListTitle);
            pnlCenter.Controls.Add(label5);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 46);
            pnlCenter.Margin = new Padding(3, 2, 3, 2);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(10, 9, 10, 9);
            pnlCenter.Size = new Size(877, 421);
            pnlCenter.TabIndex = 1;
            // 
            // dgvPhongChieu
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvPhongChieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhongChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongChieu.BackgroundColor = Color.White;
            dgvPhongChieu.BorderStyle = BorderStyle.None;
            dgvPhongChieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongChieu.Dock = DockStyle.Fill;
            dgvPhongChieu.EnableHeadersVisualStyles = false;
            dgvPhongChieu.Location = new Point(10, 29);
            dgvPhongChieu.Margin = new Padding(3, 2, 3, 2);
            dgvPhongChieu.Name = "dgvPhongChieu";
            dgvPhongChieu.RowHeadersVisible = false;
            dgvPhongChieu.RowHeadersWidth = 51;
            dgvPhongChieu.RowTemplate.Height = 32;
            dgvPhongChieu.Size = new Size(857, 383);
            dgvPhongChieu.TabIndex = 1;
            // 
            // lblListTitle
            // 
            lblListTitle.AutoSize = true;
            lblListTitle.Dock = DockStyle.Top;
            lblListTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblListTitle.ForeColor = Color.FromArgb(24, 30, 44);
            lblListTitle.Location = new Point(10, 9);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(270, 20);
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách phòng chiếu & số lượng ghế";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(271, 278);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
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
            pnlRight.Controls.Add(lblDoi);
            pnlRight.Controls.Add(lblHang);
            pnlRight.Controls.Add(lblLoai);
            pnlRight.Controls.Add(lblTen);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(562, 46);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14, 12, 14, 12);
            pnlRight.Size = new Size(315, 421);
            pnlRight.TabIndex = 2;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(234, 284);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 22);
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
            btnThem.Location = new Point(88, 284);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 22);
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
            btnSua.Location = new Point(161, 284);
            btnSua.Margin = new Padding(3, 2, 3, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 22);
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
            btnLamMoi.Location = new Point(14, 284);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(82, 22);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // numPhuThuDoi
            // 
            numPhuThuDoi.Location = new Point(119, 213);
            numPhuThuDoi.Margin = new Padding(3, 2, 3, 2);
            numPhuThuDoi.Name = "numPhuThuDoi";
            numPhuThuDoi.Size = new Size(182, 23);
            numPhuThuDoi.TabIndex = 5;
            // 
            // numPhuThuVIP
            // 
            numPhuThuVIP.Location = new Point(119, 184);
            numPhuThuVIP.Margin = new Padding(3, 2, 3, 2);
            numPhuThuVIP.Name = "numPhuThuVIP";
            numPhuThuVIP.Size = new Size(182, 23);
            numPhuThuVIP.TabIndex = 5;
            // 
            // numSoCot
            // 
            numSoCot.Location = new Point(119, 156);
            numSoCot.Margin = new Padding(3, 2, 3, 2);
            numSoCot.Name = "numSoCot";
            numSoCot.Size = new Size(182, 23);
            numSoCot.TabIndex = 4;
            // 
            // numSoHang
            // 
            numSoHang.Location = new Point(119, 128);
            numSoHang.Margin = new Padding(3, 2, 3, 2);
            numSoHang.Name = "numSoHang";
            numSoHang.Size = new Size(182, 23);
            numSoHang.TabIndex = 3;
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FormattingEnabled = true;
            cboLoaiPhong.Location = new Point(119, 99);
            cboLoaiPhong.Margin = new Padding(3, 2, 3, 2);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(182, 23);
            cboLoaiPhong.TabIndex = 2;
            // 
            // txtTenPhong
            // 
            txtTenPhong.Location = new Point(119, 70);
            txtTenPhong.Margin = new Padding(3, 2, 3, 2);
            txtTenPhong.Name = "txtTenPhong";
            txtTenPhong.Size = new Size(182, 23);
            txtTenPhong.TabIndex = 1;
            // 
            // txtMaPhong
            // 
            txtMaPhong.Location = new Point(119, 42);
            txtMaPhong.Margin = new Padding(3, 2, 3, 2);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(182, 23);
            txtMaPhong.TabIndex = 1;
            // 
            // lblVip
            // 
            lblVip.AutoSize = true;
            lblVip.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVip.ForeColor = Color.FromArgb(24, 30, 44);
            lblVip.Location = new Point(14, 186);
            lblVip.Name = "lblVip";
            lblVip.Size = new Size(72, 15);
            lblVip.TabIndex = 0;
            lblVip.Text = "Phụ thu VIP";
            // 
            // lblGhiChu
            // 
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            lblGhiChu.ForeColor = Color.FromArgb(100, 116, 139);
            lblGhiChu.Location = new Point(14, 243);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(287, 30);
            lblGhiChu.TabIndex = 0;
            lblGhiChu.Text = "Khi thêm phòng mới, hệ thống tự sinh toàn bộ ghế (2 hàng giữa là VIP, hàng cuối là Ghế đôi)";
            // 
            // lblCot
            // 
            lblCot.AutoSize = true;
            lblCot.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCot.ForeColor = Color.FromArgb(24, 30, 44);
            lblCot.Location = new Point(14, 158);
            lblCot.Name = "lblCot";
            lblCot.Size = new Size(84, 15);
            lblCot.TabIndex = 0;
            lblCot.Text = "Ghế mỗi hàng";
            // 
            // lblDoi
            // 
            lblDoi.AutoSize = true;
            lblDoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoi.ForeColor = Color.FromArgb(24, 30, 44);
            lblDoi.Location = new Point(14, 214);
            lblDoi.Name = "lblDoi";
            lblDoi.Size = new Size(97, 15);
            lblDoi.TabIndex = 0;
            lblDoi.Text = "Phụ thu Ghế đôi";
            // 
            // lblHang
            // 
            lblHang.AutoSize = true;
            lblHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHang.ForeColor = Color.FromArgb(24, 30, 44);
            lblHang.Location = new Point(14, 129);
            lblHang.Name = "lblHang";
            lblHang.Size = new Size(75, 15);
            lblHang.TabIndex = 0;
            lblHang.Text = "Số hàng ghế";
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoai.ForeColor = Color.FromArgb(24, 30, 44);
            lblLoai.Location = new Point(14, 100);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(67, 15);
            lblLoai.TabIndex = 0;
            lblLoai.Text = "Loại phòng";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblTen.Location = new Point(14, 72);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(68, 15);
            lblTen.TabIndex = 0;
            lblTen.Text = "Tên phòng ";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(14, 44);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(62, 15);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã phòng";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(14, 12);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(212, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN PHÒNG CHIẾU";
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(552, 46);
            pnlSpacer.Margin = new Padding(3, 2, 3, 2);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(10, 421);
            pnlSpacer.TabIndex = 3;
            // 
            // formPhongChieu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(877, 467);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlCenter);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 2, 3, 2);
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
        private Label lblDoi;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnLamMoi;
    }
}