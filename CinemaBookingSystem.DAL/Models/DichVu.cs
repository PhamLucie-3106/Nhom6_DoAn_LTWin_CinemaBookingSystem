using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class DichVu
    {
        public int DichVuId { get; set; }
        public string TenDichVu { get; set; } = "";
        public decimal DonGia { get; set; }
        public bool TrangThai { get; set; } = true;
    }
}
