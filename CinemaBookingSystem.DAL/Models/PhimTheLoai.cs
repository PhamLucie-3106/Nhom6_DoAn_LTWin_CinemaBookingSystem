using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class PhimTheLoai
    {
        public int PhimId { get; set; }
        public int TheLoaiId { get; set; }

        public Phim Phim { get; set; } = null!;
        public TheLoai TheLoai { get; set; } = null!;
    }
}
