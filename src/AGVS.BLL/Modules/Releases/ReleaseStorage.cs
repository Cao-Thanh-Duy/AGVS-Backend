using System.Security.Cryptography;
using System.Text.RegularExpressions;

using AGVS.DAL.Entities;

using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Releases;

public sealed class ReleaseStorageOptions
{
    public const string Section = "Releases";

    /// <summary>Thư mục lưu gói cài (tương đối thì tính từ thư mục chạy API). Máy chủ thật: ổ dữ liệu riêng, ngoài thư mục ứng dụng.</summary>
    public string Root { get; set; } = "storage/releases";

    /// <summary>Gốc URL công khai để ghép downloadUrl (vd. https://agvs.example.vn). Trống = lấy theo request (máy dev).</summary>
    public string PublicBaseUrl { get; set; } = "";

    /// <summary>Kích thước tối đa một gói (byte); bản build Simulator khoảng 2 GB.</summary>
    public long MaxPackageBytes { get; set; } = 8L * 1024 * 1024 * 1024;
}

/// <summary>File gói đã lưu: đường dẫn tương đối trong kho, kích thước, SHA-256 (hex chữ thường).</summary>
public sealed record StoredPackage(string RelativePath, long SizeBytes, string Sha256);

/// <summary>
/// Kho gói cài của bản phát hành (UC-04). Bản hiện tại lưu trên đĩa máy chủ và API phục vụ tải (hỗ trợ tải tiếp — Range);
/// đổi sang MinIO / S3 chỉ cần cài lại interface này.
/// </summary>
public interface IReleaseStorage
{
    Task<StoredPackage> SaveAsync(ReleaseApp app, string version, string fileName, Stream content, CancellationToken ct = default);
    /// <summary>Đường dẫn file trên đĩa của gói; null khi không có (tên lạ, file đã xoá).</summary>
    string? Resolve(string app, string version, string fileName);
    void Delete(StoredPackage package);
}

public sealed partial class LocalReleaseStorage(IOptions<ReleaseStorageOptions> options) : IReleaseStorage
{
    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._\-]{0,199}$")]
    private static partial Regex SafeName();

    private string RootPath => Path.GetFullPath(options.Value.Root);

    public static string AppFolder(ReleaseApp app) => app.ToString().ToLowerInvariant();

    /// <summary>Tên file / phiên bản chỉ gồm chữ, số, dấu chấm, gạch — không có đường dẫn (chặn ../).</summary>
    public static bool IsSafe(string name) => !string.IsNullOrEmpty(name) && SafeName().IsMatch(name) && !name.Contains("..", StringComparison.Ordinal);

    public async Task<StoredPackage> SaveAsync(ReleaseApp app, string version, string fileName, Stream content, CancellationToken ct = default)
    {
        if (!IsSafe(version) || !IsSafe(fileName)) throw new ArgumentException("Tên file hoặc phiên bản không hợp lệ");
        var relative = Path.Combine(AppFolder(app), version, fileName);
        var full = Path.Combine(RootPath, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        // ghi ra file tạm rồi đổi tên: tải lên hỏng giữa chừng không để lại gói dở ở đúng tên
        var temp = full + ".uploading";
        long size = 0;
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        try
        {
            await using (var output = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20, useAsync: true))
            {
                var buffer = new byte[1 << 20];
                int read;
                while ((read = await content.ReadAsync(buffer, ct)) > 0)
                {
                    size += read;
                    if (size > options.Value.MaxPackageBytes) throw new InvalidDataException("Gói vượt kích thước cho phép");
                    sha.AppendData(buffer, 0, read);
                    await output.WriteAsync(buffer.AsMemory(0, read), ct);
                }
            }
            File.Move(temp, full, overwrite: true);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
        return new StoredPackage(relative.Replace('\\', '/'), size, Convert.ToHexStringLower(sha.GetHashAndReset()));
    }

    public string? Resolve(string app, string version, string fileName)
    {
        if (!IsSafe(app) || !IsSafe(version) || !IsSafe(fileName)) return null;
        var full = Path.GetFullPath(Path.Combine(RootPath, app.ToLowerInvariant(), version, fileName));
        return full.StartsWith(RootPath, StringComparison.OrdinalIgnoreCase) && File.Exists(full) ? full : null;
    }

    public void Delete(StoredPackage package)
    {
        var full = Path.GetFullPath(Path.Combine(RootPath, package.RelativePath));
        if (!full.StartsWith(RootPath, StringComparison.OrdinalIgnoreCase)) return;
        File.Delete(full);
        // xoá luôn thư mục phiên bản nếu đã trống (xoá vĩnh viễn ở W-15) để không để lại thư mục rỗng trên VPS
        var folder = Path.GetDirectoryName(full);
        if (folder is not null && folder.Length > RootPath.Length && Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
            Directory.Delete(folder);
    }
}
