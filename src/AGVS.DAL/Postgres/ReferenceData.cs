using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

/// <summary>
/// Dữ liệu tham chiếu đi kèm migration (HasData) — Id cố định để migration không đổi mỗi lần build (BE-02 phần 1).
/// Nguồn: SRS v7.0 Table 26 (kịch bản), BR-14 (tốc độ), BR-16 (va chạm CRITICAL), giáo trình VJC-VJAA-M-095 / M-096.
/// Bước chi tiết của kịch bản (scenario_objectives, scenario_steps) và 29 bài LEARN/PRACTICE seed ở BE-02 phần 2,
/// theo đặc tả trong docs/exercises/AGVS_Scenarios_19.drawio và AGVS_Exercises_10.drawio.
/// </summary>
public static partial class ReferenceData
{
    public static readonly Guid F16dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000016");
    public static readonly Guid F4dId = Guid.Parse("0199e5a0-0000-7000-8000-000000000004");
    /// <summary>Thiết bị kéo đẩy (Unity S-02 tab "Thiết bị kéo đẩy"): 2 cần kéo F16D dùng, dolly F4D kéo.</summary>
    public static readonly Guid TowbarAeroId = Guid.Parse("0199e5a0-0000-7000-8000-000000000101");
    public static readonly Guid TowbarHydroId = Guid.Parse("0199e5a0-0000-7000-8000-000000000102");
    public static readonly Guid DollyId = Guid.Parse("0199e5a0-0000-7000-8000-000000000103");

    /// <summary>Khoá học "Khoá chung" (hội đồng 12/12): lớp có từ trước khi có khoá học được gom vào đây.</summary>
    public static readonly Guid DefaultCourseId = Guid.Parse("0199e5a0-0000-7000-8003-000000000001");
    public const string DefaultCourseCode = "CHUNG";
    public static readonly DateTimeOffset CourseSeeded = new(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);

    public static readonly Guid M095Id = Guid.Parse("0199e5a0-0000-7000-8001-000000000095");
    public static readonly Guid M096Id = Guid.Parse("0199e5a0-0000-7000-8001-000000000096");
    public static readonly Guid TsnApronMapId = Guid.Parse("0199e5a0-0000-7000-8002-000000000001");

    private static readonly DateTimeOffset Seeded = new(2026, 11, 9, 0, 0, 0, TimeSpan.Zero);
    private static Guid Id(int group, int n) => Guid.Parse($"0199e5a0-0000-7000-80{group:D2}-{n:D12}");

    public static readonly Vehicle[] Vehicles =
    [
        new()
        {
            Id = F16dId,
            Code = "F16D",
            Name = "BLISS-FOX F16D",
            Category = VehicleKind.TowbarTug,
            TypeId = TowbarTugTypeId,
            Manufacturer = "BLISS-FOX",
            Guidelines = "Xe kéo đẩy tàu bay dùng towbar (A320, A321). Giáo trình M-096.",
            ModelAssetKey = "F16D",
        },
        new()
        {
            Id = F4dId,
            Code = "F4D",
            Name = "BLISS-FOX F4D",
            Category = VehicleKind.BaggageTractor,
            TypeId = BaggageTractorTypeId,
            Manufacturer = "BLISS-FOX",
            Guidelines = "Xe đầu kéo dolly hành lý, hàng hoá, rơ-moóc GPU. Giáo trình M-095.",
            ModelAssetKey = "F4D",
        },
        // Thiết bị kéo đẩy — ModelAssetKey = tên prefab trong Unity (Prefabs/Equipment). Thông số điền lúc khởi tạo CSDL
        // (VehicleComponentSeedService, lấy từ mục tổng quan của danh mục Unity) để không ghi đè bản Training Manager đã sửa.
        new()
        {
            Id = TowbarAeroId,
            Code = "TOWBAR_AERO",
            Name = "AERO SPECIALTIES 2011067",
            Category = VehicleKind.Towbar,
            TypeId = TowbarTypeId,
            Manufacturer = "AERO Specialties",
            Guidelines = "Cần kéo đẩy tàu bay thân ống sơn vàng, vòng móc Ø trong 76 mm, bơm tay thuỷ lực nâng hạ. Dùng với xe F16D. Giáo trình M-096 trang 229, Phụ lục 3 §12.3 – 12.6.",
            ModelAssetKey = "Towbar_Aero2011067",
        },
        new()
        {
            Id = TowbarHydroId,
            Code = "TOWBAR_HYDRO",
            Name = "HYDRO TOWA320S20RH1",
            Category = VehicleKind.Towbar,
            TypeId = TowbarTypeId,
            Manufacturer = "HYDRO",
            Guidelines = "Cần kéo đẩy nối xe F16D với càng trước tàu bay họ A318 – A321. Giáo trình M-096 Phụ lục 3 §12.3, §12.6.",
            ModelAssetKey = "Towbar",
        },
        new()
        {
            Id = DollyId,
            Code = "DOLLY_5FT",
            Name = "DOLLY 5 FEET",
            Category = VehicleKind.Dolly,
            TypeId = DollyTypeId,
            Guidelines = "Rơ-moóc chở container hành lý LD1 – LD3, sàn con lăn quay 360°, nối thành đoàn sau xe F4D. Giáo trình M-095 Phụ lục 2.",
            ModelAssetKey = "Dolly",
        },
    ];

    public static readonly Syllabus[] Syllabi =
    [
        new()
        {
            Id = M095Id,
            Code = "VJC-VJAA-M-095",
            Title = "Huấn luyện ban đầu: Điều khiển xe đầu kéo",
            Issue = "02",
            Revision = "01",
            IssueDate = new DateOnly(2025, 5, 20),
        },
        new()
        {
            Id = M096Id,
            Code = "VJC-VJAA-M-096",
            Title = "Huấn luyện ban đầu: Điều khiển xe kéo đẩy tàu bay dùng cần kéo đẩy",
            Issue = "03",
            Revision = "00",
            IssueDate = new DateOnly(2026, 3, 13),
        },
    ];

    /// <summary>
    /// Sân đỗ Tân Sơn Nhất (scene Apron_TSN). Mã tuyến, vị trí đỗ, điểm xuất phát dùng chung với Unity; toạ độ chi tiết
    /// nằm trong scene. speed_zones theo BR-14 (SRS 3.5.4) kèm mục giáo trình.
    /// </summary>
    public static readonly ApronMap[] Maps =
    [
        new()
        {
            Id = TsnApronMapId,
            Code = "TSN-APRON",
            Name = "Sân đỗ Tân Sơn Nhất (khu vực tập)",
            Routes = """
                [{"code":"SVC-T1","name":"Đường công vụ bãi xe – vị trí đỗ"},
                 {"code":"SVC-T1-RETURN","name":"Đường công vụ chiều về"},
                 {"code":"ULD-LOADER-A320","name":"Tiếp cận xe nâng ULD"},
                 {"code":"BELT-LOADER-A320","name":"Tiếp cận băng chuyền"},
                 {"code":"GPU-A320","name":"Đưa GPU vào ô cạnh mũi tàu bay"},
                 {"code":"DOLLY-BAY","name":"Lùi dolly vào ô thẳng / 90°"},
                 {"code":"CHECK-COURSE","name":"Bãi tập tiến, lùi, vào cua"},
                 {"code":"TOWBAR-APPROACH","name":"Tiếp cận càng mũi A320"},
                 {"code":"PB-01","name":"Tuyến đẩy lùi PB-01"},
                 {"code":"TOW-FWD-01","name":"Kéo tiến đến vị trí mới"}]
                """,
            Stands = """[{"code":"STAND-20","aircraft":"A320"},{"code":"STAND-30","aircraft":"A320"}]""",
            StartPoints = """
                [{"code":"PARKING-AREA","name":"Bãi đỗ xe mặt đất"},
                 {"code":"RED-LINE","name":"Ngoài vạch đỏ khu phục vụ"},
                 {"code":"WAITING-POINT","name":"Điểm chờ cách tàu bay 7,5 m"},
                 {"code":"STAND-20-NOSE","name":"Trước càng mũi A320 vị trí 20"},
                 {"code":"STAND-30-NOSE","name":"Trước càng mũi A320 vị trí 30 (kéo tiến)"}]
                """,
            SpeedZones = """
                [{"vehicle":"F4D","zone":"SERVICE_ROAD","limitKmh":20,"source":"M-095 §5.2.2 b) (tr. 5-10)"},
                 {"vehicle":"F4D","zone":"NEAR_AIRCRAFT","limitKmh":5,"source":"M-095 §5.2.2 b) (tr. 5-8)"},
                 {"vehicle":"F16D","zone":"UNLADEN","limitKmh":25,"source":"M-096 §8.1.2 b)"},
                 {"vehicle":"F16D","zone":"TOWBAR_APPROACH","limitKmh":5,"source":"M-096 §8.3.2"},
                 {"vehicle":"F16D","zone":"PUSHBACK","limitKmh":5,"source":"M-096 §8.2.2 (tr. 8-8)"}]
                """,
        },
    ];

    /// <summary>Preset thời tiết mặc định (SRS 3.5.2); ngày/đêm thuộc bài, không thuộc preset.</summary>
    public static readonly WeatherPreset[] WeatherPresets =
    [
        new() { Id = Id(3, 1), Name = "Trời quang", Weather = Weather.Clear, VisibilityM = 10000, SurfaceFriction = 1.00m },
        new() { Id = Id(3, 2), Name = "Mưa nhẹ", Weather = Weather.Rain, Intensity = WeatherIntensity.Light, VisibilityM = 2000, SurfaceFriction = 0.80m },
        new() { Id = Id(3, 3), Name = "Mưa to", Weather = Weather.Rain, Intensity = WeatherIntensity.Heavy, VisibilityM = 400, SurfaceFriction = 0.55m },
        new() { Id = Id(3, 4), Name = "Sương mù nhẹ", Weather = Weather.Fog, Intensity = WeatherIntensity.Light, VisibilityM = 800, SurfaceFriction = 0.95m },
        new() { Id = Id(3, 5), Name = "Sương mù dày", Weather = Weather.Fog, Intensity = WeatherIntensity.Heavy, VisibilityM = 150, SurfaceFriction = 0.90m },
    ];

    public static readonly Guid ClearPresetId = Id(3, 1);

    /// <summary>
    /// Quy tắc chấm mặc định (SRS 3.5.3): điểm trừ mặc định và khoảng giảng viên được chỉnh (BR-24). Mức theo diagram mẫu
    /// và StepEngine của Unity: Nhẹ 5, Nặng 10, Nghiêm trọng 20. Va chạm tàu bay/người luôn CRITICAL (BR-16).
    /// Ba dòng cuối thay cho system_settings: ngưỡng đạt, giới hạn thời gian (phút), dung sai quá tốc (giây).
    /// </summary>
    public static readonly ScoreRule[] ScoreRules =
    [
        Rule(1, "COLLISION_CRITICAL", 100, 100, 100, critical: true),
        Rule(2, "COLLISION", 20, 10, 50),
        Rule(3, "OVERSPEED", 10, 5, 30),
        Rule(4, "OFF_ROUTE", 10, 5, 30),
        Rule(5, "STEP_MISSING", 10, 5, 30),
        Rule(6, "STEP_ORDER", 10, 5, 30),
        Rule(7, "STOP_POSITION", 10, 5, 30),
        Rule(8, "LIGHTS", 5, 0, 20),
        Rule(9, "PARKING_BRAKE", 5, 0, 20),
        Rule(10, "CHAIN_UNSTABLE", 10, 5, 30),
        Rule(11, "TOW_ANGLE", 10, 5, 30),
        Rule(12, "SIGNAL_IGNORED", 20, 10, 50),
        Rule(13, "DEFECT_NOT_REPORTED", 20, 10, 50),
        Rule(14, "EMERGENCY_TIMEOUT", 20, 10, 50),
        Rule(15, "TIME_LIMIT", 10, 0, 30),
        Rule(16, "PASS_THRESHOLD", 80, 50, 100),
        Rule(17, "TIME_LIMIT_MIN", 15, 1, 120),
        Rule(18, "OVERSPEED_TOLERANCE_SEC", 2, 1, 5),
        // Duy 07/12: quá thời gian ước tính của giai đoạn (scenarios.estimated_minutes) — Nặng 10, bài vẫn làm tiếp
        Rule(19, ScenarioOvertimeRule, 10, 5, 30),
        // Thái An 08/12: ra ngoài khu vực hoạt động của sân đỗ quá 10 giây — lỗi chí mạng, trừ hết điểm, bài kết thúc
        Rule(20, OutOfBoundsRule, 100, 100, 100, critical: true),
        // Duy 09/12 (contract.45): loại lỗi Nguy hiểm riêng — Unity ghi khi lỗi thường ở mức Nghiêm trọng, Portal hiện đúng Nguy hiểm
        Rule(21, "TOW_ANGLE_LIMIT", 100, 100, 100, critical: true),
        Rule(22, "CHAIN_JACKKNIFE", 100, 100, 100, critical: true),
        Rule(23, "UNDER_AIRCRAFT", 100, 100, 100, critical: true),
        Rule(24, "HITCH_PIN_MISSING", 100, 100, 100, critical: true),
        Rule(25, "STOP_POSITION_FAIL", 100, 100, 100, critical: true),
        Rule(26, "LEAVE_SEAT_RUNNING", 100, 100, 100, critical: true),
        Rule(27, "UNSAFE_OPERATION", 100, 100, 100, critical: true),
        // Hội đồng 12/12 (contract.56): mốc xếp loại. Hoàng 19/12 (contract.66): điểm từng bài, điểm TB tổng kết, thời gian xếp riêng
        Rule(28, "LEVEL_EXCELLENT_SCORE", 90, 0, 100),
        Rule(29, "LEVEL_FAST_TIME", 80, 10, 300),
        Rule(30, "LEVEL_GOOD_SCORE", 80, 0, 100),
        Rule(31, "LEVEL_ON_TIME", 100, 10, 300),
        Rule(32, "LEVEL_SUMMARY_EXCELLENT", 80, 0, 100),
        Rule(33, "LEVEL_SUMMARY_GOOD", 65, 0, 100),
        Rule(34, "LEVEL_SUMMARY_AVERAGE", 50, 0, 100),
    ];

    /// <summary>Loại lỗi luôn Nguy hiểm (không bỏ cờ critical được ở W-06): va chạm tàu bay / người, ra ngoài khu vực, 7 loại Nguy hiểm riêng.</summary>
    public static readonly string[] AlwaysCriticalRules =
        ["COLLISION_CRITICAL", OutOfBoundsRule, "TOW_ANGLE_LIMIT", "CHAIN_JACKKNIFE", "UNDER_AIRCRAFT", "HITCH_PIN_MISSING", "STOP_POSITION_FAIL", "LEAVE_SEAT_RUNNING", "UNSAFE_OPERATION"];

    private static ScoreRule Rule(int n, string key, short def, short min, short max, bool critical = false) =>
        new() { Id = Id(4, n), RuleKey = key, DefaultValue = def, MinValue = min, MaxValue = max, Critical = critical, GroupKey = MistakeGroups.Of(key), UpdatedAt = Seeded };

    /// <summary>
    /// Trọng số chấm điểm mặc định (nhận xét hội đồng 12/12): hệ số 4 nhóm lỗi = 1 (chưa nghiêng nhóm nào), khoảng 0,5 – 2;
    /// trọng số giai đoạn mặc định 1, người soạn chọn 1 – 5. Mặc định cho điểm giống trước khi có trọng số.
    /// </summary>
    public static readonly ScoringWeight[] ScoringWeights =
    [
        Weight(1, MistakeGroups.Safety, "An toàn", 1m, 0.5m, 2m),
        Weight(2, MistakeGroups.Procedure, "Quy trình", 1m, 0.5m, 2m),
        Weight(3, MistakeGroups.Driving, "Kỹ năng lái", 1m, 0.5m, 2m),
        Weight(4, MistakeGroups.Time, "Thời gian", 1m, 0.5m, 2m),
        Weight(5, MistakeGroups.Stage, "Trọng số giai đoạn", 1m, 1m, 5m),
    ];

    private static ScoringWeight Weight(int n, string key, string label, decimal value, decimal min, decimal max) =>
        new() { Id = Id(17, n), Key = key, Label = label, Value = value, MinValue = min, MaxValue = max, DisplayOrder = (short)n, UpdatedAt = Seeded };

    // Danh mục sự cố cố định (SRS 3.12.8, BR-10); kịch bản chỉ liệt kê sự cố được phép chèn + trigger mặc định
    /// <summary>Danh mục sự cố cố định của Simulation Client (SRS Table 26/27); fault_options chỉ chọn trong danh mục này (BR-10).</summary>
    public static readonly string[] FaultCodes =
        ["BRAKE_FAILURE", "OBSTACLE", "WARNING_LIGHT", "GROUND_CONTROL_STOP", "TOWBAR_DISCONNECTED", "SHEAR_PIN_SHEARED", "HEADSET_LOST"];

    private static string Faults(params (string Code, string Trigger, int MaxReactionSec)[] faults) =>
        "[" + string.Join(",", faults.Select(f => $$"""{"code":"{{f.Code}}","trigger":{{f.Trigger}},"maxReactionSec":{{f.MaxReactionSec}}}""")) + "]";

    private const string AtTime60 = """{"type":"TIME","value":60}""";
    private const string AtStep2 = """{"type":"STEP","value":2}""";
    private static readonly (string, string, int) BrakeFailure = ("BRAKE_FAILURE", AtTime60, 10);
    private static readonly (string, string, int) Obstacle = ("OBSTACLE", AtTime60, 5);
    private static readonly (string, string, int) WarningLight = ("WARNING_LIGHT", AtTime60, 15);
    private static readonly (string, string, int) GroundControlStop = ("GROUND_CONTROL_STOP", AtTime60, 5);
    private static readonly (string, string, int) TowbarDisconnected = ("TOWBAR_DISCONNECTED", AtStep2, 5);
    private static readonly (string, string, int) ShearPinSheared = ("SHEAR_PIN_SHEARED", AtStep2, 5);
    private static readonly (string, string, int) HeadsetLost = ("HEADSET_LOST", AtStep2, 5);

    /// <summary>31 kịch bản: 19 kịch bản chính (SRS Table 26, mã chốt 09/11/2026) và 12 kịch bản nối (G-10 – G-13, T-11 – T-18); tên và mô tả tiếng Việt cho giao diện (NFR-01).</summary>
    public static readonly Scenario[] Scenarios =
    [
        Sc(1, "S01-F4D-KiemTraXe", F4dId, M095Id, ExerciseGroup.VehicleCheck, "Kiểm tra xe trước khi vận hành", "4.1, 4.3, 4.4",
            "Nhận biết bộ phận và đèn báo, kiểm tra khi tắt máy, tìm và báo lỗi cài sẵn (rò rỉ, hư hỏng).", []),
        Sc(2, "S02-F4D-KhoiDong", F4dId, M095Id, ExerciseGroup.BasicDriving, "Khởi động động cơ", "3.1",
            "Số N, phanh tay; vặn khoá 1/4 vòng, chờ đèn sấy; START không quá 30 giây, nghỉ 20 giây trước khi thử lại; đọc đèn báo và đồng hồ.", [WarningLight]),
        Sc(3, "S03-F4D-TienLuiLai", F4dId, M095Id, ExerciseGroup.BasicDriving, "Chạy tiến, lùi và đánh lái", "3.2, 3.3",
            "Dùng số D, L, R, phanh tay và phanh chân, thử phanh, qua khúc cua, lùi thẳng theo vạch, không kéo rơ-moóc.", [BrakeFailure, Obstacle]),
        Sc(4, "S04-F4D-DungDoTatMay", F4dId, M095Id, ExerciseGroup.BasicDriving, "Dừng, đỗ xe và tắt máy", "3.4",
            "Phanh nhẹ, về N, cài phanh tay, đỗ trong ô, tắt máy, chèn bánh.", [BrakeFailure]),
        Sc(5, "S05-F4D-DollyXeNangULD", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Đưa dolly đến xe nâng ULD", "5.2",
            "Kéo dolly từ ngoài vạch đỏ vào khu phục vụ, tiếp cận xe nâng ULD (tiến hoặc lùi) không quá 5 km/h theo tín hiệu, dừng đúng điểm.", [Obstacle, BrakeFailure, WarningLight]),
        Sc(6, "S06-F4D-XeHangBangChuyen", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Đưa xe hàng đến băng chuyền", "5.2.2",
            "Chỉ tiếp cận khi băng chuyền đã vào vị trí, không quá 5 km/h theo tín hiệu; dừng cách 10–15 cm; rời đi không quá 5 km/h.", [BrakeFailure, Obstacle]),
        Sc(7, "S07-F4D-RoMoocGPU", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Đưa rơ-moóc GPU đến tàu bay", "5.2.4",
            "Tiếp cận từ phía sau khi tàu bay đã dừng, chèn bánh, tắt động cơ và đèn chống va chạm; đặt GPU vào ô cạnh mũi tàu bay.", [GroundControlStop, Obstacle]),
        Sc(8, "S08-F4D-LuiDollyVaoO", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Lùi dolly vào ô đỗ", "8.2.1",
            "Lùi một dolly vào ô thẳng hoặc ô 90° không gập góc, không chạm thiết bị bên cạnh.", [Obstacle]),
        Sc(9, "S09-F4D-NoiThaoRoMooc", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Nối và tháo rơ-moóc", "5.1, 5.2.2, 5.2.4",
            "Nối hoặc tháo dolly, xe hàng, rơ-moóc GPU đúng thứ tự; cố định xe và rơ-moóc bằng phanh tay, chèn bánh trước khi rời ghế.", []),
        Sc(10, "S10-F4D-KeoDuongCongVu", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Kéo rơ-moóc trên đường công vụ", "5.1, 8.2.1",
            "Kéo rơ-moóc giữa bãi đỗ và vị trí đỗ tàu bay đúng làn, không quá 20 km/h, vào cua đủ rộng, nhường tàu bay đang lăn ở giao cắt.", [WarningLight, BrakeFailure, Obstacle]),
        Sc(11, "S01-F16D-KiemTraXeVaCan", F16dId, M096Id, ExerciseGroup.VehicleCheck, "Kiểm tra xe và cần kéo", "7, 12.6",
            "Nhận biết bộ phận và màn hình; kiểm tra xe, thuỷ lực và towbar (chốt cắt, chốt dự phòng, bánh) khi tắt máy; chọn đúng towbar cho A320.", []),
        Sc(12, "S02-F16D-KhoiDong", F16dId, M096Id, ExerciseGroup.BasicDriving, "Khởi động động cơ", "2.5.1",
            "Bật cầu dao ắc quy, phanh tay, số N; ON rồi START không quá 30 giây; hâm nóng máy, kiểm tra đèn báo và đồng hồ trước khi chạy.", [WarningLight]),
        Sc(13, "S03-F16D-TienLuiCheDoLai", F16dId, M096Id, ExerciseGroup.BasicDriving, "Chạy tiến, lùi và chọn chế độ lái", "2.5.2 – 2.5.4",
            "Chạy tiến, lùi đúng thứ tự; chỉ đổi chế độ lái khi xe dừng; không quá 25 km/h khi không tải.", [BrakeFailure, Obstacle]),
        Sc(14, "S04-F16D-DungDoTatMay", F16dId, M096Id, ExerciseGroup.BasicDriving, "Dừng, đỗ xe và tắt máy", "2.5.5",
            "Dừng nhẹ, về N, phanh tay, tắt máy, ngắt cầu dao, chèn bánh.", [BrakeFailure]),
        Sc(15, "S05-F16D-ChayKemCan", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Chạy kèm cần kéo đến và rời tàu bay", "8.2.2",
            "Chạy xe có lắp towbar giữa bãi đỗ và điểm chờ cách tàu bay 7,5 m, thử phanh trước khu phục vụ.", [BrakeFailure, Obstacle]),
        Sc(16, "S06-F16D-TiepCanNoiCan", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Tiếp cận và nối cần với tàu bay", "8.2.2, 8.3",
            "Tiếp cận càng mũi (tiến hoặc lùi) dưới 5 km/h theo tín hiệu tai nghe, thẳng vòng kéo, nối khi đã cài phanh tay.", [TowbarDisconnected, Obstacle]),
        Sc(17, "S07-F16D-PushbackA320", F16dId, M096Id, ExerciseGroup.Pushback, "Đẩy lùi tàu bay A320 theo tuyến", "8.5",
            "Chờ \"brakes released, OK for pushback\", đẩy không quá 5 km/h theo tuyến PB-01 trong giới hạn góc càng mũi theo tín hiệu, dừng và cài phanh tay.", [ShearPinSheared, HeadsetLost, Obstacle]),
        Sc(18, "S08-F16D-KeoTienA320", F16dId, M096Id, ExerciseGroup.Pushback, "Kéo tiến tàu bay A320 đến vị trí mới", "8.6",
            "Kéo tàu bay tiến từ vị trí đỗ đến vị trí mới, lái hai bánh, tốc độ giới hạn, dừng đúng vạch, cài phanh tay.", [Obstacle, ShearPinSheared]),
        Sc(19, "S09-F16D-LapThaoCan", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Lắp và tháo cần kéo", "12.5.1, 8.4.1",
            "Lắp towbar vào móc sau xe, khoá và thử; hoặc tháo khỏi xe trước rồi khỏi tàu bay.", []),
        // GĐ5 kịch bản nối (Duy 28/11): G-02 (ô SP-GSE-02, máy nổ, móc trống) → S10 → S05 ĐI (cổng bãi GSE-1, cần ở móc sau)
        Sc(20, "S10-F16D-LapCanTaiBai", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Lắp cần kéo tại bãi, chạy ra cổng", "8.4.2, 8.2.2",
            "Sau khởi động ở ô xuất phát: người hỗ trợ lắp cần vào móc sau, khoá, lắc thử; bật đèn xoay chạy kèm cần ≤ 25 km/h ra cổng bãi GSE-1, dừng, N, phanh tay.", [BrakeFailure, Obstacle]),
        // GĐ5 kịch bản nối: S05 ĐI (trước vạch 7,5 m, cần móc sau) → S11 → S06 TIẾN (cùng chỗ, cần móc trước); xe đứng yên
        Sc(21, "S11-F16D-ChuyenCanMocTruoc", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Chuyển cần kéo sang móc trước", "8.4.2, 8.3.2",
            "Dừng trước vạch 7,5 m, N, phanh tay: người hỗ trợ tách cần khỏi móc đuôi, đưa ra trước xe, bơm nâng vòng kéo ngang chốt, lắp vào móc trước, khoá, lắc thử; xe đứng yên tới khi nhận OK.", [Obstacle]),
        // GĐ5 kịch bản nối: S05 VỀ (cổng bãi làn vào, cần móc sau) → S12 → S04 (đích làn tập, móc trống)
        Sc(22, "S12-F16D-CatCanVeBai", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Cất cần kéo, chạy về điểm đỗ", "8.4.1, 8.1.2",
            "Về tới cổng bãi GSE-1 kèm cần: dừng, N, phanh tay; người hỗ trợ tách cần để lại chỗ cất; nhận OK rồi chạy không tải ≤ 25 km/h về đích làn tập, dừng, N, phanh tay.", [BrakeFailure, Obstacle]),
        // GĐ5 kịch bản nối: S01-F4D (ô 3 GSE-A, dưới đất, máy tắt, chèn bánh) → S11 → S03-F4D (ô 3, cabin, máy nổ)
        Sc(23, "S11-F4D-KhoiDongTaiBai", F4dId, M095Id, ExerciseGroup.BasicDriving, "Thu chèn, lên xe, khởi động tại bãi", "3.1, 5.2.2",
            "Sau kiểm tra xe ở ô 3 GSE-A: thu 2 chèn bánh cất vào giỏ, lên ghế lái, số N, phanh tay; bật nguồn, chìa ON chờ đèn xông tắt, START không quá 30 giây; kiểm tra đèn báo.", [WarningLight]),
        // GĐ5 kịch bản nối: S11-F4D (ô 3 GSE-A, cabin, máy nổ, móc trống) → S12 → S10-F4D ĐI (ô tập kết, đã nối dolly rỗng / có ULD)
        Sc(24, "S12-F4D-NoiDollyRaTapKet", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Nối dolly, kéo ra điểm tập kết", "3.2, 5.1, 5.2.2",
            "Từ ô 3 GSE-A lùi ra nối dolly đỗ sau ô (rỗng hoặc có ULD): tắt máy, chèn bánh, cắm chốt móc, kiểm tra chốt ULD, nhả phanh tay dolly; lên xe nổ máy, kéo dolly tới ô tập kết bãi GSE, dừng, N, phanh tay.", [Obstacle]),
        // GĐ5 kịch bản nối: S05-F4D (cạnh xe nâng ULD, dolly rỗng / có ULD) → S13 → S10-F4D VỀ (điểm chờ ngoài vạch đỏ, hướng ra đường công vụ)
        Sc(25, "S13-F4D-RoiXeNangVeDiemCho", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Rời xe nâng ULD về điểm chờ", "5.1, 5.2.2",
            "Cạnh xe nâng ULD ở stand 20: chờ xe nâng lấy ULD, có tín hiệu thì lùi thẳng qua hết đuôi xe nâng, quay đầu phải không đi dưới cánh, không quá 5 km/h, dừng ở điểm chờ ngoài vạch đỏ, N, phanh tay.", [Obstacle, BrakeFailure]),
        // GĐ5 kịch bản nối: S10-F4D VỀ (ô tập kết làn về, dolly rỗng) → S14 → S04-F4D (khung trắng cách ô 3 GSE-A 20 m, móc trống)
        Sc(26, "S14-F4D-TraDollyVeBai", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Trả dolly về bãi, tới điểm đỗ", "3.2, 5.1, 5.2.4",
            "Từ ô tập kết bãi GSE kéo dolly rỗng vào ô để dolly; N, phanh tay, tắt máy, chèn bánh, cài phanh tay và chèn bánh dolly, tháo vòng càng; lên xe tiến tách, chạy về khung trắng trước ô 3 GSE-A, N, phanh tay.", [Obstacle, BrakeFailure]),
        // GĐ5 kịch bản nối: S08-F16D (cuối TW-01, đã nối A320 qua cần ở móc sau) → S13 → S05 VỀ từ TW-01 (điểm tổ bay nhìn thấy, cần ở móc sau)
        Sc(27, "S13-F16D-ThaoCanSauKeoTien", F16dId, M096Id, ExerciseGroup.TowbarConnection, "Tháo cần sau kéo tiến", "8.4.1, 8.5.3",
            "Kéo tiến xong ở cuối TW-01: chờ đủ ba hiệu lệnh, người hỗ trợ bơm hạ bánh cần rồi tách cần khỏi móc sau; tiến xe ra điểm tổ bay nhìn thấy, dừng, N, phanh tay; rút cần khỏi càng mũi, đưa về móc đuôi xe, khoá, lắc thử, bàn giao.", [Obstacle]),
        // GĐ7 moóc hàng / moóc GPU (đợt 2): S11-F4D → S15 → S06-F4D → S16 → S04-F4D; S11-F4D → S17 → S07-F4D → S18 → S04-F4D
        Sc(28, "S15-F4D-NoiMoocHangRaBangChuyen", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Nối moóc hàng, kéo tới điểm chờ băng chuyền", "3.2, 5.1, 5.2.2",
            "Từ ô 3 GSE-A lùi ra nối moóc hàng đỗ sau ô: tắt máy, chèn bánh, cắm chốt móc, nhả phanh tay moóc; lên xe nổ máy, kéo ra đường nối, dừng ở vạch X1 nhường tàu bay lăn, chạy SVC-1 ≤ 20 km/h, vòng ngoài đầu cánh phải tới điểm chờ băng chuyền phía mũi stand 20, N, phanh tay.", [Obstacle, BrakeFailure]),
        Sc(29, "S16-F4D-TraMoocHangVeBai", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Trả moóc hàng về bãi, tới điểm đỗ", "3.2, 5.1, 5.2.2",
            "Từ ô chờ phía đông stand 20 kéo moóc hàng vòng ngoài đầu cánh ra SVC-1, dừng ở vạch X1 nhường tàu bay lăn, vào bãi GSE, kéo moóc vào ô để moóc; tắt máy, chèn bánh, cài phanh tay và chèn bánh moóc, tháo vòng càng; lên xe tiến tách, chạy về khung trắng trước ô 3 GSE-A, N, phanh tay.", [Obstacle, BrakeFailure]),
        Sc(30, "S17-F4D-NoiGpuRaTauBay", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Nối moóc GPU, kéo tới sau tàu bay", "3.2, 5.1, 5.2.4",
            "Từ ô 3 GSE-A lùi ra nối moóc GPU đỗ sau ô: tắt máy, chèn bánh, cắm chốt móc, kiểm tra cáp đã cuốn gọn, nhả phanh tay moóc; lên xe nổ máy, kéo qua X1 nhường tàu bay lăn, chạy SVC-1, rẽ trái tới điểm chờ ngoài đầu cánh phải, sau tàu bay stand 20, N, phanh tay.", [Obstacle, BrakeFailure]),
        Sc(31, "S18-F4D-ThaoGpuVeBai", F4dId, M095Id, ExerciseGroup.TrailerTransport, "Tháo GPU tại tàu bay, chạy về điểm đỗ", "3.2, 5.1, 5.2.4",
            "GPU trong ô cạnh mũi A320: tắt máy, chèn bánh, cài phanh tay và chèn bánh moóc GPU, tháo vòng càng; lên xe tiến tách ~2 m, rẽ phải không cắt qua trước mũi tàu bay, vòng ngoài đầu cánh ra SVC-1, dừng ở vạch X1 nhường tàu bay lăn, về khung trắng trước ô 3 GSE-A, N, phanh tay.", [Obstacle, BrakeFailure]),
    ];

    private static Scenario Sc(int n, string code, Guid vehicle, Guid syllabus, ExerciseGroup group, string name, string section,
        string description, (string, string, int)[] faults) => new()
        {
            Id = Id(5, n),
            Code = code,
            VehicleId = vehicle,
            MapId = TsnApronMapId,
            SyllabusId = syllabus,
            ExerciseGroup = group,
            Name = name,
            Description = description,
            ManualSection = section,
            FaultOptions = Faults(faults),
            RuleOptions = RuleOptions(code, faults.Length > 0),
            StateVariants = ScenarioStateVariants.GetValueOrDefault(code, "[]"),
            EstimatedMinutes = ScenarioMinutes.Of(code),
            UpdatedAt = Seeded,
        };

    /// <summary>
    /// Thời gian ước tính (phút) của từng kịch bản, gồm cả xử lý sự cố (Duy 07/12). Lấy từ lượt làm thật trên máy dev
    /// (%LOCALAPPDATA%\AGVS\sessions: người làm thạo) và lượt lái mẫu của test PlayMode, nhân khoảng 2 cho học viên làm lần đầu
    /// (đọc phiếu nhiệm vụ, đi bộ kiểm tra, chờ tín hiệu), cộng 1 phút cho kịch bản có sự cố; làm tròn lên phút.
    /// Đo lại khi kịch bản Unity đổi đáng kể.
    /// </summary>
    // Lớp lồng: Scenarios (khởi tạo static) gọi tới, thứ tự khởi tạo giữa các file partial không xác định
    public static class ScenarioMinutes
    {
        public static readonly IReadOnlyDictionary<string, short> ByCode = new Dictionary<string, short>
        {
            ["S01-F4D-KiemTraXe"] = 8,
            ["S02-F4D-KhoiDong"] = 4,
            ["S03-F4D-TienLuiLai"] = 6,
            ["S04-F4D-DungDoTatMay"] = 4,
            ["S05-F4D-DollyXeNangULD"] = 6,
            ["S06-F4D-XeHangBangChuyen"] = 7,
            ["S07-F4D-RoMoocGPU"] = 6,
            ["S08-F4D-LuiDollyVaoO"] = 6,
            ["S09-F4D-NoiThaoRoMooc"] = 7,
            ["S10-F4D-KeoDuongCongVu"] = 7,
            ["S01-F16D-KiemTraXeVaCan"] = 9,
            ["S02-F16D-KhoiDong"] = 4,
            ["S03-F16D-TienLuiCheDoLai"] = 8,
            ["S04-F16D-DungDoTatMay"] = 4,
            ["S05-F16D-ChayKemCan"] = 12,
            ["S06-F16D-TiepCanNoiCan"] = 6,
            ["S07-F16D-PushbackA320"] = 7,
            ["S08-F16D-KeoTienA320"] = 6,
            ["S09-F16D-LapThaoCan"] = 4,
            ["S10-F16D-LapCanTaiBai"] = 6,
            ["S11-F16D-ChuyenCanMocTruoc"] = 4,
            ["S12-F16D-CatCanVeBai"] = 6,
            ["S11-F4D-KhoiDongTaiBai"] = 4,
            ["S12-F4D-NoiDollyRaTapKet"] = 6,
            ["S13-F4D-RoiXeNangVeDiemCho"] = 4,
            ["S14-F4D-TraDollyVeBai"] = 6,
            ["S13-F16D-ThaoCanSauKeoTien"] = 6,
            ["S15-F4D-NoiMoocHangRaBangChuyen"] = 8,
            ["S16-F4D-TraMoocHangVeBai"] = 8,
            ["S17-F4D-NoiGpuRaTauBay"] = 8,
            ["S18-F4D-ThaoGpuVeBai"] = 7,
        };

        public static short Of(string code) => ByCode.TryGetValue(code, out var m) ? m : (short)5;
    }
}
