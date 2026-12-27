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
            pnlSidebar = new Panel();
            pnlMenu = new Panel();
            btnNguoiDung = new Button();
            btnKhuyenMai = new Button();
            btnSuatChieu = new Button();
            btnPhim = new Button();
            btnDichVu = new Button();
            btnTheLoai = new Button();
            btnPhongChieu = new Button();
            label1 = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            lblNhomNghiepVu = new Label();
            pnlLogout = new Panel();
            btnDangXuat = new Button();
            pnlBrand = new Panel();
            lblBrandSub = new Label();
            lblBrand = new Label();
            pnlTop = new Panel();
            pnlTopBorder = new Panel();
            lblTieuDe = new Label();
            lblNguoiDung = new Label();
            pnlSidebar.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlLogout.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSidebar.BackColor = Color.FromArgb(20, 26, 40);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(pnlLogout);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.ForeColor = Color.FromArgb(20, 26, 40);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(235, 721);
            pnlSidebar.TabIndex = 0;
            // 
            // pnlMenu
            // 
            pnlMenu.AutoScroll = true;
            pnlMenu.Controls.Add(btnNguoiDung);
            pnlMenu.Controls.Add(btnKhuyenMai);
            pnlMenu.Controls.Add(btnSuatChieu);
            pnlMenu.Controls.Add(btnPhim);
            pnlMenu.Controls.Add(btnDichVu);
            pnlMenu.Controls.Add(btnTheLoai);
            pnlMenu.Controls.Add(btnPhongChieu);
            pnlMenu.Controls.Add(label1);
            pnlMenu.Controls.Add(button3);
            pnlMenu.Controls.Add(button2);
            pnlMenu.Controls.Add(button1);
            pnlMenu.Controls.Add(lblNhomNghiepVu);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 78);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(235, 583);
            pnlMenu.TabIndex = 2;
            // 
            // btnNguoiDung
            // 
            btnNguoiDung.FlatAppearance.BorderSize = 0;
            btnNguoiDung.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnNguoiDung.FlatStyle = FlatStyle.Flat;
            btnNguoiDung.ForeColor = Color.FromArgb(203, 213, 225);
            btnNguoiDung.Location = new Point(10, 464);
            btnNguoiDung.Name = "btnNguoiDung";
            btnNguoiDung.Size = new Size(214, 40);
            btnNguoiDung.TabIndex = 11;
            btnNguoiDung.Text = "👥  Người dùng";
            btnNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            btnNguoiDung.UseVisualStyleBackColor = false;
            // 
            // btnKhuyenMai
            // 
            btnKhuyenMai.FlatAppearance.BorderSize = 0;
            btnKhuyenMai.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnKhuyenMai.FlatStyle = FlatStyle.Flat;
            btnKhuyenMai.ForeColor = Color.FromArgb(203, 213, 225);
            btnKhuyenMai.Location = new Point(10, 420);
            btnKhuyenMai.Name = "btnKhuyenMai";
            btnKhuyenMai.Size = new Size(214, 40);
            btnKhuyenMai.TabIndex = 7;
            btnKhuyenMai.Text = "🎁  Khuyến mãi";
            btnKhuyenMai.TextAlign = ContentAlignment.MiddleLeft;
            btnKhuyenMai.UseVisualStyleBackColor = false;
            btnKhuyenMai.Click += button6_Click;
            // 
            // btnSuatChieu
            // 
            btnSuatChieu.FlatAppearance.BorderSize = 0;
            btnSuatChieu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnSuatChieu.FlatStyle = FlatStyle.Flat;
            btnSuatChieu.ForeColor = Color.FromArgb(203, 213, 225);
            btnSuatChieu.Location = new Point(10, 332);
            btnSuatChieu.Name = "btnSuatChieu";
            btnSuatChieu.Size = new Size(214, 40);
            btnSuatChieu.TabIndex = 5;
            btnSuatChieu.Text = "🕒  Suất chiếu";
            btnSuatChieu.TextAlign = ContentAlignment.MiddleLeft;
            btnSuatChieu.UseVisualStyleBackColor = false;
            // 
            // btnPhim
            // 
            btnPhim.FlatAppearance.BorderSize = 0;
            btnPhim.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnPhim.FlatStyle = FlatStyle.Flat;
            btnPhim.ForeColor = Color.FromArgb(203, 213, 225);
            btnPhim.Location = new Point(10, 200);
            btnPhim.Name = "btnPhim";
            btnPhim.Size = new Size(214, 40);
            btnPhim.TabIndex = 10;
            btnPhim.Text = "🎥  Quản lý phim";
            btnPhim.TextAlign = ContentAlignment.MiddleLeft;
            btnPhim.UseVisualStyleBackColor = false;
            // 
            // btnDichVu
            // 
            btnDichVu.FlatAppearance.BorderSize = 0;
            btnDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnDichVu.FlatStyle = FlatStyle.Flat;
            btnDichVu.ForeColor = Color.FromArgb(203, 213, 225);
            btnDichVu.Location = new Point(10, 376);
            btnDichVu.Name = "btnDichVu";
            btnDichVu.Size = new Size(214, 40);
            btnDichVu.TabIndex = 9;
            btnDichVu.Text = "🎁  Khuyến mãi";
            btnDichVu.TextAlign = ContentAlignment.MiddleLeft;
            btnDichVu.UseVisualStyleBackColor = false;
            // 
            // btnTheLoai
            // 
            btnTheLoai.FlatAppearance.BorderSize = 0;
            btnTheLoai.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnTheLoai.FlatStyle = FlatStyle.Flat;
            btnTheLoai.ForeColor = Color.FromArgb(203, 213, 225);
            btnTheLoai.Location = new Point(10, 244);
            btnTheLoai.Name = "btnTheLoai";
            btnTheLoai.Size = new Size(214, 40);
            btnTheLoai.TabIndex = 8;
            btnTheLoai.Text = "🏷  Thể loại phim\"";
            btnTheLoai.TextAlign = ContentAlignment.MiddleLeft;
            btnTheLoai.UseVisualStyleBackColor = false;
            // 
            // btnPhongChieu
            // 
            btnPhongChieu.FlatAppearance.BorderSize = 0;
            btnPhongChieu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnPhongChieu.FlatStyle = FlatStyle.Flat;
            btnPhongChieu.ForeColor = Color.FromArgb(203, 213, 225);
            btnPhongChieu.Location = new Point(10, 288);
            btnPhongChieu.Name = "btnPhongChieu";
            btnPhongChieu.Size = new Size(214, 40);
            btnPhongChieu.TabIndex = 6;
            btnPhongChieu.Text = "💺  Phòng chiếu & Ghế";
            btnPhongChieu.TextAlign = ContentAlignment.MiddleLeft;
            btnPhongChieu.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(16, 180);
            label1.Name = "label1";
            label1.Size = new Size(55, 13);
            label1.TabIndex = 4;
            label1.Text = "QUẢN LÝ";
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.FromArgb(203, 213, 225);
            button3.Location = new Point(10, 122);
            button3.Name = "button3";
            button3.Size = new Size(214, 40);
            button3.TabIndex = 3;
            button3.Text = "\U0001f9fe  Hóa đơn";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.FromArgb(203, 213, 225);
            button2.Location = new Point(10, 78);
            button2.Name = "button2";
            button2.Size = new Size(214, 40);
            button2.TabIndex = 2;
            button2.Text = "🎟  Bán vé / Đặt vé";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(229, 57, 70);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 57, 70);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.FromArgb(203, 213, 225);
            button1.Location = new Point(10, 34);
            button1.Name = "button1";
            button1.Size = new Size(214, 40);
            button1.TabIndex = 1;
            button1.Text = "📊  Thống kê";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // lblNhomNghiepVu
            // 
            lblNhomNghiepVu.AutoSize = true;
            lblNhomNghiepVu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNhomNghiepVu.ForeColor = Color.FromArgb(100, 116, 139);
            lblNhomNghiepVu.Location = new Point(16, 14);
            lblNhomNghiepVu.Name = "lblNhomNghiepVu";
            lblNhomNghiepVu.Size = new Size(66, 13);
            lblNhomNghiepVu.TabIndex = 0;
            lblNhomNghiepVu.Text = "NGHIỆP VỤ";
            // 
            // pnlLogout
            // 
            pnlLogout.Controls.Add(btnDangXuat);
            pnlLogout.Dock = DockStyle.Bottom;
            pnlLogout.Location = new Point(0, 661);
            pnlLogout.Name = "pnlLogout";
            pnlLogout.Padding = new Padding(12, 10, 12, 12);
            pnlLogout.Size = new Size(235, 60);
            pnlLogout.TabIndex = 1;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(51, 65, 85);
            btnDangXuat.Dock = DockStyle.Fill;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(12, 10);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(211, 38);
            btnDangXuat.TabIndex = 0;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // pnlBrand
            // 
            pnlBrand.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBrand.BackColor = Color.FromArgb(14, 19, 30);
            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(235, 78);
            pnlBrand.TabIndex = 0;
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F);
            lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSub.Location = new Point(20, 48);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(140, 15);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Quản lý đặt vé xem phim";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(229, 57, 70);
            lblBrand.Location = new Point(18, 16);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(168, 30);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "🎬 CINEMATIC";
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblNguoiDung);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Controls.Add(pnlTopBorder);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(235, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1029, 58);
            pnlTop.TabIndex = 1;
            // 
            // pnlTopBorder
            // 
            pnlTopBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlTopBorder.Dock = DockStyle.Bottom;
            pnlTopBorder.Location = new Point(0, 57);
            pnlTopBorder.Name = "pnlTopBorder";
            pnlTopBorder.Size = new Size(1029, 1);
            pnlTopBorder.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDe.Location = new Point(18, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(520, 34);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thống kê doanh thu";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNguoiDung.ForeColor = Color.FromArgb(100, 116, 139);
            lblNguoiDung.Location = new Point(680, 16);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(344, 26);
            lblNguoiDung.TabIndex = 2;
            lblNguoiDung.Text = "👤 Quản trị viên";
            lblNguoiDung.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1264, 721);
            Controls.Add(pnlTop);
            Controls.Add(pnlSidebar);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\"CinemaBookingSystem — Quản Lý Đặt Vé Xem Phim\" ";
            pnlSidebar.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlLogout.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlBrand;
        private Panel pnlLogout;
        private Label lblBrandSub;
        private Label lblBrand;
        private Panel pnlMenu;
        private Button btnDangXuat;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label lblNhomNghiepVu;
        private Label label1;
        private Button btnNguoiDung;
        private Button btnKhuyenMai;
        private Button btnSuatChieu;
        private Button btnPhim;
        private Button btnDichVu;
        private Button btnTheLoai;
        private Button btnPhongChieu;
        private Panel pnlTop;
        private Panel pnlTopBorder;
        private Label lblTieuDe;
        private Label lblNguoiDung;
    }
}