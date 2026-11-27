using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddReleaseDownloadCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "download_count",
                table: "client_releases",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "download_count",
                table: "client_releases");
        }
    }
}
