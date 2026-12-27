using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaBookingSystem.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ThemTaiKhoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "NguoiDung",
                columns: new[] { "NguoiDungId", "Email", "HoTen", "MatKhauHash", "SoDienThoai", "TenDangNhap", "TrangThai", "VaiTroId" },
                values: new object[,]
                {
                    { 1, "admin@gmail.com", "Nguyen Van A", "HASH_ADMIN", "0901234567", "admin", true, 1 },
                    { 2, "nhanvien@gmail.com", "Tran Thi B", "HASH_NHANVIEN", "0912345678", "nhanvien", true, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NguoiDung",
                keyColumn: "NguoiDungId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "NguoiDung",
                keyColumn: "NguoiDungId",
                keyValue: 2);
        }
    }
}
