namespace CinemaBookingSystem.UI
{
    partial class frmDichVu : Form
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
            txtTenCT = new TextBox();
            txtMaCode = new TextBox();
            lblGiaTri = new Label();
            lblLoai = new Label();
            lblTen = new Label();
            lblCode = new Label();
            lblFormTitle = new Label();
            pnlCenter = new Panel();
            dgvKhuyenMai = new DataGridView();
            pnlTop = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            cboLoaiGiam = new ComboBox();
            numGiaTriGiam = new NumericUpDown();
            lblDonTT = new Label();
            numDonToiThieu = new NumericUpDown();
            lblBatDau = new Label();
            dtpBatDau = new DateTimePicker();
            lblKetThuc = new Label();
            dtpKetThuc = new DateTimePicker();
            chkHoatDong = new CheckBox();
            pnlRight.SuspendLayout();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).BeginInit();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaTriGiam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonToiThieu).BeginInit();
            SuspendLayout();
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
            pnlRight.Controls.Add(chkHoatDong);
            pnlRight.Controls.Add(dtpKetThuc);
            pnlRight.Controls.Add(lblKetThuc);
            pnlRight.Controls.Add(dtpBatDau);
            pnlRight.Controls.Add(lblBatDau);
            pnlRight.Controls.Add(numDonToiThieu);
            pnlRight.Controls.Add(lblDonTT);
            pnlRight.Controls.Add(numGiaTriGiam);
            pnlRight.Controls.Add(cboLoaiGiam);
            pnlRight.Controls.Add(btnXoa);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(txtTenCT);
            pnlRight.Controls.Add(txtMaCode);
            pnlRight.Controls.Add(lblGiaTri);
            pnlRight.Controls.Add(lblLoai);
            pnlRight.Controls.Add(lblTen);
            pnlRight.Controls.Add(lblCode);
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
            btnXoa.Location = new Point(268, 358);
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
            btnThem.Location = new Point(100, 358);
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
            btnSua.Location = new Point(184, 358);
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
            btnLamMoi.Location = new Point(16, 358);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(76, 36);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // txtTenCT
            // 
            txtTenCT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTenCT.Location = new Point(136, 94);
            txtTenCT.Margin = new Padding(3, 2, 3, 2);
            txtTenCT.Name = "txtTenCT";
            txtTenCT.Size = new Size(208, 24);
            txtTenCT.TabIndex = 1;
            // 
            // txtMaCode
            // 
            txtMaCode.Location = new Point(136, 56);
            txtMaCode.Margin = new Padding(3, 2, 3, 2);
            txtMaCode.Name = "txtMaCode";
            txtMaCode.Size = new Size(208, 24);
            txtMaCode.TabIndex = 1;
            // 
            // lblGiaTri
            // 
            lblGiaTri.AutoSize = true;
            lblGiaTri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGiaTri.ForeColor = Color.FromArgb(24, 30, 44);
            lblGiaTri.Location = new Point(16, 172);
            lblGiaTri.Name = "lblGiaTri";
            lblGiaTri.Size = new Size(81, 17);
            lblGiaTri.TabIndex = 0;
            lblGiaTri.Text = "Giá trị giảm";
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoai.ForeColor = Color.FromArgb(24, 30, 44);
            lblLoai.Location = new Point(16, 134);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(69, 17);
            lblLoai.TabIndex = 0;
            lblLoai.Text = "Loại giảm";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblTen.Location = new Point(16, 96);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(119, 17);
            lblTen.TabIndex = 0;
            lblTen.Text = "Tên chương trình ";
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCode.ForeColor = Color.FromArgb(24, 30, 44);
            lblCode.Location = new Point(16, 58);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(72, 17);
            lblCode.TabIndex = 0;
            lblCode.Text = "Mã Code *";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(203, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN KHUYẾN MÃI";
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvKhuyenMai);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Margin = new Padding(3, 2, 3, 2);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(1020, 608);
            pnlCenter.TabIndex = 5;
            // 
            // dgvKhuyenMai
            // 
            dgvKhuyenMai.BackgroundColor = Color.White;
            dgvKhuyenMai.BorderStyle = BorderStyle.None;
            dgvKhuyenMai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhuyenMai.EnableHeadersVisualStyles = false;
            dgvKhuyenMai.Location = new Point(12, 0);
            dgvKhuyenMai.Name = "dgvKhuyenMai";
            dgvKhuyenMai.RowHeadersWidth = 32;
            dgvKhuyenMai.Size = new Size(624, 584);
            dgvKhuyenMai.TabIndex = 0;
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
            // cboLoaiGiam
            // 
            cboLoaiGiam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGiam.FormattingEnabled = true;
            cboLoaiGiam.Location = new Point(136, 132);
            cboLoaiGiam.Name = "cboLoaiGiam";
            cboLoaiGiam.Size = new Size(208, 25);
            cboLoaiGiam.TabIndex = 10;
            // 
            // numGiaTriGiam
            // 
            numGiaTriGiam.Location = new Point(136, 170);
            numGiaTriGiam.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numGiaTriGiam.Name = "numGiaTriGiam";
            numGiaTriGiam.Size = new Size(208, 24);
            numGiaTriGiam.TabIndex = 11;
            // 
            // lblDonTT
            // 
            lblDonTT.AutoSize = true;
            lblDonTT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDonTT.Location = new Point(16, 210);
            lblDonTT.Name = "lblDonTT";
            lblDonTT.Size = new Size(91, 17);
            lblDonTT.TabIndex = 12;
            lblDonTT.Text = "Đơn tối thiểu";
            // 
            // numDonToiThieu
            // 
            numDonToiThieu.Location = new Point(136, 208);
            numDonToiThieu.Name = "numDonToiThieu";
            numDonToiThieu.Size = new Size(208, 24);
            numDonToiThieu.TabIndex = 13;
            // 
            // lblBatDau
            // 
            lblBatDau.AutoSize = true;
            lblBatDau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBatDau.Location = new Point(16, 248);
            lblBatDau.Name = "lblBatDau";
            lblBatDau.Size = new Size(91, 17);
            lblBatDau.TabIndex = 14;
            lblBatDau.Text = "Ngày bắt đầu";
            // 
            // dtpBatDau
            // 
            dtpBatDau.Format = DateTimePickerFormat.Short;
            dtpBatDau.Location = new Point(136, 246);
            dtpBatDau.Name = "dtpBatDau";
            dtpBatDau.Size = new Size(208, 24);
            dtpBatDau.TabIndex = 15;
            // 
            // lblKetThuc
            // 
            lblKetThuc.AutoSize = true;
            lblKetThuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKetThuc.Location = new Point(16, 286);
            lblKetThuc.Name = "lblKetThuc";
            lblKetThuc.Size = new Size(94, 17);
            lblKetThuc.TabIndex = 16;
            lblKetThuc.Text = "Ngày kết thúc";
            // 
            // dtpKetThuc
            // 
            dtpKetThuc.Format = DateTimePickerFormat.Short;
            dtpKetThuc.Location = new Point(136, 284);
            dtpKetThuc.Name = "dtpKetThuc";
            dtpKetThuc.Size = new Size(208, 24);
            dtpKetThuc.TabIndex = 17;
            // 
            // chkHoatDong
            // 
            chkHoatDong.Checked = true;
            chkHoatDong.CheckState = CheckState.Checked;
            chkHoatDong.Location = new Point(136, 320);
            chkHoatDong.Name = "chkHoatDong";
            chkHoatDong.Size = new Size(116, 19);
            chkHoatDong.TabIndex = 18;
            chkHoatDong.Text = "Đang hoạt động";
            chkHoatDong.UseVisualStyleBackColor = true;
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
            ((System.ComponentModel.ISupportInitialize)dgvKhuyenMai).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaTriGiam).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonToiThieu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSpacer;
        private Panel pnlRight;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnLamMoi;
        private TextBox txtTenCT;
        private TextBox txtMaCode;
        private Label lblGiaTri;
        private Label lblLoai;
        private Label lblTen;
        private Label lblCode;
        private Label lblFormTitle;
        private Panel pnlCenter;
        private Panel pnlTop;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvKhuyenMai;
        private ComboBox cboLoaiGiam;
        private NumericUpDown numGiaTriGiam;
        private Label lblDonTT;
        private Label lblBatDau;
        private NumericUpDown numDonToiThieu;
        private DateTimePicker dtpBatDau;
        private DateTimePicker dtpKetThuc;
        private Label lblKetThuc;
        private CheckBox chkHoatDong;
    }
}