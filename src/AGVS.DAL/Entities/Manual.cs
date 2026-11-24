namespace AGVS.DAL.Entities;

// Ảnh trang giáo trình + mục lục (tab Tham chiếu giáo trình). Lệch ERD v7.0 có chủ ý: 4 bảng kỹ thuật, không phải thực thể
// nghiệp vụ. Ảnh nằm trên đĩa máy chủ (Manuals:Root), CSDL chỉ giữ đường dẫn. Toạ độ khung (tiêu đề mục, số trang in,
// câu trích) là jsonb tỉ lệ 0 – 1 của trang: { page, x, y, w, h }.

/// <summary>Một lần ban hành giáo trình đã nạp ảnh (manual_editions). Nạp lại cùng lần ban hành thì thay bản cũ.</summary>
public class ManualEdition : BaseEntity
{
    public Guid SyllabusId { get; set; }
    public Syllabus Syllabus { get; set; } = null!;
    public required string Issue { get; set; }
    public required string Revision { get; set; }
    public DateOnly? IssueDate { get; set; }
    public short PageCount { get; set; }
    /// <summary>SHA-256 của PDF dùng để xuất (đối chiếu khi cần, PDF không lên máy chủ).</summary>
    public required string SourceSha256 { get; set; }
    public Guid UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;

    public ICollection<ManualPage> Pages { get; set; } = [];
    public ICollection<ManualSection> Sections { get; set; } = [];
    public ICollection<ManualQuote> Quotes { get; set; } = [];
}

/// <summary>Trang đã có ảnh (manual_pages). PageIndex = số thứ tự trang trong PDF (từ 1), PageLabel = số in "8-21".</summary>
public class ManualPage : Entity
{
    public Guid EditionId { get; set; }
    public ManualEdition Edition { get; set; } = null!;
    public short PageIndex { get; set; }
    public string? PageLabel { get; set; }
    public required string ImagePath { get; set; }
    public short Width { get; set; }
    public short Height { get; set; }
    public required string Sha256 { get; set; }
    /// <summary>jsonb: khung dòng "Trang: 8-21" ở đầu trang, null nếu trang không có số in.</summary>
    public string? LabelBox { get; set; }
}

/// <summary>Mục lục (manual_sections): chương "8", mục "8.5.3", phụ lục đánh số lại của M-095 "PL3:3.5".</summary>
public class ManualSection : Entity
{
    public Guid EditionId { get; set; }
    public ManualEdition Edition { get; set; } = null!;
    public required string Code { get; set; }
    public string? ParentCode { get; set; }
    public required string Title { get; set; }
    public short Level { get; set; }
    public short StartPageIndex { get; set; }
    public string? StartPageLabel { get; set; }
    public short EndPageIndex { get; set; }
    /// <summary>jsonb: khung dòng tiêu đề trên trang đầu của mục.</summary>
    public string? TitleBox { get; set; }
}

/// <summary>Câu trích ngắn để tô nền (manual_quotes). RefKey: "scenario:S07-F16D-PushbackA320".</summary>
public class ManualQuote : Entity
{
    public Guid EditionId { get; set; }
    public ManualEdition Edition { get; set; } = null!;
    public required string RefKey { get; set; }
    public required string SectionCode { get; set; }
    public required string Quote { get; set; }
    /// <summary>jsonb: các khung tô (một hoặc nhiều dòng, có thể sang trang); [] khi không tìm thấy trong PDF.</summary>
    public string Boxes { get; set; } = "[]";
}
