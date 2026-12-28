namespace CinemaBookingSystem.UI.NghiepVu
{
    partial class ThongKe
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
            pnlFilter = new Panel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            lblTongKy = new Label();
            btnThongKe = new Button();
            btnLamMoi = new Button();
            tlpKpi = new TableLayoutPanel();
            cardMovies = new Panel();
            this.lblMoviesTitle = new Label();
            lblMoviesValue = new Label();
            barMovies = new Panel();
            cardToday = new Panel();
            lblTodayValue = new Label();
            barToday = new Panel();
            label1 = new Label();
            lblTodayTitle = new Label();
            cardTickets = new Panel();
            barTickets = new Panel();
            lblTicketsTitle = new Label();
            label3 = new Label();
            cardTotal = new Panel();
            this.lblTotalValue = new Label();
            this.lblTotalTitle = new Label();
            barTotal = new Panel();
            tlpBody = new TableLayoutPanel();
            panel1 = new Panel();
            lblTableTitle = new Label();
            dgvDoanhThuPhim = new DataGridView();
            cardChart = new Panel();
            lblChartTitle = new Label();
            pnlBieuDo = new Panel();
            pnlFilter.SuspendLayout();
            tlpKpi.SuspendLayout();
            cardMovies.SuspendLayout();
            cardToday.SuspendLayout();
            barToday.SuspendLayout();
            cardTickets.SuspendLayout();
            cardTotal.SuspendLayout();
            tlpBody.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuPhim).BeginInit();
            cardChart.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(lblTuNgay);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(1121, 62);
            pnlFilter.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            lblTuNgay.Location = new Point(18, 22);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(72, 25);
            lblTuNgay.TabIndex = 1;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(84, 19);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(130, 29);
            dtpTuNgay.TabIndex = 2;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(310, 19);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(130, 29);
            dtpDenNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(234, 22);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(79, 21);
            lblDenNgay.TabIndex = 4;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // lblTongKy
            // 
            lblTongKy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongKy.ForeColor = Color.FromArgb(229, 57, 70);
            lblTongKy.ImageAlign = ContentAlignment.TopLeft;
            lblTongKy.Location = new Point(710, 19);
            lblTongKy.Name = "lblTongKy";
            lblTongKy.Size = new Size(292, 24);
            lblTongKy.TabIndex = 5;
            lblTongKy.Text = "Doanh thu kỳ: 0 đ";
            lblTongKy.TextAlign = ContentAlignment.TopRight;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(37, 99, 235);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(460, 14);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(110, 34);
            btnThongKe.TabIndex = 6;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.FromArgb(24, 30, 44);
            btnLamMoi.Location = new Point(580, 14);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 34);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // tlpKpi
            // 
            tlpKpi.ColumnCount = 4;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.Controls.Add(cardMovies, 3, 0);
            tlpKpi.Controls.Add(cardToday, 0, 0);
            tlpKpi.Controls.Add(cardTickets, 2, 0);
            tlpKpi.Controls.Add(cardTotal, 1, 0);
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Location = new Point(0, 62);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Padding = new Padding(0, 12, 0, 0);
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpKpi.Size = new Size(1121, 112);
            tlpKpi.TabIndex = 7;
            // 
            // cardMovies
            // 
            cardMovies.BackColor = Color.White;
            cardMovies.Controls.Add(this.lblMoviesTitle);
            cardMovies.Controls.Add(lblMoviesValue);
            cardMovies.Controls.Add(barMovies);
            cardMovies.Dock = DockStyle.Fill;
            cardMovies.Location = new Point(840, 12);
            cardMovies.Margin = new Padding(0);
            cardMovies.Name = "cardMovies";
            cardMovies.Size = new Size(281, 100);
            cardMovies.TabIndex = 13;
            // 
            // lblMoviesTitle
            // 
            this.lblMoviesTitle.AutoSize = true;
            this.lblMoviesTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblMoviesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblMoviesTitle.Location = new Point(20, 18);
            this.lblMoviesTitle.Name = "lblMoviesTitle";
            this.lblMoviesTitle.Size = new Size(145, 20);
            this.lblMoviesTitle.TabIndex = 10;
            this.lblMoviesTitle.Text = "PHIM ĐANG CHIẾU";
            // 
            // lblMoviesValue
            // 
            lblMoviesValue.AutoSize = true;
            lblMoviesValue.Font = new Font("Segoe UI", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoviesValue.ForeColor = Color.FromArgb(24, 30, 44);
            lblMoviesValue.Location = new Point(18, 44);
            lblMoviesValue.Name = "lblMoviesValue";
            lblMoviesValue.Size = new Size(60, 40);
            lblMoviesValue.TabIndex = 11;
            lblMoviesValue.Text = "0 đ";
            // 
            // barMovies
            // 
            barMovies.BackColor = Color.FromArgb(217, 119, 6);
            barMovies.Dock = DockStyle.Left;
            barMovies.Location = new Point(0, 0);
            barMovies.Name = "barMovies";
            barMovies.Size = new Size(6, 100);
            barMovies.TabIndex = 12;
            // 
            // cardToday
            // 
            cardToday.BackColor = Color.White;
            cardToday.Controls.Add(lblTodayValue);
            cardToday.Controls.Add(barToday);
            cardToday.Controls.Add(lblTodayTitle);
            cardToday.Dock = DockStyle.Fill;
            cardToday.Location = new Point(0, 12);
            cardToday.Margin = new Padding(0, 0, 10, 0);
            cardToday.Name = "cardToday";
            cardToday.Size = new Size(270, 100);
            cardToday.TabIndex = 8;
            // 
            // lblTodayValue
            // 
            lblTodayValue.Font = new Font("Segoe UI", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayValue.ForeColor = Color.FromArgb(24, 30, 44);
            lblTodayValue.Location = new Point(18, 44);
            lblTodayValue.Name = "lblTodayValue";
            lblTodayValue.Size = new Size(215, 34);
            lblTodayValue.TabIndex = 8;
            lblTodayValue.Text = "0 đ";
            // 
            // barToday
            // 
            barToday.BackColor = Color.FromArgb(22, 163, 74);
            barToday.Controls.Add(label1);
            barToday.Dock = DockStyle.Left;
            barToday.Location = new Point(0, 0);
            barToday.Name = "barToday";
            barToday.Size = new Size(6, 100);
            barToday.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // lblTodayTitle
            // 
            lblTodayTitle.AutoSize = true;
            lblTodayTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTodayTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTodayTitle.Location = new Point(20, 18);
            lblTodayTitle.Name = "lblTodayTitle";
            lblTodayTitle.Size = new Size(175, 20);
            lblTodayTitle.TabIndex = 8;
            lblTodayTitle.Text = "DOANH THU HÔM NAY";
            // 
            // cardTickets
            // 
            cardTickets.BackColor = Color.White;
            cardTickets.Controls.Add(barTickets);
            cardTickets.Controls.Add(lblTicketsTitle);
            cardTickets.Controls.Add(label3);
            cardTickets.Dock = DockStyle.Fill;
            cardTickets.Location = new Point(560, 12);
            cardTickets.Margin = new Padding(0, 0, 10, 0);
            cardTickets.Name = "cardTickets";
            cardTickets.Size = new Size(270, 100);
            cardTickets.TabIndex = 8;
            // 
            // barTickets
            // 
            barTickets.BackColor = Color.FromArgb(229, 57, 70);
            barTickets.Dock = DockStyle.Left;
            barTickets.Location = new Point(0, 0);
            barTickets.Name = "barTickets";
            barTickets.Size = new Size(6, 100);
            barTickets.TabIndex = 9;
            // 
            // lblTicketsTitle
            // 
            lblTicketsTitle.AutoSize = true;
            lblTicketsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTicketsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTicketsTitle.Location = new Point(20, 18);
            lblTicketsTitle.Name = "lblTicketsTitle";
            lblTicketsTitle.Size = new Size(137, 20);
            lblTicketsTitle.TabIndex = 8;
            lblTicketsTitle.Text = "TỔNG VÉ ĐÃ BÁN";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(24, 30, 44);
            label3.Location = new Point(18, 44);
            label3.Name = "label3";
            label3.Size = new Size(215, 34);
            label3.TabIndex = 9;
            label3.Text = "0 đ";
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.White;
            cardTotal.Controls.Add(this.lblTotalValue);
            cardTotal.Controls.Add(this.lblTotalTitle);
            cardTotal.Controls.Add(barTotal);
            cardTotal.Dock = DockStyle.Fill;
            cardTotal.Location = new Point(280, 12);
            cardTotal.Margin = new Padding(0, 0, 10, 0);
            cardTotal.Name = "cardTotal";
            cardTotal.Size = new Size(270, 100);
            cardTotal.TabIndex = 8;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Font = new Font("Segoe UI", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblTotalValue.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblTotalValue.Location = new Point(18, 44);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new Size(215, 34);
            this.lblTotalValue.TabIndex = 11;
            this.lblTotalValue.Text = "0 đ";
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTotalTitle.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblTotalTitle.Location = new Point(20, 18);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new Size(147, 20);
            this.lblTotalTitle.TabIndex = 10;
            this.lblTotalTitle.Text = "TỔNG DOANH THU";
            // 
            // barTotal
            // 
            barTotal.BackColor = Color.FromArgb(37, 99, 235);
            barTotal.Dock = DockStyle.Left;
            barTotal.Location = new Point(0, 0);
            barTotal.Name = "barTotal";
            barTotal.Size = new Size(6, 100);
            barTotal.TabIndex = 9;
            // 
            // tlpBody
            // 
            tlpBody.BackColor = Color.White;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpBody.Controls.Add(panel1, 1, 0);
            tlpBody.Controls.Add(cardChart, 0, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 174);
            tlpBody.Margin = new Padding(0, 0, 6, 0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(14);
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpBody.Size = new Size(1121, 480);
            tlpBody.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvDoanhThuPhim);
            panel1.Controls.Add(lblTableTitle);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(621, 14);
            panel1.Margin = new Padding(6, 0, 0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(14);
            panel1.Size = new Size(486, 452);
            panel1.TabIndex = 0;
            // 
            // lblTableTitle
            // 
            lblTableTitle.Dock = DockStyle.Top;
            lblTableTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTableTitle.ForeColor = Color.FromArgb(24, 30, 44);
            lblTableTitle.Location = new Point(14, 14);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(458, 32);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "Chi tiết doanh thu theo phim";
            // 
            // dgvDoanhThuPhim
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDoanhThuPhim.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDoanhThuPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThuPhim.BackgroundColor = Color.White;
            dgvDoanhThuPhim.BorderStyle = BorderStyle.None;
            dgvDoanhThuPhim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThuPhim.Dock = DockStyle.Fill;
            dgvDoanhThuPhim.EnableHeadersVisualStyles = false;
            dgvDoanhThuPhim.Location = new Point(14, 46);
            dgvDoanhThuPhim.Name = "dgvDoanhThuPhim";
            dgvDoanhThuPhim.RowHeadersVisible = false;
            dgvDoanhThuPhim.RowHeadersWidth = 51;
            dgvDoanhThuPhim.RowTemplate.Height = 32;
            dgvDoanhThuPhim.Size = new Size(458, 392);
            dgvDoanhThuPhim.TabIndex = 1;
            // 
            // cardChart
            // 
            cardChart.Controls.Add(pnlBieuDo);
            cardChart.Controls.Add(lblChartTitle);
            cardChart.Dock = DockStyle.Fill;
            cardChart.Location = new Point(14, 14);
            cardChart.Margin = new Padding(0, 0, 6, 0);
            cardChart.Name = "cardChart";
            cardChart.Padding = new Padding(14);
            cardChart.Size = new Size(595, 452);
            cardChart.TabIndex = 1;
            // 
            // lblChartTitle
            // 
            lblChartTitle.Dock = DockStyle.Top;
            lblChartTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChartTitle.ForeColor = Color.FromArgb(24, 30, 44);
            lblChartTitle.Location = new Point(14, 14);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(567, 21);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Biểu đồ doanh thu vé theo phim";
            // 
            // pnlBieuDo
            // 
            pnlBieuDo.Dock = DockStyle.Fill;
            pnlBieuDo.Location = new Point(14, 35);
            pnlBieuDo.Name = "pnlBieuDo";
            pnlBieuDo.Size = new Size(567, 403);
            pnlBieuDo.TabIndex = 1;
            // 
            // ThongKe
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1121, 654);
            Controls.Add(tlpBody);
            Controls.Add(tlpKpi);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThongKe);
            Controls.Add(lblTongKy);
            Controls.Add(lblDenNgay);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9.5F);
            Name = "ThongKe";
            Text = "Thống kê doanh thu";
            pnlFilter.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            cardMovies.ResumeLayout(false);
            cardMovies.PerformLayout();
            cardToday.ResumeLayout(false);
            cardToday.PerformLayout();
            barToday.ResumeLayout(false);
            barToday.PerformLayout();
            cardTickets.ResumeLayout(false);
            cardTickets.PerformLayout();
            cardTotal.ResumeLayout(false);
            cardTotal.PerformLayout();
            tlpBody.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuPhim).EndInit();
            cardChart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlFilter;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblDenNgay;
        private Label lblTongKy;
        private Button btnThongKe;
        private Button btnLamMoi;
        private TableLayoutPanel tlpKpi;
        private Panel cardToday;
        private Panel barToday;
        private Label label1;
        private Label lblTodayTitle;
        private Label lblTodayValue;
        private Panel cardTotal;
        private Label lblTotalValue;
        private Label lblTotalTitle;
        private Label lblTotalTilte;
        private Panel barTotal;
        private Panel cardTickets;
        private Panel barTickets;
        private Label lblTicketsTitle;
        private Label label3;
        private Label label4;
        private Label lblMoviesValue;
        private Panel cardMovies;
        private Label lblMoviesTitle;
        private Panel barMovies;
        private TableLayoutPanel tlpBody;
        private Panel panel1;
        private DataGridView dgvDoanhThuPhim;
        private Label lblTableTitle;
        private Panel cardChart;
        private Panel pnlBieuDo;
        private Label lblChartTitle;
        private Label label2;
    }
}