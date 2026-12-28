namespace CinemaBookingSystem.UI
{
    partial class formTheLoai1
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
            pnlTop = new Panel();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            pnlRight = new Panel();
            pnlSpacer = new Panel();
            pnlCenter = new Panel();
            dgvTheLoai = new DataGridView();
            lblFormTitle = new Label();
            lblMa = new Label();
            this.lblTen = new Label();
            txtMaTheLoai = new TextBox();
            txtTenTheLoai = new TextBox();
            btnThem = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            pnlTop.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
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
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 19);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(280, 29);
            txtTimKiem.TabIndex = 0;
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
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(button5);
            pnlRight.Controls.Add(button3);
            pnlRight.Controls.Add(button4);
            pnlRight.Controls.Add(button2);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(txtTenTheLoai);
            pnlRight.Controls.Add(txtMaTheLoai);
            pnlRight.Controls.Add(this.lblTen);
            pnlRight.Controls.Add(lblMa);
            pnlRight.Controls.Add(lblFormTitle);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(642, 62);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(360, 561);
            pnlRight.TabIndex = 1;
            // 
            // pnlSpacer
            // 
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(630, 62);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(12, 561);
            pnlSpacer.TabIndex = 2;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(dgvTheLoai);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(0, 62);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(12);
            pnlCenter.Size = new Size(630, 561);
            pnlCenter.TabIndex = 3;
            // 
            // dgvTheLoai
            // 
            dataGridViewCellStyle3.BackColor = Color.FromArgb(248, 250, 252);
            dgvTheLoai.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.BorderStyle = BorderStyle.None;
            dgvTheLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTheLoai.Dock = DockStyle.Fill;
            dgvTheLoai.EnableHeadersVisualStyles = false;
            dgvTheLoai.Location = new Point(12, 12);
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.RowHeadersVisible = false;
            dgvTheLoai.RowHeadersWidth = 51;
            dgvTheLoai.RowTemplate.Height = 32;
            dgvTheLoai.Size = new Size(606, 537);
            dgvTheLoai.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(229, 57, 70);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(219, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "THÔNG TIN THỂ LOẠI";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMa.ForeColor = Color.FromArgb(24, 30, 44);
            lblMa.Location = new Point(16, 62);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(87, 20);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã thể loại";
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblTen.ForeColor = Color.FromArgb(24, 30, 44);
            this.lblTen.Location = new Point(16, 100);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new Size(94, 20);
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên thể loại ";
            // 
            // txtMaTheLoai
            // 
            txtMaTheLoai.Location = new Point(136, 60);
            txtMaTheLoai.Name = "txtMaTheLoai";
            txtMaTheLoai.Size = new Size(208, 29);
            txtMaTheLoai.TabIndex = 1;
            // 
            // txtTenTheLoai
            // 
            txtTenTheLoai.Location = new Point(136, 98);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(208, 29);
            txtTenTheLoai.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(100, 152);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(76, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.Location = new Point(196, 269);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "button1";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(206, 339);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "button1";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(62, 364);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 2;
            button4.Text = "button1";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(206, 434);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 2;
            button5.Text = "button1";
            button5.UseVisualStyleBackColor = true;
            // 
            // formTheLoai1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1002, 623);
            Controls.Add(pnlCenter);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "formTheLoai1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thể loại phim";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private Panel pnlRight;
        private Panel pnlSpacer;
        private Label label4;
        private Label label3;
        private Label lblMa;
        private Label lblTen;
        private Label lblFormTitle;
        private Panel pnlCenter;
        private DataGridView dgvTheLoai;
        private Button button5;
        private Button button3;
        private Button button4;
        private Button button2;
        private Button btnThem;
        private TextBox txtTenTheLoai;
        private TextBox txtMaTheLoai;
    }
}