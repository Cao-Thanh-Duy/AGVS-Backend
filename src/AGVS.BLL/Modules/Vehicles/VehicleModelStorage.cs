using AGVS.BLL.Modules.Manuals;

using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Vehicles;

public sealed class VehicleModelOptions
{
    public const string Section = "VehicleModels";

    /// <summary>Thư mục file GLB (tương đối thì tính từ thư mục chạy API). Máy chủ thật: volume riêng.</summary>
    public string Root { get; set; } = "storage/vehicle-models";
    public long MaxUploadBytes { get; set; } = 50L * 1024 * 1024;
    /// <summary>Đếm theo số thật sự vẽ (lưới dùng lại nhiều chỗ tính nhiều lần). F16D 352.226, Unity vẽ 1,8 ms mỗi khung (thử nghiệm 14/12).</summary>
    public int MaxTriangles { get; set; } = 400_000;
    public int MaxTextureSize { get; set; } = 2048;
    public long MaxThumbnailBytes { get; set; } = 1024 * 1024;
}

/// <summary>Kho file model trên đĩa máy chủ. Đường dẫn lưu trong CSDL là tương đối: "vehicleId/modelId/tên file".</summary>
public interface IVehicleModelStorage
{
    Task SaveAsync(string relativePath, byte[] content, CancellationToken ct = default);
    /// <summary>Đường dẫn trên đĩa; null khi tên lạ hoặc file không còn.</summary>
    string? Resolve(string relativePath);
    void DeleteFolder(string relativeFolder);
}

public sealed class LocalVehicleModelStorage(IOptions<VehicleModelOptions> options) : IVehicleModelStorage
{
    private string RootPath => Path.GetFullPath(options.Value.Root);

    private string? Full(string relative)
    {
        if (relative.Split('/').Any(p => !LocalManualStorage.IsSafe(p))) return null;
        var full = Path.GetFullPath(Path.Combine(RootPath, relative));
        return full.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? full : null;
    }

    public async Task SaveAsync(string relativePath, byte[] content, CancellationToken ct = default)
    {
        var full = Full(relativePath) ?? throw new ArgumentException("Đường dẫn model không hợp lệ");
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await File.WriteAllBytesAsync(full, content, ct);
    }

    public string? Resolve(string relativePath) => Full(relativePath) is { } full && File.Exists(full) ? full : null;

    public void DeleteFolder(string relativeFolder)
    {
        if (Full(relativeFolder) is { } full && Directory.Exists(full)) Directory.Delete(full, recursive: true);
    }
}
