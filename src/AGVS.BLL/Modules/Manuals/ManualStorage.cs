using System.Text.RegularExpressions;

using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Manuals;

public sealed class ManualStorageOptions
{
    public const string Section = "Manuals";

    /// <summary>Thư mục file PDF giáo trình (tương đối thì tính từ thư mục chạy API). Máy chủ thật: volume riêng.</summary>
    public string Root { get; set; } = "storage/manuals";

    /// <summary>Kích thước tối đa file PDF tải lên (byte). M-095 ~6 MB, M-096 ~13 MB; proxy Hisoft giới hạn 100 MB.</summary>
    public long MaxUploadBytes { get; set; } = 90L * 1024 * 1024;
}

/// <summary>Kho file PDF giáo trình trên đĩa máy chủ. Đường dẫn lưu trong CSDL là tương đối: "<thư mục>/manual.pdf".</summary>
public interface IManualStorage
{
    Task<string> SaveAsync(string folder, string fileName, Stream content, CancellationToken ct = default);
    /// <summary>Đường dẫn trên đĩa; null khi tên lạ hoặc file không còn.</summary>
    string? Resolve(string relativePath);
    void DeleteFolder(string folder);
}

public sealed partial class LocalManualStorage(IOptions<ManualStorageOptions> options) : IManualStorage
{
    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._\-]{0,199}$")]
    private static partial Regex SafeName();

    private string RootPath => Path.GetFullPath(options.Value.Root);

    public static bool IsSafe(string name) => SafeName().IsMatch(name) && !name.Contains("..", StringComparison.Ordinal);

    private string? Full(string relative)
    {
        if (relative.Split('/').Any(p => !IsSafe(p))) return null;
        var full = Path.GetFullPath(Path.Combine(RootPath, relative));
        return full.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? full : null;
    }

    public async Task<string> SaveAsync(string folder, string fileName, Stream content, CancellationToken ct = default)
    {
        var relative = $"{folder}/{fileName}";
        var full = Full(relative) ?? throw new ArgumentException("Tên thư mục hoặc file không hợp lệ");
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using (var output = new FileStream(full, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16, useAsync: true))
            await content.CopyToAsync(output, ct);
        return relative;
    }

    public string? Resolve(string relativePath) => Full(relativePath) is { } full && File.Exists(full) ? full : null;

    public void DeleteFolder(string folder)
    {
        if (Full(folder) is { } full && Directory.Exists(full)) Directory.Delete(full, recursive: true);
    }
}
