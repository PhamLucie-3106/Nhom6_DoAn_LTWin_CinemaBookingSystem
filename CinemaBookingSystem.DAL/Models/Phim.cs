using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class Phim
    {
        public int PhimId { get; set; }
        public string TenPhim { get; set; } = "";
        public int ThoiLuongPhut { get; set; }
        public DateTime NgayKhoiChieu { get; set; }
        public string? DoTuoi { get; set; }
        public string? TrangThai { get; set; }
    }
}
