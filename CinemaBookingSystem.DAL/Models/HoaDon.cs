using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBookingSystem.DAL.Models
{
    public class HoaDon
    {
        public int HoaDonId { get; set; }
        public string MaGiaoDich { get; set; } = "";
        public int NguoiDungId { get; set; }
        public int SuatChieuId { get; set; }
        public int? KhuyenMaiId { get; set; }
        public decimal TongTienTruocGiam { get; set; }
        public decimal SoTienGiam { get; set; }
        public decimal TongThanhToan { get; set; }
        public string? PhuongThucTT { get; set; }
        public string? TrangThai { get; set; }

        public NguoiDung NguoiDung { get; set; } = null!;
        public SuatChieu SuatChieu { get; set; } = null!;
        public KhuyenMai? KhuyenMai { get; set; }
    }
}
