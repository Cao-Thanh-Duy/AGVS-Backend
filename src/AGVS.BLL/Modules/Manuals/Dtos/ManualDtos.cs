namespace AGVS.BLL.Modules.Manuals.Dtos;

/// <summary>Khung trên trang, tỉ lệ 0 – 1 của chiều rộng / cao ảnh. Page = số thứ tự trang trong PDF (từ 1).</summary>
public sealed record BoxDto(int Page, double X, double Y, double W, double H);

/// <summary>Trang của PDF. Label = số in "8-21"; LabelBox = khung dòng "Trang: 8-21"; Width / Height = cỡ trang (điểm PDF).</summary>
public sealed record ManualPageDto(int PageIndex, string? Label, int Width, int Height, BoxDto? LabelBox);

public sealed record ManualSectionDto(
    string Code, string? ParentCode, string Display, string Title, int Level,
    int StartPage, string? StartPageLabel, int EndPage, BoxDto? TitleBox);

public sealed record ManualEditionDto(
    Guid Id, string Issue, string Revision, DateOnly? IssueDate, int PageCount, DateTimeOffset UploadedAt, string UploadedBy,
    IReadOnlyList<ManualPageDto> Pages, IReadOnlyList<ManualSectionDto> Sections);

/// <summary>Giáo trình + lần ban hành đã nạp ảnh (null khi chưa nạp). EditionMismatch: lần ban hành của ảnh khác danh mục giáo trình.</summary>
public sealed record ManualDto(
    Guid SyllabusId, string SyllabusCode, string Title, string Issue, string Revision, DateOnly IssueDate,
    ManualEditionDto? Edition, bool EditionMismatch);

/// <summary>Xe / thiết bị dùng một bản giáo trình.</summary>
public sealed record ManualVehicleDto(Guid Id, string Code, string Name);

/// <summary>Một bản giáo trình trên trang Giáo trình: lần ban hành, số kịch bản đang theo bản này, ảnh trang đã nạp chưa, xe dùng bản này.</summary>
public sealed record ManualSummaryDto(
    Guid SyllabusId, string SyllabusCode, string Title, string Issue, string Revision, DateOnly IssueDate, bool IsLatest,
    int ScenarioCount, bool HasImages, int PageCount, int SectionCount, DateTimeOffset? UploadedAt, string? UploadedBy,
    IReadOnlyList<ManualVehicleDto> Vehicles);

/// <summary>
/// Kết quả đọc PDF trước khi nạp (trang Giáo trình). ExistingSyllabusId: đã có bản cùng mã + lần ban hành + sửa đổi (nạp sẽ thay ảnh).
/// LatestEdition: bản mới nhất đang có của mã này, vd. "03/00 · 13/03/2026". Warnings: điều người nạp cần biết trước khi xác nhận.
/// </summary>
public sealed record ManualUploadPreviewDto(
    Guid UploadId, string FileName, string SyllabusCode, string? Title, string Issue, string Revision, DateOnly? IssueDate,
    int PageCount, int SectionCount, int LabelCount, int QuoteCount, int QuoteFound, Guid? ExistingSyllabusId, bool ExistingHasImages,
    int ScenarioCount, string? LatestEdition, IReadOnlyList<string> Warnings, IReadOnlyList<Guid> SuggestedVehicleIds);

/// <summary>VehicleIds: xe / thiết bị dùng bản giáo trình này, ít nhất một (Duy 20/12).</summary>
public sealed record ConfirmManualUploadRequest(string Title, DateOnly? IssueDate, IReadOnlyList<Guid>? VehicleIds);

public sealed record SetManualVehiclesRequest(IReadOnlyList<Guid>? VehicleIds);


public enum ReferenceUseKind { Exercise, Stage, Step, Rule }

/// <summary>Chỗ trong bài dùng tham chiếu: "Quy trình tham chiếu", "Giai đoạn 2 · S07-F16D", "Bước 3: Gài chốt", "Quy tắc OVERSPEED".</summary>
public sealed record ReferenceUseDto(ReferenceUseKind Kind, int? StageNumber, string Label, string? Note);

public sealed record ReferenceQuoteDto(string Quote, IReadOnlyList<BoxDto> Boxes);

/// <summary>
/// Một mục giáo trình bài tập trích. Exact = false khi mục lục không có đúng mã, đang dùng mục cha (SectionCode).
/// FocusPages: trang nên mở trước (trang in được ghi riêng, nếu không thì trang đầu mục). Pages = trang có ảnh của mục.
/// </summary>
public sealed record ExerciseReferenceDto(
    string Code, string? EndCode, string Display, string? SectionCode, string? Title, bool Exact,
    int? StartPage, string? StartPageLabel, int? EndPage, IReadOnlyList<int> FocusPages, IReadOnlyList<int> Pages,
    BoxDto? TitleBox, IReadOnlyList<ReferenceUseDto> Uses, IReadOnlyList<ReferenceQuoteDto> Quotes);

public sealed record ManualReferenceGroupDto(
    Guid? SyllabusId, string SyllabusCode, string? Title, string? EditionLabel, bool HasImages, bool EditionMismatch,
    IReadOnlyList<ExerciseReferenceDto> Items);

/// <summary>Nguồn không phải giáo trình (SRS BR-14, giá trị thử nghiệm…), hiện thành danh sách chữ.</summary>
public sealed record OtherSourceDto(string Text, IReadOnlyList<ReferenceUseDto> Uses);

public sealed record ExerciseReferencesDto(Guid VersionId, IReadOnlyList<ManualReferenceGroupDto> Manuals, IReadOnlyList<OtherSourceDto> OtherSources);

/// <summary>File PDF trên đĩa + SHA-256 (ETag).</summary>
public sealed record ManualFile(string Path, string Sha256);
