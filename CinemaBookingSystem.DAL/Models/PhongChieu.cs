using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class PhongChieu
    {
        public int PhongChieuId { get; set; }
        public string TenPhong { get; set; } = "";
        public string? LoaiPhong { get; set; }
        public int SoHangGhe { get; set; }
        public int SoGheMoiHang { get; set; }
    }
}
