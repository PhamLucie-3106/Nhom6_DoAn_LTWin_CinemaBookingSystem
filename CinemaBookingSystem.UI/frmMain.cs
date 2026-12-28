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
          
        }






        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mặc định mở trang Thống kê khi vừa vào Main
           
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBanVe_Click(object sender, EventArgs e)
        {
            
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // hoặc hiện lại frmDangNhap
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
