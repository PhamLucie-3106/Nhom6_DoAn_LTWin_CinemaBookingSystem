using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CinemaBookingSystem.DAL.Models;

namespace CinemaBookingSystem.DAL
{
    public class NguoiDungDAL
    {
        public NguoiDung? LayTheoTenDangNhap(string tenDangNhap)
        {
            using var db = new CinemaBookingSystemDbContext();
            return db.NguoiDung.Include(x => x.VaiTro).FirstOrDefault(x => x.TenDangNhap == tenDangNhap);
        }
    }
}
