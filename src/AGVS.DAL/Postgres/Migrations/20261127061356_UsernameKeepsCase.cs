using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>Tên đăng nhập lưu đúng chữ hoa / thường (AGVS.CT-Duy, Duy 27/11); duy nhất không phân biệt hoa thường qua lower(username).</summary>
    public partial class UsernameKeepsCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_users_username",
                table: "users");

            // EF không khai được index biểu thức; tra cứu tên đăng nhập dùng lower(username) nên index này phục vụ cả tìm lẫn chống trùng
            migrationBuilder.Sql("CREATE UNIQUE INDEX ix_users_username_lower ON users (lower(username));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_users_username_lower;");
            migrationBuilder.Sql("UPDATE users SET username = lower(username);");

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
                unique: true);
        }
    }
}
