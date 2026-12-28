namespace CinemaBookingSystem.UI
{
    partial class frmBanVe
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
            pnlTop = new Panel();
            lblChonSuat = new Label();
            cboPhim = new ComboBox();
            lblChonPhim = new Label();
            cboSuatChieu = new ComboBox();
            btnTaiLai = new Button();
            lblThongTinPhim = new Label();
            pnlCenter = new Panel();
            pnlChuThich = new Panel();
            lblDaDat = new Label();
            lblChon = new Label();
            lblDoi = new Label();
            lblVip = new Label();
            lblGheThuong = new Label();
            flpSoDoGhe = new FlowLayoutPanel();
            lblManHinh = new Label();
            pnlSpacer = new Panel();
            pnlRight = new Panel();
            dgvDichVu = new DataGridView();
            lblLabelGhe = new Label();
            label3 = new Label();
            blLabelDv = new Label();
            lblGheDaChon = new Label();
            lblGioHang = new Label();
            pnlTop.SuspendLayout();
            pnlCenter.SuspendLayout();
            pnlChuThich.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblChonSuat);
            pnlTop.Controls.Add(cboPhim);
            pnlTop.Controls.Add(lblChonPhim);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(12);
            pnlTop.Size = new Size(1002, 96);
            pnlTop.TabIndex = 0;
            // 
            // lblChonSuat
            // 
            lblChonSuat.AutoSize = true;
            lblChonSuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChonSuat.Location = new Point(356, 12);
            lblChonSuat.Name = "lblChonSuat";
            lblChonSuat.Size = new Size(136, 21);
            lblChonSuat.TabIndex = 2;
            lblChonSuat.Text = "Chọn suất chiếu:";
            // 
            // cboPhim
            // 
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(16, 34);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(320, 28);
            cboPhim.TabIndex = 1;
            // 
            // lblChonPhim
            // 
            lblChonPhim.AutoSize = true;
            lblChonPhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChonPhim.Location = new Point(12, 16);
            lblChonPhim.Name = "lblChonPhim";
            lblChonPhim.Size = new Size(98, 21);
            lblChonPhim.TabIndex = 1;
            lblChonPhim.Text = "Chọn phim:";
            // 
            // cboSuatChieu
            // 
            cboSuatChieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSuatChieu.FormattingEnabled = true;
            cboSuatChieu.Location = new Point(356, 34);
            cboSuatChieu.Name = "cboSuatChieu";
            cboSuatChieu.Size = new Size(400, 28);
            cboSuatChieu.TabIndex = 1;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.FromArgb(226, 232, 240);
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTaiLai.Location = new Point(772, 30);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(96, 30);
            btnTaiLai.TabIndex = 2;
            btnTaiLai.Text = "Tải lại ";
            btnTaiLai.UseVisualStyleBackColor = false;
            // 
            // lblThongTinPhim
            // 
            lblThongTinPhim.AutoSize = true;
            lblThongTinPhim.Font = new Font("Segoe UI", 8.5F);
            lblThongTinPhim.ForeColor = Color.FromArgb(100, 116, 139);
            lblThongTinPhim.Location = new Point(16, 66);
            lblThongTinPhim.Name = "lblThongTinPhim";
            lblThongTinPhim.Size = new Size(164, 20);
            lblThongTinPhim.TabIndex = 3;
            lblThongTinPhim.Text = "Chọn phim & suất chiếu...";
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(pnlChuThich);
            pnlCenter.Controls.Add(flpSoDoGhe);
            pnlCenter.Controls.Add(lblManHinh);
            pnlCenter.Dock = DockStyle.Left;
            pnlCenter.Location = new Point(0, 96);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(14);
            pnlCenter.Size = new Size(668, 527);
            pnlCenter.TabIndex = 4;
            // 
            // pnlChuThich
            // 
            pnlChuThich.Controls.Add(lblDaDat);
            pnlChuThich.Controls.Add(lblChon);
            pnlChuThich.Controls.Add(lblDoi);
            pnlChuThich.Controls.Add(lblVip);
            pnlChuThich.Controls.Add(lblGheThuong);
            pnlChuThich.Dock = DockStyle.Bottom;
            pnlChuThich.Location = new Point(14, 473);
            pnlChuThich.Name = "pnlChuThich";
            pnlChuThich.Size = new Size(640, 40);
            pnlChuThich.TabIndex = 2;
            // 
            // lblDaDat
            // 
            lblDaDat.BackColor = Color.FromArgb(203, 213, 225);
            lblDaDat.Location = new Point(379, 10);
            lblDaDat.Name = "lblDaDat";
            lblDaDat.Size = new Size(96, 24);
            lblDaDat.TabIndex = 0;
            lblDaDat.Text = "Đặt";
            lblDaDat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblChon
            // 
            lblChon.BackColor = Color.FromArgb(22, 163, 74);
            lblChon.Location = new Point(283, 10);
            lblChon.Name = "lblChon";
            lblChon.Size = new Size(96, 24);
            lblChon.TabIndex = 0;
            lblChon.Text = "Chọn";
            lblChon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDoi
            // 
            lblDoi.BackColor = Color.FromArgb(251, 207, 232);
            lblDoi.Location = new Point(205, 10);
            lblDoi.Name = "lblDoi";
            lblDoi.Size = new Size(96, 24);
            lblDoi.TabIndex = 0;
            lblDoi.Text = "Đôi";
            lblDoi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblVip
            // 
            lblVip.BackColor = Color.FromArgb(254, 240, 138);
            lblVip.Location = new Point(135, 10);
            lblVip.Name = "lblVip";
            lblVip.Size = new Size(96, 24);
            lblVip.TabIndex = 0;
            lblVip.Text = "VIP";
            lblVip.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGheThuong
            // 
            lblGheThuong.BackColor = Color.FromArgb(219, 234, 254);
            lblGheThuong.Location = new Point(46, 10);
            lblGheThuong.Name = "lblGheThuong";
            lblGheThuong.Size = new Size(96, 24);
            lblGheThuong.TabIndex = 0;
            lblGheThuong.Text = "Thường";
            lblGheThuong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpSoDoGhe
            // 
            flpSoDoGhe.BackColor = Color.FromArgb(248, 250, 252);
            flpSoDoGhe.Dock = DockStyle.Fill;
            flpSoDoGhe.Location = new Point(14, 52);
            flpSoDoGhe.Name = "flpSoDoGhe";
            flpSoDoGhe.Padding = new Padding(12);
            flpSoDoGhe.Size = new Size(640, 461);
            flpSoDoGhe.TabIndex = 1;
            // 
            // lblManHinh
            // 
            lblManHinh.BackColor = Color.FromArgb(30, 41, 59);
            lblManHinh.Dock = DockStyle.Top;
            lblManHinh.ForeColor = Color.White;
            lblManHinh.Location = new Point(14, 14);
            lblManHinh.Name = "lblManHinh";
            lblManHinh.Size = new Size(640, 38);
            lblManHinh.TabIndex = 0;
            lblManHinh.Text = "MÀN HÌNH CHIẾU";
            lblManHinh.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSpacer
            // 
            pnlSpacer.BackColor = Color.FromArgb(244, 246, 250);
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(990, 96);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 527);
            pnlSpacer.TabIndex = 5;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvDichVu);
            pnlRight.Controls.Add(lblLabelGhe);
            pnlRight.Controls.Add(label3);
            pnlRight.Controls.Add(blLabelDv);
            pnlRight.Controls.Add(lblGheDaChon);
            pnlRight.Controls.Add(lblGioHang);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(650, 96);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(340, 527);
            pnlRight.TabIndex = 6;
            // 
            // dgvDichVu
            // 
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Location = new Point(16, 136);
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.RowHeadersWidth = 51;
            dgvDichVu.Size = new Size(308, 160);
            dgvDichVu.TabIndex = 2;
            // 
            // lblLabelGhe
            // 
            lblLabelGhe.AutoSize = true;
            lblLabelGhe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLabelGhe.Location = new Point(16, 48);
            lblLabelGhe.Name = "lblLabelGhe";
            lblLabelGhe.Size = new Size(109, 21);
            lblLabelGhe.TabIndex = 1;
            lblLabelGhe.Text = "Ghế đã chọn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 403);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 1;
            label3.Text = "label1";
            // 
            // blLabelDv
            // 
            blLabelDv.AutoSize = true;
            blLabelDv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            blLabelDv.Location = new Point(16, 114);
            blLabelDv.Name = "blLabelDv";
            blLabelDv.Size = new Size(159, 21);
            blLabelDv.TabIndex = 1;
            blLabelDv.Text = "Bắp nước / Dịch vụ:";
            // 
            // lblGheDaChon
            // 
            lblGheDaChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGheDaChon.ForeColor = Color.FromArgb(37, 99, 235);
            lblGheDaChon.Location = new Point(16, 70);
            lblGheDaChon.Name = "lblGheDaChon";
            lblGheDaChon.Size = new Size(308, 38);
            lblGheDaChon.TabIndex = 1;
            lblGheDaChon.Text = "(Chưa chọn ghế)";
            // 
            // lblGioHang
            // 
            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblGioHang.ForeColor = Color.FromArgb(229, 57, 70);
            lblGioHang.Location = new Point(16, 16);
            lblGioHang.Name = "lblGioHang";
            lblGioHang.Size = new Size(201, 28);
            lblGioHang.TabIndex = 0;
            lblGioHang.Text = "THÔNG TIN ĐẶT VÉ";
            // 
            // frmBanVe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1002, 623);
            Controls.Add(pnlRight);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlCenter);
            Controls.Add(lblThongTinPhim);
            Controls.Add(btnTaiLai);
            Controls.Add(cboSuatChieu);
            Controls.Add(pnlTop);
            Name = "frmBanVe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBanVe";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlCenter.ResumeLayout(false);
            pnlChuThich.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Label lblChonPhim;
        private Label lblChonSuat;
        private ComboBox cboPhim;
        private ComboBox cboSuatChieu;
        private Button btnTaiLai;
        private Label lblThongTinPhim;
        private Panel pnlCenter;
        private Label lblManHinh;
        private Panel pnlChuThich;
        private Label lblDaDat;
        private Label lblChon;
        private Label lblDoi;
        private Label lblVip;
        private Label lblGheThuong;
        private FlowLayoutPanel flpSoDoGhe;
        private Panel pnlSpacer;
        private Panel pnlRight;
        private DataGridView dgvDichVu;
        private Label lblLabelGhe;
        private Label label3;
        private Label blLabelDv;
        private Label lblGheDaChon;
        private Label lblGioHang;
        private Label label5;
        private Label label4;
    }
}