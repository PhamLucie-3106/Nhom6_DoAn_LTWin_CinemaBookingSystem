using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CinemaBookingSystem.DAL.Models;

namespace CinemaBookingSystem.DAL
{
    public class CinemaBookingSystemDbContext : DbContext
    {
        public DbSet<VaiTro> VaiTro { get; set; }
        public DbSet<NguoiDung> NguoiDung { get; set; }
        public DbSet<TheLoai> TheLoai { get; set; }
        public DbSet<Phim> Phim { get; set; }
        public DbSet<PhimTheLoai> PhimTheLoai { get; set; }
        public DbSet<PhongChieu> PhongChieu { get; set; }
        public DbSet<Ghe> Ghe { get; set; }
        public DbSet<SuatChieu> SuatChieu { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<KhuyenMai> KhuyenMai { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietDichVu> ChiTietDichVu { get; set; }
        public DbSet<Ve> Ve { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS01;Database=CinemaBookingSystemDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chỉ cần khai báo khóa chính kép cho 2 bảng trung gian
            modelBuilder.Entity<ChiTietDichVu>()
                .HasKey(ct => new { ct.HoaDonId, ct.DichVuId });

            modelBuilder.Entity<PhimTheLoai>()
                .HasKey(pt => new { pt.PhimId, pt.TheLoaiId });

            // Tránh lỗi multiple cascade paths trên SQL Server ở bảng Ve
            modelBuilder.Entity<Ve>()
                .HasOne(v => v.SuatChieu)
                .WithMany()
                .HasForeignKey(v => v.SuatChieuId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ve>()
                .HasOne(v => v.Ghe)
                .WithMany()
                .HasForeignKey(v => v.GheId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ve>()
                .HasOne(v => v.HoaDon)
                .WithMany()
                .HasForeignKey(v => v.HoaDonId)
                .OnDelete(DeleteBehavior.Restrict);






    modelBuilder.Entity<NguoiDung>().HasData(
    new NguoiDung
    {
        NguoiDungId = 1,
        TenDangNhap = "admin",
        MatKhauHash = "HASH_ADMIN",
        HoTen = "Nguyen Van A",
        Email = "admin@gmail.com",
        SoDienThoai = "0901234567",
        VaiTroId = 1,
        TrangThai = true
    },
    new NguoiDung
    {
        NguoiDungId = 2,
        TenDangNhap = "nhanvien",
        MatKhauHash = "HASH_NHANVIEN",
        HoTen = "Tran Thi B",
        Email = "nhanvien@gmail.com",
        SoDienThoai = "0912345678",
        VaiTroId = 2,
        TrangThai = true
    }
);
        }
    }
}
