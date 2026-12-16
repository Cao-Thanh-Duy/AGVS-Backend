using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

// Loại phương tiện và kiểu chuyển động cho phương tiện tự thêm (contract.54).
public static partial class ReferenceData
{
    private static Guid VehicleTypeId(int n) => Guid.Parse($"0199e5a0-0000-7000-8054-{n:D12}");
    private static Guid ActionTypeId(int n) => Guid.Parse($"0199e5a0-0000-7000-8055-{n:D12}");

    // Thuộc tính, không phải trường static: ReferenceData.Vehicles nằm ở file partial khác nên thứ tự khởi tạo trường không chắc
    public static Guid TowbarTugTypeId => VehicleTypeId(1);
    public static Guid BaggageTractorTypeId => VehicleTypeId(2);
    public static Guid TowbarTypeId => VehicleTypeId(3);
    public static Guid DollyTypeId => VehicleTypeId(4);

    public static readonly VehicleType[] VehicleTypes =
    [
        new() { Id = TowbarTugTypeId, Code = "TOWBAR_TUG", Name = "Xe kéo đẩy tàu bay", Group = VehicleGroup.Vehicle, DisplayOrder = 1 },
        new() { Id = BaggageTractorTypeId, Code = "BAGGAGE_TRACTOR", Name = "Xe đầu kéo", Group = VehicleGroup.Vehicle, DisplayOrder = 2 },
        new() { Id = TowbarTypeId, Code = "TOWBAR", Name = "Cần kéo đẩy", Group = VehicleGroup.Equipment, DisplayOrder = 3 },
        new() { Id = DollyTypeId, Code = "DOLLY", Name = "Dolly", Group = VehicleGroup.Equipment, DisplayOrder = 4 },
        new() { Id = VehicleTypeId(5), Code = "CART", Name = "Moóc hàng", Group = VehicleGroup.Equipment, DisplayOrder = 5 },
        new() { Id = VehicleTypeId(6), Code = "SERVICE_VEHICLE", Name = "Xe phục vụ mặt đất", Group = VehicleGroup.Vehicle, DisplayOrder = 6 },
    ];

    /// <summary>
    /// Kiểu ô nhập trong param_schema: NUMBER, VECTOR3, BOOLEAN, CHOICE, TEXT, COLOR (#RRGGBB), CLIP (tên animation trong GLB).
    /// Trục, tâm xoay, độ dời theo hệ toạ độ của GLB (mét, Y lên, +Z đầu xe) ở tư thế gốc.
    /// </summary>
    public static readonly ActionType[] ActionTypes =
    [
        new()
        {
            Id = ActionTypeId(1), Code = "ROTATE", Name = "Xoay", RequiresNodes = true, DisplayOrder = 1,
            ParamSchema = """
                [{"key":"axis","label":"Trục xoay","type":"VECTOR3","required":true},
                 {"key":"pivot","label":"Tâm xoay (để trống = tâm của mảnh)","type":"VECTOR3"},
                 {"key":"fromDeg","label":"Từ góc","type":"NUMBER","min":-3600,"max":3600,"unit":"độ","defaultValue":"0"},
                 {"key":"toDeg","label":"Tới góc","type":"NUMBER","required":true,"min":-3600,"max":3600,"unit":"độ"},
                 {"key":"ease","label":"Nhịp chuyển động","type":"CHOICE","options":[{"value":"SMOOTH","label":"Êm đầu và cuối"},{"value":"LINEAR","label":"Đều"}],"defaultValue":"SMOOTH"},
                 {"key":"arrow","label":"Hiện mũi tên chỉ hướng","type":"BOOLEAN","defaultValue":"true"}]
                """,
        },
        new()
        {
            Id = ActionTypeId(2), Code = "TRANSLATE", Name = "Trượt", RequiresNodes = true, DisplayOrder = 2,
            ParamSchema = """
                [{"key":"axis","label":"Hướng trượt","type":"VECTOR3","required":true},
                 {"key":"fromM","label":"Từ vị trí","type":"NUMBER","min":-50,"max":50,"unit":"m","defaultValue":"0"},
                 {"key":"toM","label":"Tới vị trí","type":"NUMBER","required":true,"min":-50,"max":50,"unit":"m"},
                 {"key":"ease","label":"Nhịp chuyển động","type":"CHOICE","options":[{"value":"SMOOTH","label":"Êm đầu và cuối"},{"value":"LINEAR","label":"Đều"}],"defaultValue":"SMOOTH"},
                 {"key":"arrow","label":"Hiện mũi tên chỉ hướng","type":"BOOLEAN","defaultValue":"true"}]
                """,
        },
        new()
        {
            Id = ActionTypeId(3), Code = "SPIN", Name = "Quay liên tục", RequiresNodes = true, DisplayOrder = 3,
            ParamSchema = """
                [{"key":"axis","label":"Trục quay","type":"VECTOR3","required":true},
                 {"key":"pivot","label":"Tâm quay (để trống = tâm của mảnh)","type":"VECTOR3"},
                 {"key":"degPerSec","label":"Tốc độ quay","type":"NUMBER","required":true,"min":-3600,"max":3600,"unit":"độ/giây"},
                 {"key":"arrow","label":"Hiện mũi tên chỉ hướng","type":"BOOLEAN","defaultValue":"true"}]
                """,
        },
        new()
        {
            Id = ActionTypeId(4), Code = "LIGHT", Name = "Đèn", RequiresNodes = true, DisplayOrder = 4,
            ParamSchema = """
                [{"key":"mode","label":"Trạng thái","type":"CHOICE","required":true,"options":[{"value":"ON","label":"Bật"},{"value":"OFF","label":"Tắt"},{"value":"BLINK","label":"Nháy"},{"value":"STROBE","label":"Chớp"}]},
                 {"key":"color","label":"Màu (để trống = màu của mảnh)","type":"COLOR"},
                 {"key":"blinkHz","label":"Số lần nháy mỗi giây","type":"NUMBER","min":0.2,"max":10,"unit":"lần/giây","defaultValue":"1.5"}]
                """,
        },
        new()
        {
            Id = ActionTypeId(5), Code = "SHAKE", Name = "Rung", RequiresNodes = false, DisplayOrder = 5,
            ParamSchema = """
                [{"key":"amplitudeM","label":"Biên độ","type":"NUMBER","required":true,"min":0.0001,"max":0.2,"unit":"m"},
                 {"key":"frequencyHz","label":"Tần số","type":"NUMBER","min":0.5,"max":30,"unit":"Hz","defaultValue":"12"}]
                """,
        },
        new() { Id = ActionTypeId(6), Code = "HIGHLIGHT", Name = "Tô sáng", RequiresNodes = true, DisplayOrder = 6 },
        new()
        {
            Id = ActionTypeId(7), Code = "LABEL", Name = "Nhãn chữ", RequiresNodes = true, DisplayOrder = 7,
            ParamSchema = """
                [{"key":"text","label":"Nội dung nhãn","type":"TEXT","required":true,"max":60},
                 {"key":"offset","label":"Dời khỏi mảnh (m)","type":"VECTOR3"}]
                """,
        },
        new()
        {
            Id = ActionTypeId(8), Code = "CLIP", Name = "Animation có sẵn trong model", RequiresNodes = false, DisplayOrder = 8,
            ParamSchema = """
                [{"key":"clip","label":"Animation","type":"CLIP","required":true},
                 {"key":"speed","label":"Tốc độ","type":"NUMBER","min":0.1,"max":5,"unit":"lần","defaultValue":"1"},
                 {"key":"reverse","label":"Chạy ngược","type":"BOOLEAN","defaultValue":"false"}]
                """,
        },
        new()
        {
            // Clip trạng thái của bộ phận (quy ước P_ trong Blender): target 0 = nghỉ, 100 = hết clip.
            Id = ActionTypeId(9), Code = "STATE", Name = "Đổi trạng thái bộ phận", RequiresNodes = false, DisplayOrder = 9,
            MinClientVersion = "1.0.32",
            ParamSchema = """
                [{"key":"component","label":"Bộ phận","type":"COMPONENT","required":true},
                 {"key":"target","label":"Trạng thái","type":"NUMBER","min":0,"max":100,"unit":"%","required":true,"defaultValue":"100"}]
                """,
        },
    ];
}
