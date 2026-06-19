using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PRN232.LMS.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class Lab2AuthAndSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Student",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentCode",
                table: "Student",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                columns: table => new
                {
                    RefreshTokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_RefreshToken_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 1,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000001", "SE19801" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 2,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000002", "SE19802" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 3,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000003", "SE19803" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 4,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000004", "SE19804" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 5,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000005", "SE19805" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 6,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000006", "SE19806" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 7,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000007", "SE19807" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 8,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000008", "SE19808" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 9,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000009", "SE19809" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 10,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000010", "SE19810" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 11,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000011", "SE19811" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 12,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000012", "SE19812" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 13,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000013", "SE19813" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 14,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000014", "SE19814" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 15,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000015", "SE19815" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 16,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000016", "SE19816" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 17,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000017", "SE19817" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 18,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000018", "SE19818" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 19,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000019", "SE19819" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 20,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000020", "SE19820" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 21,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000021", "SE19821" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 22,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000022", "SE19822" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 23,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000023", "SE19823" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 24,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000024", "SE19824" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 25,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000025", "SE19825" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 26,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000026", "SE19826" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 27,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000027", "SE19827" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 28,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000028", "SE19828" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 29,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000029", "SE19829" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 30,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000030", "SE19830" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 31,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000031", "SE19831" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 32,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000032", "SE19832" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 33,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000033", "SE19833" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 34,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000034", "SE19834" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 35,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000035", "SE19835" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 36,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000036", "SE19836" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 37,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000037", "SE19837" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 38,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000038", "SE19838" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 39,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000039", "SE19839" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 40,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000040", "SE19840" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 41,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000041", "SE19841" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 42,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000042", "SE19842" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 43,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000043", "SE19843" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 44,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000044", "SE19844" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 45,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000045", "SE19845" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 46,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000046", "SE19846" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 47,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000047", "SE19847" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 48,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000048", "SE19848" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 49,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000049", "SE19849" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentId",
                keyValue: 50,
                columns: new[] { "Phone", "StudentCode" },
                values: new object[] { "+84900000050", "SE19850" });

            migrationBuilder.CreateIndex(
                name: "IX_Student_StudentCode",
                table: "Student",
                column: "StudentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_UserId",
                table: "RefreshToken",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Username",
                table: "User",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshToken");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropIndex(
                name: "IX_Student_StudentCode",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "StudentCode",
                table: "Student");
        }
    }
}
