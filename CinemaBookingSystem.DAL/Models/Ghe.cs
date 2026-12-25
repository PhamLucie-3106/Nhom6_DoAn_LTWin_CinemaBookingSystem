using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class Ghe
    {
        public int GheId { get; set; }
        public int PhongChieuId { get; set; }
        public string HangGhe { get; set; } = "";
        public int SoGhe { get; set; }
        public string MaGheHienThi { get; set; } = "";
        public string? LoaiGhe { get; set; }
        public decimal PhuThu { get; set; }

        public PhongChieu PhongChieu { get; set; } = null!;
    }
}
