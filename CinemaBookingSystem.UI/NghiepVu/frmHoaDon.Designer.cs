namespace CinemaBookingSystem.UI.NghiepVu
{
    partial class frmHoaDon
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnThanhToan = new Button();
            btnHuyHoaDon = new Button();
            tlpChiTiet = new TableLayoutPanel();
            pnlVe = new Panel();
            dgvChiTietVe = new DataGridView();
            lblVe = new Label();
            pnlDichVu = new Panel();
            lblDichVu = new Label();
            dgvChiTietDichVu = new DataGridView();
            pnlCenter = new Panel();
            lblDsHoaDon = new Label();
            dgvHoaDon = new DataGridView();
            pnlTop.SuspendLayout();
            tlpChiTiet.SuspendLayout();
            pnlVe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietVe).BeginInit();
            pnlDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietDichVu).BeginInit();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(pnlCenter);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1020, 62);
            pnlTop.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm mã HĐ, khách hàng...";
            txtTimKiem.Size = new Size(310, 29);
            txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(338, 14);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 34);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLamMoi.ForeColor = Color.FromArgb(24, 30, 44);
            btnLamMoi.Location = new Point(448, 14);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 34);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.FromArgb(22, 163, 74);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(558, 14);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(190, 34);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "Xác nhận thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // btnHuyHoaDon
            // 
            btnHuyHoaDon.BackColor = Color.FromArgb(220, 38, 38);
            btnHuyHoaDon.Cursor = Cursors.Hand;
            btnHuyHoaDon.FlatAppearance.BorderSize = 0;
            btnHuyHoaDon.FlatStyle = FlatStyle.Flat;
            btnHuyHoaDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnHuyHoaDon.ForeColor = Color.White;
            btnHuyHoaDon.Location = new Point(758, 14);
            btnHuyHoaDon.Name = "btnHuyHoaDon";
            btnHuyHoaDon.Size = new Size(126, 34);
            btnHuyHoaDon.TabIndex = 4;
            btnHuyHoaDon.Text = "Hủy hóa đơn";
            btnHuyHoaDon.UseVisualStyleBackColor = false;
            // 
            // tlpChiTiet
            // 
            tlpChiTiet.ColumnCount = 2;
            tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpChiTiet.Controls.Add(pnlDichVu, 0, 0);
            tlpChiTiet.Dock = DockStyle.Bottom;
            tlpChiTiet.Location = new Point(0, 420);
            tlpChiTiet.Name = "tlpChiTiet";
            tlpChiTiet.Padding = new Padding(0, 12, 0, 0);
            tlpChiTiet.RowCount = 1;
            tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChiTiet.Size = new Size(1020, 250);
            tlpChiTiet.TabIndex = 1;
            // 
            // pnlVe
            // 
            pnlVe.BackColor = Color.White;
            pnlVe.Controls.Add(dgvChiTietVe);
            pnlVe.Controls.Add(lblVe);
            pnlVe.Dock = DockStyle.Fill;
            pnlVe.Location = new Point(0, 62);
            pnlVe.Margin = new Padding(0, 0, 6, 0);
            pnlVe.Name = "pnlVe";
            pnlVe.Padding = new Padding(12);
            pnlVe.Size = new Size(1020, 358);
            pnlVe.TabIndex = 0;
            // 
            // dgvChiTietVe
            // 
            dgvChiTietVe.AllowUserToAddRows = false;
            dgvChiTietVe.AllowUserToDeleteRows = false;
            dgvChiTietVe.AllowUserToResizeColumns = false;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(248, 250, 252);
            dgvChiTietVe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTietVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietVe.BackgroundColor = Color.White;
            dgvChiTietVe.BorderStyle = BorderStyle.None;
            dgvChiTietVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietVe.Dock = DockStyle.Fill;
            dgvChiTietVe.EnableHeadersVisualStyles = false;
            dgvChiTietVe.Location = new Point(12, 40);
            dgvChiTietVe.MultiSelect = false;
            dgvChiTietVe.Name = "dgvChiTietVe";
            dgvChiTietVe.ReadOnly = true;
            dgvChiTietVe.RowHeadersVisible = false;
            dgvChiTietVe.RowHeadersWidth = 51;
            dgvChiTietVe.RowTemplate.Height = 32;
            dgvChiTietVe.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
            dgvChiTietVe.Size = new Size(996, 306);
            dgvChiTietVe.TabIndex = 1;
            // 
            // lblVe
            // 
            lblVe.Dock = DockStyle.Top;
            lblVe.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblVe.ForeColor = Color.FromArgb(24, 30, 44);
            lblVe.Location = new Point(12, 12);
            lblVe.Name = "lblVe";
            lblVe.Size = new Size(996, 28);
            lblVe.TabIndex = 0;
            lblVe.Text = "Chi tiết vé trong hóa đơn";
            // 
            // pnlDichVu
            // 
            pnlDichVu.BackColor = Color.White;
            pnlDichVu.Controls.Add(dgvChiTietDichVu);
            pnlDichVu.Controls.Add(lblDichVu);
            pnlDichVu.Dock = DockStyle.Fill;
            pnlDichVu.Location = new Point(6, 12);
            pnlDichVu.Margin = new Padding(6, 0, 0, 0);
            pnlDichVu.Name = "pnlDichVu";
            pnlDichVu.Padding = new Padding(12);
            pnlDichVu.Size = new Size(555, 238);
            pnlDichVu.TabIndex = 1;
            // 
            // lblDichVu
            // 
            lblDichVu.Dock = DockStyle.Top;
            lblDichVu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblDichVu.ForeColor = Color.FromArgb(24, 30, 44);
            lblDichVu.Location = new Point(12, 12);
            lblDichVu.Name = "lblDichVu";
            lblDichVu.Size = new Size(531, 28);
            lblDichVu.TabIndex = 0;
            lblDichVu.Text = "Chi tiết bắp nước / dịch vụ";
            // 
            // dgvChiTietDichVu
            // 
            dgvChiTietDichVu.AllowUserToAddRows = false;
            dgvChiTietDichVu.AllowUserToDeleteRows = false;
            dgvChiTietDichVu.AllowUserToResizeColumns = false;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dgvChiTietDichVu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietDichVu.BackgroundColor = Color.White;
            dgvChiTietDichVu.BorderStyle = BorderStyle.None;
            dgvChiTietDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietDichVu.Dock = DockStyle.Fill;
            dgvChiTietDichVu.EnableHeadersVisualStyles = false;
            dgvChiTietDichVu.Location = new Point(12, 40);
            dgvChiTietDichVu.MultiSelect = false;
            dgvChiTietDichVu.Name = "dgvChiTietDichVu";
            dgvChiTietDichVu.ReadOnly = true;
            dgvChiTietDichVu.RowHeadersVisible = false;
            dgvChiTietDichVu.RowHeadersWidth = 51;
            dgvChiTietDichVu.RowTemplate.Height = 32;
            dgvChiTietDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietDichVu.Size = new Size(531, 186);
            dgvChiTietDichVu.TabIndex = 1;
            // 
            // pnlCenter
            // 
            pnlCenter.Controls.Add(dgvHoaDon);
            pnlCenter.Controls.Add(lblDsHoaDon);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 0);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(1020, 62);
            pnlCenter.TabIndex = 2;
            // 
            // lblDsHoaDon
            // 
            lblDsHoaDon.Dock = DockStyle.Top;
            lblDsHoaDon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDsHoaDon.ForeColor = Color.FromArgb(24, 30, 44);
            lblDsHoaDon.Location = new Point(12, 12);
            lblDsHoaDon.Name = "lblDsHoaDon";
            lblDsHoaDon.Size = new Size(996, 30);
            lblDsHoaDon.TabIndex = 0;
            lblDsHoaDon.Text = "Danh sách hóa đơn";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvHoaDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.BackgroundColor = Color.White;
            dgvHoaDon.BorderStyle = BorderStyle.None;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.Location = new Point(12, 42);
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.RowTemplate.Height = 32;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(996, 8);
            dgvHoaDon.TabIndex = 1;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1020, 670);
            Controls.Add(pnlVe);
            Controls.Add(tlpChiTiet);
            Controls.Add(btnHuyHoaDon);
            Controls.Add(btnThanhToan);
            Controls.Add(btnLamMoi);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý hóa đơn";
            Load += frmHoaDon_Load;
            pnlTop.ResumeLayout(false);
            tlpChiTiet.ResumeLayout(false);
            pnlVe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietVe).EndInit();
            pnlDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietDichVu).EndInit();
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Button btnThanhToan;
        private Button btnHuyHoaDon;
        private TableLayoutPanel tlpChiTiet;
        private Panel pnlVe;
        private Label lblVe;
        private DataGridView dgvChiTietVe;
        private Panel pnlDichVu;
        private DataGridView dgvChiTietDichVu;
        private Label lblDichVu;
        private Panel pnlCenter;
        private Label lblDsHoaDon;
        private DataGridView dgvHoaDon;
    }
}