using System.Security.Cryptography;
using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Manuals.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Manuals;

public interface IManualService
{
    /// <summary>Mọi bản giáo trình (trang Giáo trình): lần ban hành, số kịch bản theo bản đó, PDF đã nạp chưa.</summary>
    Task<IReadOnlyList<ManualSummaryDto>> ListAsync(CancellationToken ct = default);
    Task<ManualDto> GetManualAsync(Guid syllabusId, CancellationToken ct = default);
    /// <summary>Đọc PDF (mã, lần ban hành, ngày, mục lục) và giữ 30 phút chờ xác nhận — chưa ghi gì.</summary>
    Task<ManualUploadPreviewDto> PreviewAsync(Guid actorId, string fileName, Stream pdf, CancellationToken ct = default);
    /// <summary>Lưu PDF thành một bản giáo trình (cùng mã + lần ban hành + sửa đổi thì thay file cũ, khác thì thêm bản mới).</summary>
    Task<ManualDto> ConfirmAsync(Guid actorId, Guid uploadId, ConfirmManualUploadRequest request, CancellationToken ct = default);
    Task<ManualFile?> GetFileAsync(Guid syllabusId, CancellationToken ct = default);
    /// <summary>Đặt lại xe / thiết bị dùng một bản giáo trình (ít nhất một).</summary>
    Task<ManualSummaryDto> SetVehiclesAsync(Guid actorId, Guid syllabusId, SetManualVehiclesRequest request, CancellationToken ct = default);
    Task<ExerciseReferencesDto> GetVersionReferencesAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
}

/// <summary>
/// Giáo trình (Duy 27/11): mỗi dòng syllabi là một bản (mã + lần ban hành + sửa đổi + ngày); kịch bản gắn với bản nó được dựng theo.
/// Training Manager nạp PDF, máy chủ đọc bằng <see cref="ManualPdfReader"/> và lưu nguyên file (không tạo ảnh) — Web hiển thị bằng pdf.js.
/// Tham chiếu của bài tập suy từ kịch bản các giai đoạn, không gõ tay ở bài.
/// </summary>
public sealed class ManualService(
    IManualRepository manuals, IUserRepository users, IManualStorage storage, IExerciseService exercises,
    IAuditTrail audit, IUnitOfWork uow, IMemoryCache cache, IOptions<ManualStorageOptions> options) : IManualService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan UploadLifetime = TimeSpan.FromMinutes(30);

    private sealed record PendingUpload(Guid ActorId, string FileName, string TempPath, string Sha256, PdfManual Manual);

    // ---------- Danh sách, chi tiết, file ----------

    public async Task<IReadOnlyList<ManualSummaryDto>> ListAsync(CancellationToken ct = default)
    {
        var syllabi = await manuals.ListSyllabiAsync(ct);
        var editions = (await manuals.ListCurrentAsync(withDetails: true, ct)).ToDictionary(e => e.SyllabusId);
        var counts = await manuals.CountActiveScenariosAsync(ct);
        var latest = syllabi.GroupBy(s => s.Code).ToDictionary(g => g.Key, g => g.MaxBy(EditionKey)!.Id);
        var vehicles = (await manuals.ListVehicleLinksAsync(ct)).ToLookup(x => x.SyllabusId);
        return [.. syllabi.OrderBy(s => s.Code, StringComparer.Ordinal).ThenByDescending(EditionKey).Select(s =>
        {
            var e = editions.GetValueOrDefault(s.Id);
            return new ManualSummaryDto(s.Id, s.Code, s.Title, s.Issue, s.Revision, s.IssueDate, latest[s.Code] == s.Id,
                counts.GetValueOrDefault(s.Id), e is not null && e.PdfPath.Length > 0, e?.PageCount ?? 0, e?.Sections.Count ?? 0,
                e?.CreatedAt, e?.UploadedBy.Username,
                [.. vehicles[s.Id].Select(x => new ManualVehicleDto(x.VehicleId, x.Vehicle.Code, x.Vehicle.Name)).OrderBy(v => v.Code, StringComparer.Ordinal)]);
        })];
    }

    public async Task<ManualDto> GetManualAsync(Guid syllabusId, CancellationToken ct = default)
    {
        var syllabus = await manuals.GetSyllabusAsync(syllabusId, ct) ?? throw NotFound("Không tìm thấy giáo trình");
        var edition = await manuals.GetCurrentAsync(syllabusId, withDetails: true, ct);
        return ToManualDto(syllabus, edition);
    }

    public async Task<ManualFile?> GetFileAsync(Guid syllabusId, CancellationToken ct = default)
    {
        var edition = await manuals.GetCurrentAsync(syllabusId, withDetails: false, ct);
        return edition is not null && storage.Resolve(edition.PdfPath) is { } path ? new ManualFile(path, edition.SourceSha256) : null;
    }

    private static ManualDto ToManualDto(Syllabus s, ManualEdition? e) => new(
        s.Id, s.Code, s.Title, s.Issue, s.Revision, s.IssueDate,
        e is null ? null : new ManualEditionDto(
            e.Id, e.Issue, e.Revision, e.IssueDate, e.PageCount, e.CreatedAt, e.UploadedBy.Username,
            [.. e.Pages.OrderBy(p => p.PageIndex).Select(p => new ManualPageDto(p.PageIndex, p.PageLabel, p.Width, p.Height, ReadBox(p.LabelBox)))],
            [.. e.Sections.OrderBy(x => x.StartPageIndex).ThenBy(x => x.Level).Select(ToSectionDto)]),
        e is not null && Mismatch(s, e));

    private static ManualSectionDto ToSectionDto(ManualSection x) => new(
        x.Code, x.ParentCode, ManualReferenceParser.Display(x.Code), x.Title, x.Level,
        x.StartPageIndex, x.StartPageLabel, x.EndPageIndex, ReadBox(x.TitleBox));

    private static bool Mismatch(Syllabus s, ManualEdition e) =>
        !string.Equals(s.Issue, e.Issue, StringComparison.OrdinalIgnoreCase) || !string.Equals(s.Revision, e.Revision, StringComparison.OrdinalIgnoreCase);

    /// <summary>"Ban hành 03 / Sửa đổi 00 · 13/03/2026".</summary>
    public static string EditionLabel(Syllabus s) => $"Ban hành {s.Issue} / Sửa đổi {s.Revision} · {s.IssueDate:dd/MM/yyyy}";

    private static (string, string) EditionKey(Syllabus s) => (s.Issue.PadLeft(4, '0'), s.Revision.PadLeft(4, '0'));

    // ---------- Nạp PDF: xem trước rồi xác nhận ----------

    public async Task<ManualUploadPreviewDto> PreviewAsync(Guid actorId, string fileName, Stream pdf, CancellationToken ct = default)
    {
        var max = options.Value.MaxUploadBytes;
        using var copy = new MemoryStream();
        var buffer = new byte[1 << 16];
        int read;
        while ((read = await pdf.ReadAsync(buffer, ct)) > 0)
        {
            if (copy.Length + read > max) throw Invalid($"File vượt {max / 1024 / 1024} MB");
            copy.Write(buffer, 0, read);
        }
        var bytes = copy.ToArray();
        if (bytes.Length < 5 || bytes[0] != '%' || bytes[1] != 'P' || bytes[2] != 'D' || bytes[3] != 'F') throw Invalid("File không phải PDF");

        PdfManual manual;
        try
        {
            manual = ManualPdfReader.Read(bytes);
        }
        catch (ManualPdfException e)
        {
            throw Invalid(e.Message);
        }
        catch (Exception e) when (e is not AppException and not OperationCanceledException)
        {
            throw Invalid("Không đọc được file PDF (file hỏng hoặc có mật khẩu)");
        }
        if (manual.Sections.Count == 0) throw Invalid("PDF không có mục lục (bookmark) — xuất lại PDF từ Word có bật bookmark");

        var uploadId = Guid.CreateVersion7();
        var temp = Path.Combine(Path.GetTempPath(), $"agvs-manual-{uploadId:N}.pdf");
        await File.WriteAllBytesAsync(temp, bytes, ct);
        var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        var entry = new PendingUpload(actorId, Path.GetFileName(fileName), temp, sha, manual);
        cache.Set(CacheKey(uploadId), entry, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = UploadLifetime }
            .RegisterPostEvictionCallback((_, value, _, _) => TryDelete(((PendingUpload)value!).TempPath)));

        var sameCode = (await manuals.ListSyllabiAsync(ct)).Where(s => s.Code == manual.Code).ToList();
        var existing = sameCode.FirstOrDefault(s => s.Issue == manual.Issue && s.Revision == manual.Revision);
        var latest = sameCode.MaxBy(EditionKey);
        var counts = await manuals.CountActiveScenariosAsync(ct);
        var hasImages = existing is not null && await manuals.GetCurrentAsync(existing.Id, withDetails: false, ct) is { PdfPath.Length: > 0 };
        var quotes = QuoteBoxes(manual);

        var warnings = new List<string>();
        if (existing is not null)
            warnings.Add(hasImages ? "Bản này đã có PDF — xác nhận sẽ thay file cũ." : "Bản này đã có trong danh mục, chưa có PDF.");
        else if (latest is not null && EditionKey(latest).CompareTo((manual.Issue.PadLeft(4, '0'), manual.Revision.PadLeft(4, '0'))) > 0)
            warnings.Add($"Bản này cũ hơn bản đang có ({latest.Issue}/{latest.Revision}).");
        else
            warnings.Add("Bản giáo trình mới: chưa có kịch bản nào theo bản này. Kịch bản đang dùng vẫn theo bản cũ cho tới khi đội phát triển phát hành bộ kịch bản mới.");
        if (manual.IssueDate is null) warnings.Add("Không đọc được ngày ban hành — nhập tay trước khi xác nhận.");
        var missing = quotes.Count(q => q.Boxes.Count == 0);
        if (missing > 0) warnings.Add($"{missing} câu trích không tìm thấy trong PDF (vẫn hiện câu, không tô).");

        // Gợi ý xe: bản này đã gán thì giữ, bản mới thì lấy theo bản mới nhất cùng mã
        var links = (await manuals.ListVehicleLinksAsync(ct)).ToLookup(x => x.SyllabusId, x => x.VehicleId);
        IReadOnlyList<Guid> suggested = existing is not null && links[existing.Id].Any() ? [.. links[existing.Id]]
            : latest is not null ? [.. links[latest.Id]] : [];

        return new ManualUploadPreviewDto(uploadId, entry.FileName, manual.Code, existing?.Title ?? latest?.Title, manual.Issue, manual.Revision,
            manual.IssueDate, manual.PageCount, manual.Sections.Count, manual.Labels.Count, quotes.Count, quotes.Count - missing,
            existing?.Id, hasImages, existing is null ? 0 : counts.GetValueOrDefault(existing.Id),
            latest is null ? null : $"{latest.Issue}/{latest.Revision} · {latest.IssueDate:dd/MM/yyyy}", warnings, suggested);
    }

    public async Task<ManualDto> ConfirmAsync(Guid actorId, Guid uploadId, ConfirmManualUploadRequest request, CancellationToken ct = default)
    {
        if (!cache.TryGetValue(CacheKey(uploadId), out PendingUpload? pending) || pending is null || pending.ActorId != actorId || !File.Exists(pending.TempPath))
            throw NotFound("Bản xem trước không còn (quá 30 phút) — chọn lại file PDF");
        var title = (request.Title ?? "").Trim();
        if (title.Length is < 3 or > 200) throw new AppException(ErrorCodes.ValidationFailed, "Tên giáo trình dài 3–200 ký tự") { Details = [new ErrorDetail("title", "Tên giáo trình dài 3–200 ký tự")] };
        var m = pending.Manual;
        var issueDate = request.IssueDate ?? m.IssueDate
            ?? throw new AppException(ErrorCodes.ValidationFailed, "Nhập ngày ban hành") { Details = [new ErrorDetail("issueDate", "Nhập ngày ban hành")] };
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var vehicleIds = await CheckVehiclesAsync(request.VehicleIds, ct);

        var syllabus = await manuals.FindSyllabusAsync(m.Code, m.Issue, m.Revision, ct);
        var created = syllabus is null;
        if (syllabus is null)
        {
            syllabus = new Syllabus { Id = Guid.CreateVersion7(), Code = m.Code, Title = title, Issue = m.Issue, Revision = m.Revision, IssueDate = issueDate };
            manuals.Add(syllabus);
        }
        else
        {
            syllabus.Title = title;
            syllabus.IssueDate = issueDate;
        }

        var edition = new ManualEdition
        {
            SyllabusId = syllabus.Id,
            Issue = m.Issue,
            Revision = m.Revision,
            IssueDate = issueDate,
            PageCount = (short)m.PageCount,
            SourceSha256 = pending.Sha256,
            UploadedById = actor.Id,
            UploadedBy = actor,
        };
        var folder = $"{m.Code}/{m.Issue}-{m.Revision}-{edition.Id:N}";
        try
        {
            await using (var file = File.OpenRead(pending.TempPath))
                edition.PdfPath = await storage.SaveAsync(folder, "manual.pdf", file, ct);
            for (var i = 1; i <= m.PageCount; i++)
            {
                var (w, h) = m.Sizes[i - 1];
                edition.Pages.Add(new ManualPage
                {
                    PageIndex = (short)i,
                    PageLabel = m.Labels.GetValueOrDefault(i),
                    Width = (short)Math.Round(w),
                    Height = (short)Math.Round(h),
                    LabelBox = WriteBox(m.LabelBoxes.GetValueOrDefault(i)),
                });
            }
            foreach (var s in m.Sections)
                edition.Sections.Add(new ManualSection
                {
                    Code = s.Code,
                    ParentCode = s.ParentCode,
                    Title = s.Title.Length > 300 ? s.Title[..300] : s.Title,
                    Level = (short)s.Level,
                    StartPageIndex = (short)s.StartPage,
                    StartPageLabel = m.Labels.GetValueOrDefault(s.StartPage),
                    EndPageIndex = (short)s.EndPage,
                    TitleBox = WriteBox(s.TitleBox),
                });
            foreach (var (q, boxes) in QuoteBoxes(m))
                edition.Quotes.Add(new ManualQuote
                {
                    RefKey = $"scenario:{q.ScenarioCode}",
                    SectionCode = q.SectionCode,
                    Quote = q.Text.Length > 300 ? q.Text[..300] : q.Text,
                    Boxes = JsonSerializer.Serialize(boxes.Select(ToBoxDto), Json),
                });

            var old = created ? [] : await manuals.ListBySyllabusAsync(syllabus.Id, ct);
            var oldFolders = old.Select(o => o.PdfPath).Where(p => p.Contains('/')).Select(p => p[..p.LastIndexOf('/')]).ToList();
            foreach (var o in old) manuals.Remove(o);
            manuals.Add(edition);
            await manuals.SetVehiclesAsync(syllabus.Id, vehicleIds, ct);
            audit.Record(actor, AuditActions.ManualUploaded, "SYLLABUS", syllabus.Id.ToString(), new
            {
                syllabus.Code,
                m.Issue,
                m.Revision,
                IssueDate = issueDate,
                Pages = m.PageCount,
                Sections = edition.Sections.Count,
                Quotes = edition.Quotes.Count,
                NewEdition = created,
                Replaced = old.Count > 0,
                Vehicles = vehicleIds.Count,
            });
            await uow.SaveChangesAsync(ct);
            foreach (var f in oldFolders) storage.DeleteFolder(f);
        }
        catch
        {
            storage.DeleteFolder(folder);
            throw;
        }
        cache.Remove(CacheKey(uploadId));
        return await GetManualAsync(syllabus.Id, ct);
    }

    public async Task<ManualSummaryDto> SetVehiclesAsync(Guid actorId, Guid syllabusId, SetManualVehiclesRequest request, CancellationToken ct = default)
    {
        var syllabus = await manuals.GetSyllabusAsync(syllabusId, ct) ?? throw NotFound("Không có bản giáo trình này");
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var vehicleIds = await CheckVehiclesAsync(request.VehicleIds, ct);
        await manuals.SetVehiclesAsync(syllabusId, vehicleIds, ct);
        audit.Record(actor, AuditActions.ManualVehiclesSaved, "SYLLABUS", syllabusId.ToString(), new
        {
            syllabus.Code,
            syllabus.Issue,
            syllabus.Revision,
            Vehicles = vehicleIds.Count,
        });
        await uow.SaveChangesAsync(ct);
        return (await ListAsync(ct)).First(m => m.SyllabusId == syllabusId);
    }

    /// <summary>Xe / thiết bị chọn cho giáo trình: ít nhất một, đều có thật và không nằm trong thùng rác.</summary>
    private async Task<IReadOnlyList<Guid>> CheckVehiclesAsync(IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        var ids = (requested ?? []).Distinct().ToList();
        if (ids.Count == 0)
            throw new AppException(ErrorCodes.ValidationFailed, "Chọn ít nhất một xe / thiết bị dùng giáo trình này")
            { Details = [new ErrorDetail("vehicleIds", "Chọn ít nhất một xe / thiết bị dùng giáo trình này")] };
        var found = (await manuals.ListVehiclesAsync(ids, ct)).Select(v => v.Id).ToHashSet();
        if (ids.Any(id => !found.Contains(id)))
            throw new AppException(ErrorCodes.ValidationFailed, "Có xe / thiết bị không còn trong danh mục — tải lại trang rồi chọn lại")
            { Details = [new ErrorDetail("vehicleIds", "Có xe / thiết bị không còn trong danh mục — tải lại trang rồi chọn lại")] };
        return ids;
    }

    /// <summary>Câu trích (<see cref="ManualQuotes"/>) của giáo trình này kèm khung tìm được trong các trang của mục.</summary>
    private static List<(ManualQuotes.Quote Quote, IReadOnlyList<PdfBox> Boxes)> QuoteBoxes(PdfManual m)
    {
        var sections = m.Sections.ToDictionary(s => s.Code, StringComparer.Ordinal);
        return [.. ManualQuotes.All.Where(q => q.SyllabusCode == m.Code).Select(q =>
        {
            IReadOnlyList<PdfBox> boxes = sections.TryGetValue(q.SectionCode, out var s)
                ? ManualPdfReader.FindQuote(m, Enumerable.Range(s.StartPage, s.EndPage - s.StartPage + 1), q.Text)
                : [];
            return (q, boxes);
        })];
    }

    private static string CacheKey(Guid id) => $"manual-upload:{id}";

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    // ---------- Tham chiếu của một phiên bản bài tập (suy từ kịch bản các giai đoạn) ----------

    private sealed record Use(ManualRef Ref, ReferenceUseDto Dto);

    public async Task<ExerciseReferencesDto> GetVersionReferencesAsync(Guid actorId, Guid versionId, CancellationToken ct = default)
    {
        // quyền xem bài (BR-12) như GET /exercise-versions/{id}
        var version = await exercises.GetVersionAsync(actorId, versionId, ct);
        var scenarios = (await manuals.ListScenariosWithStepsAsync([.. version.Stages.Select(s => s.ScenarioId).Distinct()], ct))
            .ToDictionary(s => s.Id);
        var editions = (await manuals.ListCurrentAsync(withDetails: true, ct)).ToDictionary(e => e.SyllabusId);
        // mã giáo trình ghi trong tham chiếu ("M-096 §8.5") ứng với bản giáo trình của kịch bản trong bài — không lấy bản mới nhất
        var byCode = scenarios.Values.Select(s => s.Syllabus).DistinctBy(s => s.Code).ToDictionary(s => s.Code);
        var all = await manuals.ListSyllabiAsync(ct);
        Syllabus? SyllabusOf(string code) => byCode.GetValueOrDefault(code) ?? all.Where(s => s.Code == code).MaxBy(EditionKey);

        var uses = new List<Use>();
        var others = new List<(string Text, ReferenceUseDto Use)>();
        void Collect(string? text, string? syllabus, ReferenceUseDto use)
        {
            var parsed = ManualReferenceParser.Parse(text, syllabus);
            uses.AddRange(parsed.Refs.Select(r => new Use(r, use with { Note = r.Note })));
            others.AddRange(parsed.OtherSources.Select(o => (o, use)));
        }

        foreach (var stage in version.Stages.OrderBy(s => s.StageNumber))
        {
            if (!scenarios.TryGetValue(stage.ScenarioId, out var scenario)) continue;
            var code = scenario.Syllabus.Code;
            var prefix = $"Giai đoạn {stage.StageNumber}";
            Collect(scenario.ManualSection, code, new ReferenceUseDto(ReferenceUseKind.Stage, stage.StageNumber, $"{prefix} · Kịch bản {scenario.Code}", null));
            var steps = scenario.Objectives.OrderBy(o => o.ObjectiveOrder).SelectMany(o => o.Steps).ToList();
            foreach (var order in stage.RequiredStepOrders)
                foreach (var step in steps.Where(s => s.StepOrder == order))
                    Collect(step.ManualReference, code, new ReferenceUseDto(ReferenceUseKind.Step, stage.StageNumber, $"{prefix} · Bước {order}: {Shorten(step.Instruction, 90)}", null));
            foreach (var rule in stage.Rules)
                Collect(rule.Source, code, new ReferenceUseDto(ReferenceUseKind.Rule, stage.StageNumber, $"{prefix} · Quy tắc {rule.MistakeType ?? rule.TriggerEvent}", null));
        }
        var quoteKeys = version.Stages.Select(s => scenarios.GetValueOrDefault(s.ScenarioId)?.Code).OfType<string>().Select(c => $"scenario:{c}").ToHashSet();

        var groups = new List<ManualReferenceGroupDto>();
        foreach (var bySyllabus in uses.GroupBy(u => u.Ref.SyllabusCode).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var syllabus = SyllabusOf(bySyllabus.Key);
            var edition = syllabus is null ? null : editions.GetValueOrDefault(syllabus.Id);
            var items = bySyllabus.GroupBy(u => (u.Ref.Code, u.Ref.EndCode))
                .Select(g => ToReference(g.Key.Code, g.Key.EndCode, [.. g], edition, quoteKeys))
                .OrderBy(i => i.StartPage ?? int.MaxValue).ThenBy(i => i.Code, StringComparer.Ordinal)
                .ToList();
            groups.Add(new ManualReferenceGroupDto(
                syllabus?.Id, bySyllabus.Key, syllabus?.Title, syllabus is null ? null : EditionLabel(syllabus),
                edition is not null && edition.PdfPath.Length > 0, syllabus is not null && edition is not null && Mismatch(syllabus, edition), items));
        }
        var otherDtos = others.GroupBy(o => o.Text, StringComparer.OrdinalIgnoreCase)
            .Select(g => new OtherSourceDto(g.First().Text, [.. g.Select(x => x.Use).DistinctBy(u => u.Label)]))
            .ToList();
        return new ExerciseReferencesDto(version.Id, groups, otherDtos);
    }

    private static ExerciseReferenceDto ToReference(string code, string? endCode, List<Use> uses, ManualEdition? edition, HashSet<string> quoteKeys)
    {
        var display = ManualReferenceParser.Display(code, endCode);
        var useDtos = uses.Select(u => u.Dto).DistinctBy(u => (u.Label, u.Note)).ToList();
        if (edition is null) return new(code, endCode, display, null, null, false, null, null, null, [], [], null, useDtos, []);

        var byCode = edition.Sections.ToDictionary(s => s.Code, StringComparer.Ordinal);
        // mục lục không có đúng mã (mục sâu chưa tách được, ghi nhầm) → dùng mục cha gần nhất
        ManualSection? section = null;
        for (var probe = code; probe is not null && section is null; probe = ManualReferenceParser.ParentOf(probe))
            section = byCode.GetValueOrDefault(probe);
        if (section is null) return new(code, endCode, display, null, null, false, null, null, null, [], [], null, useDtos, []);

        var exact = section.Code == code;
        var last = endCode is not null && byCode.TryGetValue(endCode, out var end) ? Math.Max(end.EndPageIndex, section.EndPageIndex) : section.EndPageIndex;
        var labels = uses.SelectMany(u => u.Ref.PageLabels).ToHashSet();
        var pages = edition.Pages.Where(p => (p.PageIndex >= section.StartPageIndex && p.PageIndex <= last) || (p.PageLabel is not null && labels.Contains(p.PageLabel)))
            .OrderBy(p => p.PageIndex).ToList();
        var focus = pages.Where(p => p.PageLabel is not null && labels.Contains(p.PageLabel)).Select(p => (int)p.PageIndex).ToList();
        if (focus.Count == 0 && pages.Count > 0) focus.Add(pages.Any(p => p.PageIndex == section.StartPageIndex) ? section.StartPageIndex : pages[0].PageIndex);

        var quotes = edition.Quotes
            .Where(q => quoteKeys.Contains(q.RefKey) && Related(q.SectionCode, section.Code))
            .Select(q => new ReferenceQuoteDto(q.Quote, JsonSerializer.Deserialize<List<BoxDto>>(q.Boxes, Json) ?? []))
            .DistinctBy(q => q.Quote)
            .ToList();
        return new(code, endCode, display, section.Code, section.Title, exact, section.StartPageIndex, section.StartPageLabel, last,
            focus, [.. pages.Select(p => (int)p.PageIndex)], ReadBox(section.TitleBox), useDtos, quotes);
    }

    /// <summary>Câu trích của mục con / mục cha cùng nhánh: "8.5.3" ↔ "8.5".</summary>
    private static bool Related(string a, string b) =>
        a == b || a.StartsWith(b + ".", StringComparison.Ordinal) || b.StartsWith(a + ".", StringComparison.Ordinal);

    private static string Shorten(string text, int max) => text.Length <= max ? text : text[..(max - 1)].TrimEnd() + "…";

    private static BoxDto ToBoxDto(PdfBox b) => new(b.Page, b.X, b.Y, b.W, b.H);

    private static string? WriteBox(PdfBox? b) => b is null ? null : JsonSerializer.Serialize(ToBoxDto(b), Json);

    private static BoxDto? ReadBox(string? json) => json is null ? null : JsonSerializer.Deserialize<BoxDto>(json, Json);

    private static AppException NotFound(string message) => new(ErrorCodes.NotFound, message, AppErrorKind.NotFound);

    private static AppException Invalid(string message) =>
        new(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail("file", message)] };
}
