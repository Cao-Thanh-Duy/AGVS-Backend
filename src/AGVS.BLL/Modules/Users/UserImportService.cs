using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Users.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using ClosedXML.Excel;

using Microsoft.Extensions.Caching.Memory;

namespace AGVS.BLL.Modules.Users;

/// <summary>
/// Import tài khoản học viên từ CSV/XLSX (SRS 3.3.2, BR-31): xem trước từng dòng, chỉ tạo khi Administrator xác nhận.
/// Bản xem trước giữ trong bộ nhớ 30 phút, gắn với người tạo.
/// </summary>
public interface IUserImportService
{
    FileDownload GetTemplate(string format);
    Task<UserImportPreviewDto> PreviewAsync(Guid actorId, ImportFile file, CancellationToken ct = default);
    Task<UserImportResultDto> ConfirmAsync(Guid actorId, ConfirmUserImportRequest request, CancellationToken ct = default);
}

public sealed class UserImportService(
    IUserRepository users,
    IUnitOfWork uow,
    IPasswordHasher hasher,
    IAuditTrail audit,
    IMemoryCache cache,
    TimeProvider clock) : IUserImportService
{
    public const long MaxBytes = 5 * 1024 * 1024;
    public const int MaxRows = 2000;
    private static readonly string[] Header = ["fullName", "userName", "email"];
    private static readonly TimeSpan PreviewLifetime = TimeSpan.FromMinutes(30);

    private sealed record CachedPreview(Guid ActorId, IReadOnlyList<UserImportRowDto> Rows);

    public FileDownload GetTemplate(string format)
    {
        if (string.Equals(format, "CSV", StringComparison.OrdinalIgnoreCase))
        {
            var csv = string.Join(',', Header) + "\r\nNguyễn Văn An,,an.nguyen@agvs.local\r\nLê Minh Khoa,AGVS.LM-Khoa,khoa.le@agvs.local\r\n";
            // BOM để Excel mở đúng tiếng Việt
            return new FileDownload("AGVS_user_import_template.csv", "text/csv", [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv)]);
        }
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Users");
        for (var i = 0; i < Header.Length; i++) ws.Cell(1, i + 1).Value = Header[i];
        // userName để trống thì hệ thống tự sinh AGVS.<viết tắt họ đệm>-<Tên>
        ws.Cell(2, 1).Value = "Nguyễn Văn An";
        ws.Cell(2, 3).Value = "an.nguyen@agvs.local";
        ws.Cell(3, 1).Value = "Lê Minh Khoa";
        ws.Cell(3, 2).Value = "AGVS.LM-Khoa";
        ws.Cell(3, 3).Value = "khoa.le@agvs.local";
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return new FileDownload("AGVS_user_import_template.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ms.ToArray());
    }

    public async Task<UserImportPreviewDto> PreviewAsync(Guid actorId, ImportFile file, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".csv" or ".xlsx"))
            throw FileError("Chỉ nhận file .csv hoặc .xlsx");
        if (file.Length == 0 || file.Length > MaxBytes)
            throw FileError("File rỗng hoặc lớn hơn 5 MB");

        var table = ext == ".csv" ? await ReadCsvAsync(file.Content, ct) : ReadXlsx(file.Content);
        if (table.Count == 0 || !HeaderMatches(table[0]))
            throw FileError("Dòng tiêu đề phải đúng mẫu: fullName, userName, email");
        var data = table.Skip(1).Where(r => r.Any(c => !string.IsNullOrWhiteSpace(c))).ToList();
        if (data.Count > MaxRows)
            throw FileError($"File có hơn {MaxRows} dòng");

        var rows = await ValidateRowsAsync(data, ct);
        var previewId = Guid.CreateVersion7();
        cache.Set(previewId, new CachedPreview(actorId, rows), PreviewLifetime);
        var valid = rows.Count(r => r.Valid);
        return new UserImportPreviewDto(previewId, valid, rows.Count - valid, rows);
    }

    public async Task<UserImportResultDto> ConfirmAsync(Guid actorId, ConfirmUserImportRequest request, CancellationToken ct = default)
    {
        if (!cache.TryGetValue(request.PreviewId, out CachedPreview? preview) || preview is null || preview.ActorId != actorId)
            throw new AppException(ErrorCodes.NotFound, "Bản xem trước không tồn tại hoặc đã hết hạn (30 phút)", AppErrorKind.NotFound);

        var actor = await users.GetByIdAsync(actorId, ct)
            ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy tài khoản", AppErrorKind.NotFound);
        // Kiểm tra lại trùng lặp: có thể ai đó đã tạo tài khoản trong lúc xem trước
        var candidates = preview.Rows.Where(r => r.Valid).ToList();
        var takenNames = await users.ExistingUsernamesAsync([.. candidates.Select(r => r.Username)], ct);
        var takenEmails = await users.ExistingEmailsAsync([.. candidates.Select(r => r.Email)], ct);

        var now = clock.GetUtcNow();
        var created = new List<ImportedAccountDto>();
        foreach (var row in candidates.Where(r => !takenNames.Contains(r.Username) && !takenEmails.Contains(r.Email)))
        {
            var password = AccountRules.GeneratePassword();
            users.Add(new User
            {
                Username = row.Username,
                FullName = row.FullName,
                Email = row.Email,
                // BR-31: tài khoản import luôn là TRAINEE, ACTIVE, phải đổi mật khẩu lần đầu (BR-05)
                Role = UserRole.Trainee,
                PasswordHash = hasher.Hash(password),
                MustChangePassword = true,
                CreatedAt = now,
            });
            created.Add(new ImportedAccountDto(row.Username, row.FullName, password));
        }
        audit.Record(actor, AuditActions.UsersImported, "USER", null, new { Created = created.Count, Skipped = preview.Rows.Count - created.Count });
        await uow.SaveChangesAsync(ct);
        cache.Remove(request.PreviewId);
        return new UserImportResultDto(created.Count, created);
    }

    private async Task<List<UserImportRowDto>> ValidateRowsAsync(List<string[]> data, CancellationToken ct)
    {
        var parsed = data.Select((r, i) => (
            Row: i + 2, // dòng 1 là tiêu đề
            FullName: Cell(r, 0).Trim(),
            Username: AccountRules.NormalizeUsername(Cell(r, 1)),
            Email: AccountRules.NormalizeEmail(Cell(r, 2)))).ToList();
        var takenNames = await users.ExistingUsernamesAsync([.. parsed.Select(p => p.Username).Where(u => u.Length > 0)], ct);
        // Ô userName trống → sinh AGVS.CT-Duy (Duy 27/11), tránh tên đã có trong CSDL và tên của các dòng khác trong file
        var reserved = new HashSet<string>(await users.UsernamesStartingWithAsync(UsernameGenerator.Prefix, ct), StringComparer.OrdinalIgnoreCase);
        reserved.UnionWith(parsed.Select(p => p.Username).Where(u => u.Length > 0));
        var generated = new HashSet<int>();
        for (var i = 0; i < parsed.Count; i++)
        {
            if (parsed[i].Username.Length > 0 || UsernameGenerator.Base(parsed[i].FullName) is not { } baseName) continue;
            var name = UsernameGenerator.NextAvailable(baseName, reserved);
            reserved.Add(name);
            parsed[i] = parsed[i] with { Username = name };
            generated.Add(i);
        }
        var takenEmails = await users.ExistingEmailsAsync([.. parsed.Select(p => p.Email).Where(e => e.Length > 0)], ct);
        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenEmails = new HashSet<string>();

        var result = new List<UserImportRowDto>(parsed.Count);
        for (var i = 0; i < parsed.Count; i++)
        {
            var p = parsed[i];
            // Mỗi dòng kiểm tra độc lập như SRS 3.3.1 (BR-31)
            var errors = new List<ErrorDetail>();
            if (p.FullName.Length is < 2 or > 100) errors.Add(new("fullName", "Họ tên dài 2–100 ký tự"));
            if (!AccountRules.UsernamePattern().IsMatch(p.Username)) errors.Add(new("userName", AccountRules.UsernameRuleMessage));
            else if (takenNames.Contains(p.Username)) errors.Add(new("userName", "Tên đăng nhập đã tồn tại"));
            else if (!seenNames.Add(p.Username)) errors.Add(new("userName", "Tên đăng nhập bị lặp trong file"));
            if (p.Email.Length > 256 || !AccountRules.EmailPattern().IsMatch(p.Email)) errors.Add(new("email", "Email không đúng định dạng"));
            else if (takenEmails.Contains(p.Email)) errors.Add(new("email", "Email đã được dùng"));
            else if (!seenEmails.Add(p.Email)) errors.Add(new("email", "Email bị lặp trong file"));
            result.Add(new UserImportRowDto(p.Row, p.FullName, p.Username, p.Email, errors.Count == 0, errors, generated.Contains(i)));
        }
        return result;
    }

    private static bool HeaderMatches(string[] row) =>
        row.Length >= Header.Length && Header.Select((h, i) => string.Equals(row[i].Trim(), h, StringComparison.OrdinalIgnoreCase)).All(x => x);

    private static string Cell(string[] row, int i) => i < row.Length ? row[i] ?? "" : "";

    private static List<string[]> ReadXlsx(Stream content)
    {
        try
        {
            using var wb = new XLWorkbook(content);
            var ws = wb.Worksheets.First();
            var last = ws.LastRowUsed()?.RowNumber() ?? 0;
            var rows = new List<string[]>();
            // đọc tối đa MaxRows + 2 dòng: đủ để biết file vượt giới hạn mà không đọc hết file lớn
            for (var r = 1; r <= Math.Min(last, MaxRows + 2); r++)
                rows.Add([.. Enumerable.Range(1, Header.Length).Select(c => ws.Cell(r, c).GetFormattedString())]);
            return rows;
        }
        catch (Exception ex) when (ex is not AppException)
        {
            throw FileError("Không đọc được file Excel");
        }
    }

    private static async Task<List<string[]>> ReadCsvAsync(Stream content, CancellationToken ct)
    {
        using var reader = new StreamReader(content, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var rows = new List<string[]>();
        while (await reader.ReadLineAsync(ct) is { } line && rows.Count <= MaxRows + 1)
            rows.Add(ParseCsvLine(line));
        return rows;
    }

    // CSV đơn giản theo RFC 4180: dấu phẩy hoặc chấm phẩy, giá trị có thể nằm trong ngoặc kép
    private static string[] ParseCsvLine(string line)
    {
        var sep = line.Contains(';') && !line.Contains(',') ? ';' : ',';
        var cells = new List<string>();
        var sb = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (quoted)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                else if (ch == '"') quoted = false;
                else sb.Append(ch);
            }
            else if (ch == '"') quoted = true;
            else if (ch == sep) { cells.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(ch);
        }
        cells.Add(sb.ToString());
        return [.. cells];
    }

    // MSG-28: sai loại file, kích thước hoặc tiêu đề
    private static AppException FileError(string message) =>
        new(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail("file", message)] };
}
