using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class Ve
    {
        public int VeId { get; set; }
        public int HoaDonId { get; set; }
        public int SuatChieuId { get; set; }
        public int GheId { get; set; }
        public decimal GiaVe { get; set; }
        public string MaVeQR { get; set; } = "";
        public string? TrangThai { get; set; }

        public HoaDon HoaDon { get; set; } = null!;
        public SuatChieu SuatChieu { get; set; } = null!;
        public Ghe Ghe { get; set; } = null!;
    }
}
