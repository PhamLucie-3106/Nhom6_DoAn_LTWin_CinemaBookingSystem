namespace CinemaBookingSystem.UI
{
    partial class frmMain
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
            pnlMenu = new Panel();
            btnDangXuat = new Button();
            btnNguoiDung = new Button();
            btnKhuyenMai = new Button();
            btnDichVu = new Button();
            btnSuatChieu = new Button();
            btnPhongChieu = new Button();
            btnTheLoai = new Button();
            btnPhim = new Button();
            lblNhomQuanLy = new Label();
            btnHoaDon = new Button();
            btnBanVe = new Button();
            btnThongKe = new Button();
            lblNhomNghiepVu = new Label();
            label2 = new Label();
            lblBrand = new Label();
            pnlTop = new Panel();
            lblTieuDe = new Label();
            pnlContent = new Panel();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            pnlMenu.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(20, 26, 40);
            pnlMenu.BorderStyle = BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(label4);
            pnlMenu.Controls.Add(label3);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(btnNguoiDung);
            pnlMenu.Controls.Add(btnKhuyenMai);
            pnlMenu.Controls.Add(btnDichVu);
            pnlMenu.Controls.Add(btnSuatChieu);
            pnlMenu.Controls.Add(btnPhongChieu);
            pnlMenu.Controls.Add(btnTheLoai);
            pnlMenu.Controls.Add(btnPhim);
            pnlMenu.Controls.Add(lblNhomQuanLy);
            pnlMenu.Controls.Add(btnHoaDon);
            pnlMenu.Controls.Add(btnBanVe);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(lblNhomNghiepVu);
            pnlMenu.Controls.Add(label2);
            pnlMenu.Controls.Add(lblBrand);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(220, 721);
            pnlMenu.TabIndex = 0;
            pnlMenu.Paint += panel1_Paint;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(64, 64, 64);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangXuat.ForeColor = SystemColors.ButtonHighlight;
            btnDangXuat.ImageAlign = ContentAlignment.BottomCenter;
            btnDangXuat.Location = new Point(39, 660);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(131, 30);
            btnDangXuat.TabIndex = 14;
            btnDangXuat.Text = "ĐĂNG XUẤT";
            btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // btnNguoiDung
            // 
            btnNguoiDung.FlatAppearance.BorderSize = 0;
            btnNguoiDung.FlatStyle = FlatStyle.Flat;
            btnNguoiDung.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNguoiDung.ForeColor = SystemColors.ButtonHighlight;
            btnNguoiDung.ImageAlign = ContentAlignment.MiddleLeft;
            btnNguoiDung.Location = new Point(10, 523);
            btnNguoiDung.Name = "btnNguoiDung";
            btnNguoiDung.Padding = new Padding(10, 0, 0, 0);
            btnNguoiDung.Size = new Size(200, 25);
            btnNguoiDung.TabIndex = 13;
            btnNguoiDung.Text = "Người Dùng";
            btnNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            btnNguoiDung.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNguoiDung.UseVisualStyleBackColor = true;
            // 
            // btnKhuyenMai
            // 
            btnKhuyenMai.FlatAppearance.BorderSize = 0;
            btnKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnKhuyenMai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhuyenMai.ForeColor = SystemColors.ButtonHighlight;
            btnKhuyenMai.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhuyenMai.Location = new Point(10, 479);
            btnKhuyenMai.Name = "btnKhuyenMai";
            btnKhuyenMai.Padding = new Padding(10, 0, 0, 0);
            btnKhuyenMai.Size = new Size(200, 25);
            btnKhuyenMai.TabIndex = 12;
            btnKhuyenMai.Text = "Khuyến Mãi";
            btnKhuyenMai.TextAlign = ContentAlignment.MiddleLeft;
            btnKhuyenMai.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhuyenMai.UseVisualStyleBackColor = true;
            // 
            // btnDichVu
            // 
            btnDichVu.FlatAppearance.BorderSize = 0;
            btnDichVu.FlatStyle = FlatStyle.Flat;
            btnDichVu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDichVu.ForeColor = SystemColors.ButtonHighlight;
            btnDichVu.ImageAlign = ContentAlignment.MiddleLeft;
            btnDichVu.Location = new Point(10, 435);
            btnDichVu.Name = "btnDichVu";
            btnDichVu.Padding = new Padding(10, 0, 0, 0);
            btnDichVu.Size = new Size(200, 25);
            btnDichVu.TabIndex = 11;
            btnDichVu.Text = "Dịch Vụ Bắp Nước";
            btnDichVu.TextAlign = ContentAlignment.MiddleLeft;
            btnDichVu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDichVu.UseVisualStyleBackColor = true;
            // 
            // btnSuatChieu
            // 
            btnSuatChieu.FlatAppearance.BorderSize = 0;
            btnSuatChieu.FlatStyle = FlatStyle.Flat;
            btnSuatChieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSuatChieu.ForeColor = SystemColors.ButtonHighlight;
            btnSuatChieu.ImageAlign = ContentAlignment.MiddleLeft;
            btnSuatChieu.Location = new Point(10, 391);
            btnSuatChieu.Name = "btnSuatChieu";
            btnSuatChieu.Padding = new Padding(10, 0, 0, 0);
            btnSuatChieu.Size = new Size(200, 25);
            btnSuatChieu.TabIndex = 10;
            btnSuatChieu.Text = "Suất Chiếu";
            btnSuatChieu.TextAlign = ContentAlignment.MiddleLeft;
            btnSuatChieu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSuatChieu.UseVisualStyleBackColor = true;
            // 
            // btnPhongChieu
            // 
            btnPhongChieu.FlatAppearance.BorderSize = 0;
            btnPhongChieu.FlatStyle = FlatStyle.Flat;
            btnPhongChieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPhongChieu.ForeColor = SystemColors.ButtonHighlight;
            btnPhongChieu.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhongChieu.Location = new Point(10, 347);
            btnPhongChieu.Name = "btnPhongChieu";
            btnPhongChieu.Padding = new Padding(10, 0, 0, 0);
            btnPhongChieu.Size = new Size(200, 25);
            btnPhongChieu.TabIndex = 9;
            btnPhongChieu.Text = "Phòng Chiếu";
            btnPhongChieu.TextAlign = ContentAlignment.MiddleLeft;
            btnPhongChieu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhongChieu.UseVisualStyleBackColor = true;
            // 
            // btnTheLoai
            // 
            btnTheLoai.FlatAppearance.BorderSize = 0;
            btnTheLoai.FlatStyle = FlatStyle.Flat;
            btnTheLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTheLoai.ForeColor = SystemColors.ButtonHighlight;
            btnTheLoai.ImageAlign = ContentAlignment.MiddleLeft;
            btnTheLoai.Location = new Point(10, 303);
            btnTheLoai.Name = "btnTheLoai";
            btnTheLoai.Padding = new Padding(10, 0, 0, 0);
            btnTheLoai.Size = new Size(200, 25);
            btnTheLoai.TabIndex = 8;
            btnTheLoai.Text = "Thể Loại Phim";
            btnTheLoai.TextAlign = ContentAlignment.MiddleLeft;
            btnTheLoai.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTheLoai.UseVisualStyleBackColor = true;
            // 
            // btnPhim
            // 
            btnPhim.FlatAppearance.BorderSize = 0;
            btnPhim.FlatStyle = FlatStyle.Flat;
            btnPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPhim.ForeColor = SystemColors.ButtonHighlight;
            btnPhim.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhim.Location = new Point(10, 259);
            btnPhim.Name = "btnPhim";
            btnPhim.Padding = new Padding(10, 0, 0, 0);
            btnPhim.Size = new Size(200, 25);
            btnPhim.TabIndex = 7;
            btnPhim.Text = "Quản Lý Phim";
            btnPhim.TextAlign = ContentAlignment.MiddleLeft;
            btnPhim.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhim.UseVisualStyleBackColor = true;
            // 
            // lblNhomQuanLy
            // 
            lblNhomQuanLy.AutoSize = true;
            lblNhomQuanLy.FlatStyle = FlatStyle.Flat;
            lblNhomQuanLy.Font = new Font("Segoe UI", 8F);
            lblNhomQuanLy.ForeColor = SystemColors.ControlDarkDark;
            lblNhomQuanLy.Location = new Point(12, 236);
            lblNhomQuanLy.Name = "lblNhomQuanLy";
            lblNhomQuanLy.Size = new Size(47, 13);
            lblNhomQuanLy.TabIndex = 6;
            lblNhomQuanLy.Text = "Quản Lý";
            // 
            // btnHoaDon
            // 
            btnHoaDon.FlatAppearance.BorderSize = 0;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHoaDon.ForeColor = SystemColors.ButtonHighlight;
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.Location = new Point(10, 181);
            btnHoaDon.Margin = new Padding(10);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Padding = new Padding(10, 0, 0, 0);
            btnHoaDon.Size = new Size(200, 25);
            btnHoaDon.TabIndex = 5;
            btnHoaDon.Text = "Hóa Đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnBanVe
            // 
            btnBanVe.FlatAppearance.BorderSize = 0;
            btnBanVe.FlatStyle = FlatStyle.Flat;
            btnBanVe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBanVe.ForeColor = SystemColors.ButtonHighlight;
            btnBanVe.ImageAlign = ContentAlignment.TopLeft;
            btnBanVe.Location = new Point(10, 144);
            btnBanVe.Margin = new Padding(10);
            btnBanVe.Name = "btnBanVe";
            btnBanVe.Padding = new Padding(10, 0, 0, 0);
            btnBanVe.Size = new Size(200, 25);
            btnBanVe.TabIndex = 4;
            btnBanVe.Text = "Bán vé / Đặt vé";
            btnBanVe.TextAlign = ContentAlignment.MiddleLeft;
            btnBanVe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBanVe.UseVisualStyleBackColor = true;
            // 
            // btnThongKe
            // 
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThongKe.ForeColor = SystemColors.ButtonHighlight;
            btnThongKe.ImageAlign = ContentAlignment.TopLeft;
            btnThongKe.Location = new Point(10, 107);
            btnThongKe.Margin = new Padding(10);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Padding = new Padding(10, 0, 0, 0);
            btnThongKe.Size = new Size(200, 25);
            btnThongKe.TabIndex = 3;
            btnThongKe.TabStop = false;
            btnThongKe.Text = "Thống kê";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongKe.UseVisualStyleBackColor = true;
            // 
            // lblNhomNghiepVu
            // 
            lblNhomNghiepVu.AutoSize = true;
            lblNhomNghiepVu.FlatStyle = FlatStyle.Flat;
            lblNhomNghiepVu.Font = new Font("Segoe UI", 8F);
            lblNhomNghiepVu.ForeColor = SystemColors.ControlDarkDark;
            lblNhomNghiepVu.Location = new Point(12, 84);
            lblNhomNghiepVu.Name = "lblNhomNghiepVu";
            lblNhomNghiepVu.Size = new Size(62, 13);
            lblNhomNghiepVu.TabIndex = 2;
            lblNhomNghiepVu.Text = "Nghiệp Vụ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 8F);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(132, 13);
            label2.TabIndex = 1;
            label2.Text = "Quản lý đặt vé xem phim";
            // 
            // lblBrand
            // 
            lblBrand.FlatStyle = FlatStyle.Flat;
            lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(229, 57, 70);
            lblBrand.Image = Properties.Resources.cinema_popcorn_icon_icons1;
            lblBrand.ImageAlign = ContentAlignment.MiddleLeft;
            lblBrand.Location = new Point(12, 9);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(198, 30);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "CINEMATIC";
            lblBrand.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlTop
            // 
            pnlTop.BorderStyle = BorderStyle.FixedSingle;
            pnlTop.Controls.Add(label1);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(220, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1044, 60);
            pnlTop.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.FlatStyle = FlatStyle.Flat;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(20, 26, 40);
            lblTieuDe.Location = new Point(18, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(254, 30);
            lblTieuDe.TabIndex = 15;
            lblTieuDe.Text = "Thống Kê Doanh Thu";
            // 
            // pnlContent
            // 
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(220, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1044, 661);
            pnlContent.TabIndex = 2;
            // 
            // label1
            // 
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.Location = new Point(680, 16);
            label1.Name = "label1";
            label1.Size = new Size(344, 26);
            label1.TabIndex = 16;
            label1.Text = "Quản trị viên";
            // 
            // label3
            // 
            label3.ForeColor = Color.FromArgb(229, 57, 70);
            label3.Location = new Point(12, 619);
            label3.Name = "label3";
            label3.Size = new Size(198, 23);
            label3.TabIndex = 15;
            label3.Text = "______________________________________";
            // 
            // label4
            // 
            label4.ForeColor = Color.FromArgb(229, 57, 70);
            label4.Location = new Point(10, 60);
            label4.Name = "label4";
            label4.Size = new Size(198, 23);
            label4.TabIndex = 16;
            label4.Text = "______________________________________";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1264, 721);
            Controls.Add(pnlContent);
            Controls.Add(pnlTop);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1100, 660);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\"CinemaBookingSystem — Quản Lý Đặt Vé Xem Phim\" ";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlTop;
        private Panel pnlContent;
        private Label lblBrand;
        private Label label2;
        private Button btnHoaDon;
        private Button btnBanVe;
        private Button btnThongKe;
        private Label lblNhomNghiepVu;
        private Label lblNhomQuanLy;
        private Button btnNguoiDung;
        private Button btnKhuyenMai;
        private Button btnDichVu;
        private Button btnSuatChieu;
        private Button btnPhongChieu;
        private Button btnTheLoai;
        private Button btnPhim;
        private Button btnDangXuat;
        private Label lblTieuDe;
        private Label label1;
        private Label label4;
        private Label label3;
    }
}