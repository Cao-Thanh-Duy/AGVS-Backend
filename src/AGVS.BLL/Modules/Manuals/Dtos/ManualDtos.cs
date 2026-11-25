namespace AGVS.BLL.Modules.Manuals.Dtos;

/// <summary>Khung trên trang, tỉ lệ 0 – 1 của chiều rộng / cao ảnh. Page = số thứ tự trang trong PDF (từ 1).</summary>
public sealed record BoxDto(int Page, double X, double Y, double W, double H);

/// <summary>Trang có ảnh. Label = số in "8-21"; LabelBox = khung dòng "Trang: 8-21".</summary>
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

public sealed record ManualUsageRefDto(string Code, string? EndCode, IReadOnlyList<string> PageLabels);

public sealed record ManualUsageSyllabusDto(string SyllabusCode, IReadOnlyList<ManualUsageRefDto> References);

/// <summary>Mọi mục giáo trình đang được trích — đầu vào của script xuất ảnh (tools/manuals).</summary>
public sealed record ManualUsageDto(IReadOnlyList<ManualUsageSyllabusDto> Syllabi);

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

/// <summary>File ảnh trang trên đĩa + SHA-256 (ETag).</summary>
public sealed record ManualPageFile(string Path, string Sha256);
