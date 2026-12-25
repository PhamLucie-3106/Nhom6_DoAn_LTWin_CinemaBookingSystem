using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class NguoiDung
    {
        public int NguoiDungId { get; set; }
        public string TenDangNhap { get; set; } = "";
        public string MatKhauHash { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string Email { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public int VaiTroId { get; set; }
        public bool TrangThai { get; set; } = true;

        public VaiTro VaiTro { get; set; } = null!;
    }
}
