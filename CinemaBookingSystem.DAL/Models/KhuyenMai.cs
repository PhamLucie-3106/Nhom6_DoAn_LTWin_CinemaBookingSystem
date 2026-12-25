using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class KhuyenMai
    {
        public int KhuyenMaiId { get; set; }
        public string MaCode { get; set; } = "";
        public string? LoaiGiam { get; set; }
        public decimal GiaTriGiam { get; set; }
        public decimal GiaTriDonToiThieu { get; set; }
        public int SoLuongToiDa { get; set; }
        public int DaSuDung { get; set; }
    }
}
