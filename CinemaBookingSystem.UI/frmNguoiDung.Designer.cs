namespace CinemaBookingSystem.UI
{
    partial class frmNguoiDung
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
            pnlRight = new Panel();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLamMoi = new Button();
            cboVaiTro = new ComboBox();
            txtHoTen = new TextBox();
            txtSoDienThoai = new TextBox();
            this.txtMatKhau = new TextBox();
            txtEmail = new TextBox();
            txtMaNguoiDung = new TextBox();
            this.lblVaiTro = new Label();
            this.lblEmail = new Label();
            this.lblSdt = new Label();
            lblHoTen = new Label();
            lblMatKhau = new Label();
            lblMa = new Label();
            lblFormTitle = new Label();
            pnlSpacer = new Panel();
            pnlCenter = new Panel();
            dgvNguoiDung = new DataGridView();
            pnlTop.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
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
            pnlTop.Size = new Size(1127, 62);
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
            txtTimKiem.Size = new Size(280, 29);
            txtTimKiem.TabIndex = 0;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(btnXoa);
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(cboVaiTro);
            pnlRight.Controls.Add(txtHoTen);
            pnlRight.Controls.Add(txtSoDienThoai);
            pnlRight.Controls.Add(this.txtMatKhau);
            pnlRight.Controls.Add(txtEmail);
            pnlRight.Controls.Add(txtMaNguoiDung);
            pnlRight.Controls.Add(this.lblVaiTro);
            pnlRight.Controls.Add(this.lblEmail);
            pnlRight.Controls.Add(this.lblSdt);
            pnlRight.Controls.Add(lblHoTen);
            pnlRight.Controls.Add(lblMatKhau);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(767, 62);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(360, 592);
            pnlRight.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(100, 304);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 3;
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
            btnXoa.Location = new Point(268, 304);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(184, 304);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 3;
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
            btnLamMoi.Location = new Point(16, 304);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // cboVaiTro
            // 
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.FormattingEnabled = true;
            cboVaiTro.Location = new Point(136, 246);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(208, 29);
            cboVaiTro.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(136, 94);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(208, 29);
            txtHoTen.TabIndex = 1;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(136, 208);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(208, 29);
            txtSoDienThoai.TabIndex = 1;
            txtSoDienThoai.TextChanged += textBox3_TextChanged;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new Point(136, 170);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new Size(208, 29);
            this.txtMatKhau.TabIndex = 1;
            this.txtMatKhau.TextChanged += this.textBox3_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(136, 132);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(208, 29);
            txtEmail.TabIndex = 1;
            // 
            // txtMaNguoiDung
            // 
            txtMaNguoiDung.Location = new Point(136, 56);
            txtMaNguoiDung.Name = "txtMaNguoiDung";
            txtMaNguoiDung.Size = new Size(208, 29);
            txtMaNguoiDung.TabIndex = 1;
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblVaiTro.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblVaiTro.Location = new Point(16, 248);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new Size(55, 20);
            this.lblVaiTro.TabIndex = 0;
            this.lblVaiTro.Text = "Vai trò";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblEmail.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblEmail.Location = new Point(16, 134);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(47, 20);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "Email";
            // 
            // lblSdt
            // 
            this.lblSdt.AutoSize = true;
            this.lblSdt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblSdt.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblSdt.Location = new Point(16, 210);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new Size(100, 20);
            this.lblSdt.TabIndex = 0;
            this.lblSdt.Text = "Số điện thoại";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoTen.ForeColor = Color.FromArgb(24, 30, 44);
            lblHoTen.Location = new Point(16, 96);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(80, 20);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ và tên ";
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatKhau.ForeColor = Color.FromArgb(24, 30, 44);
            lblMatKhau.Location = new Point(16, 172);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(79, 20);
            lblMatKhau.TabIndex = 0;
            lblMatKhau.Text = "Mật khẩu ";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(16, 58);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(58, 20);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã ND";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(263, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN NGƯỜI DÙNG";
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(755, 62);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 592);
            pnlSpacer.TabIndex = 4;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvNguoiDung);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(755, 592);
            pnlCenter.TabIndex = 5;
            // 
            // dgvNguoiDung
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvNguoiDung.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNguoiDung.BackgroundColor = Color.White;
            dgvNguoiDung.BorderStyle = BorderStyle.None;
            dgvNguoiDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNguoiDung.Dock = DockStyle.Fill;
            dgvNguoiDung.Location = new Point(12, 12);
            dgvNguoiDung.Name = "dgvNguoiDung";
            dgvNguoiDung.RowHeadersVisible = false;
            dgvNguoiDung.RowHeadersWidth = 51;
            dgvNguoiDung.RowTemplate.Height = 32;
            dgvNguoiDung.Size = new Size(731, 568);
            dgvNguoiDung.TabIndex = 0;
            // 
            // frmNguoiDung
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1127, 654);
            Controls.Add(pnlCenter);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "frmNguoiDung";
            Text = "Quản lý người dùng";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private Panel pnlRight;
        private Panel pnlSpacer;
        private Panel pnlCenter;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label lblHoTen;
        private Label lblMatKhau;
        private Label lblMa;
        private Label lblFormTitle;
        private DataGridView dgvNguoiDung;
        private TextBox txtHoTen;
        private TextBox textBox3;
        private TextBox txtEmail;
        private TextBox txtMaNguoiDung;
        private TextBox txtSoDienThoai;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLamMoi;
        private ComboBox cboVaiTro;
    }
}