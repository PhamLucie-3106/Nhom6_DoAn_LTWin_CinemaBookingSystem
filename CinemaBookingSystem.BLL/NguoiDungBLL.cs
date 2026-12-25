using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CinemaBookingSystem.DAL;
using CinemaBookingSystem.DAL.Models;

namespace CinemaBookingSystem.BLL
{
    public class NguoiDungBLL
    {
        private readonly NguoiDungDAL nguoiDungDAL = new NguoiDungDAL();

        public NguoiDung DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");

            var user = nguoiDungDAL.LayTheoTenDangNhap(tenDangNhap.Trim());

            if (user == null)
                throw new Exception("Tài khoản không tồn tại!");

            if (!user.TrangThai)
                throw new Exception("Tài khoản đã bị khóa!");

            if (user.MatKhauHash != matKhau)
                throw new Exception("Mật khẩu không chính xác!");

            return user;
        }
    }
}
