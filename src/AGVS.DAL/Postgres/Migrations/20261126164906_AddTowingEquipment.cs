using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddTowingEquipment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "vehicles",
                columns: new[] { "vehicle_id", "category", "code", "guidelines", "manufacturer", "model_asset_key", "name", "specifications", "status" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8000-000000000101"), "Towbar", "TOWBAR_AERO", "Cần kéo đẩy tàu bay thân ống sơn vàng, vòng móc Ø trong 76 mm, bơm tay thuỷ lực nâng hạ. Dùng với xe F16D. Giáo trình M-096 trang 229, Phụ lục 3 §12.3 – 12.6.", "AERO Specialties", "Towbar_Aero2011067", "AERO SPECIALTIES 2011067", "[]", "Active" },
                    { new Guid("0199e5a0-0000-7000-8000-000000000102"), "Towbar", "TOWBAR_HYDRO", "Cần kéo đẩy nối xe F16D với càng trước tàu bay họ A318 – A321. Giáo trình M-096 Phụ lục 3 §12.3, §12.6.", "HYDRO", "Towbar", "HYDRO TOWA320S20RH1", "[]", "Active" },
                    { new Guid("0199e5a0-0000-7000-8000-000000000103"), "Dolly", "DOLLY_5FT", "Rơ-moóc chở container hành lý LD1 – LD3, sàn con lăn quay 360°, nối thành đoàn sau xe F4D. Giáo trình M-095 Phụ lục 2.", null, "Dolly", "DOLLY 5 FEET", "[]", "Active" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000101"));

            migrationBuilder.DeleteData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000102"));

            migrationBuilder.DeleteData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000103"));
        }
    }
}
