using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// Mục "Cách sử dụng" của bảng Tổng quan 5 xe / thiết bị có sẵn là cách dùng xe thật, không phải phím trong bản mô phỏng (Duy 18/12). Chỉ đổi
    /// khi chữ còn đúng bản seed cũ: Training Manager đã sửa trên Portal thì giữ.
    /// </summary>
    public partial class CachSuDungXe : Migration
    {
        private static readonly (System.Guid Id, string Old, string New)[] Texts =
        [
            (ReferenceData.F16dId, "Đi quanh xe để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Ngồi vào ghế lái (nhắm vào cửa cabin, bấm F) để tìm hiểu bảng điều khiển.", "Đầu ca: thu chèn bánh, bật công tắc cắt mát, xoay khoá sang ON chờ màn EDM tự kiểm, để số N và gài phanh tay rồi mới khởi động. Chỉ chọn chế độ lái (2 bánh, 4 bánh, cua bò) khi xe đứng yên; đổi chiều tiến / lùi khi xe dưới 2 km/h. Lắp cần kéo vào móc trước để đẩy lùi tàu bay, móc sau để kéo tiến. Chạy không tải tối đa 25 km/h, tiếp cận cần kéo / tàu bay tối đa 5 km/h. Cuối ca: đỗ đúng ô, số N, gài phanh tay, tắt khoá, ngắt cắt mát, đặt chèn bánh."),
            (ReferenceData.F4dId, "Đi quanh xe để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Ngồi vào ghế lái (nhắm vào cabin hoặc tay nắm, bấm F) để tìm hiểu bảng đồng hồ và công tắc.", "Đầu ca: thu chèn bánh, lên ghế, bật nguồn chính, xoay chìa sang ON chờ đèn xông tắt, để số N và gài phanh tay rồi mới đề máy. Chọn số D / L để tiến, R để lùi, chỉ đổi số khi xe đứng yên. Nối dolly / moóc ở móc sau khi xe đã dừng hẳn và gài phanh tay; không kéo quá 4 dolly. Chạy trên đường công vụ tối đa 20 km/h, gần tàu bay tối đa 5 km/h. Cuối ca: đỗ đúng ô, số N, gài phanh tay, tắt máy, tắt nguồn chính, đặt chèn bánh."),
            (ReferenceData.TowbarAeroId, "Đi quanh cần kéo hoặc chuyển Xem 360° (Tab) để tìm hiểu 12 bộ phận; mở tab Xem hoạt động ở cụm Bơm tay (CK-09) hoặc Đầu kẹp càng mũi (CK-04) để xem thao tác gạt tay bơm nâng cần lắp càng mũi và thu bánh khỏi mặt sân.", "Gạt bơm tay nâng đầu kẹp ngang càng mũi, lắp đầu kẹp vào càng trước tàu bay và khoá cần khoá cam, cài chốt cắt; sau đó xe kéo đẩy mới lùi tới, cắm vòng móc kéo vào chốt kéo của xe. Thu bánh đỡ khỏi mặt sân trước khi kéo / đẩy. Tháo theo thứ tự ngược lại: hạ bánh, rút vòng móc khỏi xe rồi mới tháo đầu kẹp khỏi càng trước."),
            (ReferenceData.TowbarHydroId, "Đi quanh cần kéo để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Trình tự dùng: lắp đầu móc vào càng trước tàu bay trước, sau đó xe kéo đẩy mới tiếp cận vòng móc kéo; tháo theo thứ tự ngược lại.", "Lắp đầu móc vào càng trước tàu bay trước và khoá cần khoá, cài chốt cắt; sau đó xe kéo đẩy mới lùi tới, cắm vòng móc kéo vào chốt kéo của xe. Bơm tay thu bánh xe khỏi mặt sân trước khi kéo / đẩy. Tháo theo thứ tự ngược lại: hạ bánh, rút vòng móc khỏi xe rồi mới tháo đầu móc khỏi càng trước."),
            (ReferenceData.DollyId, "Đi quanh dolly để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Người lái xe đầu kéo kiểm tra, bảo dưỡng dolly hằng ngày trước khi đưa vào sử dụng.", "Xe đầu kéo lùi tới khi xe và dolly đã gài phanh, cắm vòng càng chữ A vào móc kéo sau và cài chốt, rồi nhả phanh dolly. Xếp container lên sàn con lăn, xoay sàn đúng hướng và cài chốt an toàn sau, hông trước khi kéo. Kéo chậm, ôm cua rộng; khi tháo, xe dừng hẳn, gài phanh dolly rồi mới rút chốt."),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (id, old, @new) in Texts) migrationBuilder.Sql(Update(id, old, @new));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (id, old, @new) in Texts) migrationBuilder.Sql(Update(id, @new, old));
        }

        private static string Update(System.Guid id, string from, string to) =>
            $"UPDATE vehicles SET overview = jsonb_set(overview, '{{usage}}', to_jsonb({Quote(to)}::text)) " +
            $"WHERE vehicle_id = '{id}' AND overview ->> 'usage' = {Quote(from)};";

        private static string Quote(string s) => "'" + s.Replace("'", "''") + "'";
    }
}
