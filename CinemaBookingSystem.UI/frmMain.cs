using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaBookingSystem.UI
{
    public partial class frmMain : Form
    {
        private Form currentFormChild;
        private Button currentActiveBtn;

        public frmMain()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void OpenChildForm(Form childForm, Button senderBtn, string title)
        {
            // 1. Đổi màu nút đang chọn (Active)
            if (currentActiveBtn != null)
            {
                currentActiveBtn.BackColor = Color.Transparent;
            }
            currentActiveBtn = senderBtn;
            currentActiveBtn.BackColor = Color.FromArgb(230, 57, 70); // Đỏ

            // 2. Đổi tiêu đề trên Header
            lblTieuDe.Text = title;

            // 3. Đóng Form con cũ và nhúng Form con mới vào pnlContent
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }






        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mặc định mở trang Thống kê khi vừa vào Main
            OpenChildForm(new frmThongKe(), btnThongKe, "Thống kê doanh thu");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe(), btnThongKe, "Thống kê doanh thu");
        }

        private void btnBanVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBanVe(), btnBanVe, "Bán vé / Đặt vé");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // hoặc hiện lại frmDangNhap
            }
        }



    }
}
