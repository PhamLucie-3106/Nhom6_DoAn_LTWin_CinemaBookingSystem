using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class SuatChieu
    {
        public int SuatChieuId { get; set; }
        public int PhimId { get; set; }
        public int PhongChieuId { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVeCoBan { get; set; }
        public string? TrangThai { get; set; }

        public Phim Phim { get; set; } = null!;
        public PhongChieu PhongChieu { get; set; } = null!;
    }
}
