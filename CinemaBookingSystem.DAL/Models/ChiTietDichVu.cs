using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class ChiTietDichVu
    {
        public int HoaDonId { get; set; }
        public int DichVuId { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public HoaDon HoaDon { get; set; } = null!;
        public DichVu DichVu { get; set; } = null!;
    }
}
