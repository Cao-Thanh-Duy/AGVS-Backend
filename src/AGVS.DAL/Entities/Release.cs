namespace AGVS.DAL.Entities;

/// <summary>Bản phát hành (Launcher / bản build Unity). File nằm ở kho file (MinIO/S3), bảng này chỉ giữ thông tin.</summary>
public class Release : BaseEntity
{
    public ReleaseApp App { get; set; }
    public required string Version { get; set; }
    public required string FileName { get; set; }
    public required string DownloadUrl { get; set; }
    public long SizeBytes { get; set; }
    /// <summary>Hex 64 ký tự, để người dùng / Launcher đối chiếu file tải về.</summary>
    public required string Sha256 { get; set; }
    /// <summary>Chữ ký gói Launcher cho tauri-plugin-updater (BR-45); bản Unity không có.</summary>
    public string? Signature { get; set; }
    public string Platform { get; set; } = "windows-x64";
    /// <summary>Bản bắt buộc: Launcher chặn nút Launch tới khi cập nhật (BR-03).</summary>
    public bool Mandatory { get; set; }
    public DateTimeOffset ReleasedAt { get; set; }
    public ReleaseStatus Status { get; set; } = ReleaseStatus.Published;
    public DateTimeOffset? WithdrawnAt { get; set; }
    /// <summary>Lúc chuyển vào thùng rác (W-15). Khác null = ẩn khỏi lịch sử, không rollback về được; file vẫn còn trên máy chủ.</summary>
    public DateTimeOffset? DeletedAt { get; set; }
    /// <summary>Lúc xoá vĩnh viễn khỏi thùng rác: file gói đã xoá, dòng giữ lại cho số liệu lượt tải và nhật ký.</summary>
    public DateTimeOffset? PurgedAt { get; set; }
    /// <summary>Cột release_notes (text): mỗi ý một dòng.</summary>
    public List<string> Notes { get; set; } = [];
    /// <summary>Administrator đăng bản (client_releases.published_by).</summary>
    public Guid PublishedById { get; set; }
    /// <summary>Số lượt tải gói qua /downloads (lượt tải tiếp phần giữa file không tính); lệch ERD có chủ ý (BE-ADMIN 27/11).</summary>
    public long DownloadCount { get; set; }
    public User PublishedBy { get; set; } = null!;
}
