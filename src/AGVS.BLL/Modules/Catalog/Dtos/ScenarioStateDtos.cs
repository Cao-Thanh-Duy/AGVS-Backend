namespace AGVS.BLL.Modules.Catalog.Dtos;

/// <summary>Người học lúc đầu / cuối kịch bản.</summary>
public enum PlayerPosition
{
    OnFoot,
    InCab,
}

/// <summary>Xe đang kéo / nối gì (ScenarioStates của Unity).</summary>
public enum HitchState
{
    None,
    DollyEmpty,
    DollyUld,
    CargoTrailer,
    GpuTrailer,
    TowbarRearHitch,
    TowbarFrontHitch,
    AircraftFrontHitch,
    AircraftRearHitch,
    TowbarOnGround,
}

/// <summary>Chỗ đỗ đo theo vật nào: tâm xe, moóc hay bánh mũi tàu bay.</summary>
public enum SpotReference
{
    Vehicle,
    Trailer,
    Aircraft,
}

/// <summary>Toạ độ sân đỗ (mét, hệ Unity) của mã vị trí; Yaw null = không chấm hướng.</summary>
public sealed record SpotDto(SpotReference Reference, decimal X, decimal Z, decimal? Yaw, decimal PositionTolerance, decimal YawTolerance);

/// <summary>Trạng thái xe + người học lúc bắt đầu hoặc kết thúc kịch bản (GĐ2 bài tập liền mạch, Unity là bản chốt).</summary>
public sealed record ScenarioStateDto(
    string Position, string? PositionNote, PlayerPosition Player, bool EngineRunning, bool Powered, bool ParkingBrake, string Gear,
    HitchState Hitch, bool Chocked, bool TowbarWheelsUp, SpotDto? Spot);

/// <summary>Một nhánh của kịch bản (vd. "TIẾN · có ULD", "THÁO"); Branch rỗng = kịch bản chỉ có một cách làm.</summary>
public sealed record ScenarioStateVariantDto(string Branch, ScenarioStateDto Start, ScenarioStateDto End);
