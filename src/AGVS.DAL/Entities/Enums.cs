namespace AGVS.DAL.Entities;

/// <summary>4 vai trò của hệ thống. Trainee chỉ dùng Launcher + Unity; 3 vai trò còn lại dùng Web Portal.</summary>
public enum UserRole
{
    Admin,
    TrainingManager,
    Instructor,
    Trainee,
}

/// <summary>BLISS-FOX F16D = xe kéo đẩy tàu bay dùng towbar; F4D = xe đầu kéo dolly.</summary>
public enum VehicleKind
{
    TowbarTug,
    BaggageTractor,
}

public enum TimeOfDay
{
    Day,
    Night,
}

public enum Weather
{
    Clear,
    Rain,
    Fog,
}

/// <summary>6 chế độ luyện tập trong Unity.</summary>
public enum TrainingMode
{
    Guided,
    Assigned,
    Challenge,
    FreeDrive,
    Showcase360,
    InstructorDemo,
}

/// <summary>Ứng dụng được phát hành: bộ cài Launcher (trang Web cho tải) hoặc bản build Unity (Launcher tự cập nhật).</summary>
public enum ReleaseApp
{
    Launcher,
    Simulator,
}
