namespace AGVS.DAL.Entities;

/// <summary>
/// 4 vai trò. Launcher/Unity: Trainee, Instructor, TrainingManager (CLIENT_ACCESS); Portal: Admin, TrainingManager,
/// Instructor. JSON dạng UPPER_SNAKE (TRAINING_MANAGER…) theo hợp đồng 0.3; CSDL và claim JWT giữ tên C#.
/// </summary>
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

/// <summary>Ứng dụng được phát hành: bộ cài Launcher (trang Web cho tải, Launcher tự cập nhật, BR-45) hoặc bản build Unity (Launcher cập nhật).</summary>
public enum ReleaseApp
{
    Launcher,
    Simulator,
}
