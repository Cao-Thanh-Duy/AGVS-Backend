using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Manuals.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Manuals;

public interface IManualService
{
    Task<ManualDto> GetManualAsync(Guid syllabusId, CancellationToken ct = default);
    /// <summary>Nạp gói zip do tools/manuals xuất (manifest.json + pages/pNNN.webp). Cùng lần ban hành thì thay bản cũ.</summary>
    Task<ManualDto> UploadAsync(Guid actorId, Guid syllabusId, Stream zip, CancellationToken ct = default);
    Task<ManualPageFile?> GetPageImageAsync(Guid syllabusId, int pageIndex, CancellationToken ct = default);
    Task<ManualUsageDto> GetUsageAsync(CancellationToken ct = default);
    Task<ExerciseReferencesDto> GetVersionReferencesAsync(Guid actorId, Guid versionId, CancellationToken ct = default);
}

public sealed partial class ManualService(
    IManualRepository manuals, IUserRepository users, IManualStorage storage, IExerciseService exercises,
    IAuditTrail audit, IUnitOfWork uow, IOptions<ManualStorageOptions> options) : IManualService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    [GeneratedRegex(@"^pages/p\d{3,4}\.webp$")]
    private static partial Regex PageFile();

    [GeneratedRegex(@"^[A-Za-z0-9]{1,8}$")]
    private static partial Regex IssuePart();

    // ---------- Giáo trình + mục lục ----------

    public async Task<ManualDto> GetManualAsync(Guid syllabusId, CancellationToken ct = default)
    {
        var syllabus = await manuals.GetSyllabusAsync(syllabusId, ct) ?? throw NotFound("Không tìm thấy giáo trình");
        var edition = await manuals.GetCurrentAsync(syllabusId, withDetails: true, ct);
        return ToManualDto(syllabus, edition);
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

    // Danh mục giáo trình (syllabi) là bản Backend đang dùng; ảnh của lần ban hành khác thì Web cảnh báo đối chiếu lại
    private static bool Mismatch(Syllabus s, ManualEdition e) =>
        !string.Equals(s.Issue, e.Issue, StringComparison.OrdinalIgnoreCase) || !string.Equals(s.Revision, e.Revision, StringComparison.OrdinalIgnoreCase);

    private static string EditionLabel(ManualEdition e) => $"Ban hành {e.Issue} / Sửa đổi {e.Revision}";

    // ---------- Nạp gói ảnh ----------

    private sealed record ManifestBox(int Page, double X, double Y, double W, double H);
    private sealed record ManifestPage(int Index, string? Label, string File, int Width, int Height, string Sha256, ManifestBox? LabelBox);
    private sealed record ManifestSection(string Code, string? ParentCode, string Title, int Level, int StartPage, string? StartPageLabel, int EndPage, ManifestBox? TitleBox);
    private sealed record ManifestQuote(string RefKey, string SectionCode, string Quote, List<ManifestBox>? Boxes);
    private sealed record Manifest(
        int Format, string SyllabusCode, string Issue, string Revision, string? IssueDate, int PageCount, string SourceSha256,
        List<ManifestPage> Pages, List<ManifestSection> Sections, List<ManifestQuote>? Quotes);

    public async Task<ManualDto> UploadAsync(Guid actorId, Guid syllabusId, Stream zip, CancellationToken ct = default)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var syllabus = await manuals.GetSyllabusAsync(syllabusId, ct) ?? throw NotFound("Không tìm thấy giáo trình");

        // ZipArchive cần stream tua được: chép gói ra file tạm (xoá khi đóng), chặn gói quá lớn ngay khi chép
        await using var temp = new FileStream(Path.GetTempFileName(), FileMode.Create, FileAccess.ReadWrite, FileShare.None, 1 << 16,
            FileOptions.DeleteOnClose | FileOptions.Asynchronous);
        var buffer = new byte[1 << 16];
        long size = 0;
        int read;
        while ((read = await zip.ReadAsync(buffer, ct)) > 0)
        {
            size += read;
            if (size > options.Value.MaxUploadBytes) throw Invalid($"Gói vượt {options.Value.MaxUploadBytes / 1024 / 1024} MB");
            await temp.WriteAsync(buffer.AsMemory(0, read), ct);
        }
        temp.Position = 0;

        ZipArchive archive;
        try
        {
            archive = new ZipArchive(temp, ZipArchiveMode.Read, leaveOpen: true);
        }
        catch (InvalidDataException)
        {
            throw Invalid("File không phải gói zip do tools/manuals xuất");
        }
        using var _ = archive;
        var manifest = ReadManifest(archive);
        Validate(manifest, syllabus, archive);

        var edition = new ManualEdition
        {
            SyllabusId = syllabus.Id,
            Issue = manifest.Issue,
            Revision = manifest.Revision,
            IssueDate = DateOnly.TryParse(manifest.IssueDate, out var d) ? d : null,
            PageCount = (short)manifest.PageCount,
            SourceSha256 = manifest.SourceSha256.ToLowerInvariant(),
            UploadedById = actor.Id,
            UploadedBy = actor,
        };
        var folder = $"{syllabus.Code}/{manifest.Issue}-{manifest.Revision}-{edition.Id:N}";
        try
        {
            foreach (var p in manifest.Pages)
            {
                await using var image = archive.GetEntry(p.File)!.Open();
                await using var copy = new MemoryStream();
                await image.CopyToAsync(copy, ct);
                var bytes = copy.ToArray();
                if (!IsWebp(bytes)) throw Invalid($"{p.File} không phải ảnh WebP");
                var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));
                copy.Position = 0;
                var path = await storage.SaveAsync(folder, Path.GetFileName(p.File), copy, ct);
                edition.Pages.Add(new ManualPage
                {
                    PageIndex = (short)p.Index,
                    PageLabel = p.Label,
                    ImagePath = path,
                    Width = (short)p.Width,
                    Height = (short)p.Height,
                    Sha256 = sha,
                    LabelBox = WriteBox(p.LabelBox),
                });
            }
            foreach (var s in manifest.Sections)
                edition.Sections.Add(new ManualSection
                {
                    Code = s.Code,
                    ParentCode = s.ParentCode,
                    Title = s.Title.Trim(),
                    Level = (short)s.Level,
                    StartPageIndex = (short)s.StartPage,
                    StartPageLabel = s.StartPageLabel,
                    EndPageIndex = (short)s.EndPage,
                    TitleBox = WriteBox(s.TitleBox),
                });
            foreach (var q in manifest.Quotes ?? [])
                edition.Quotes.Add(new ManualQuote
                {
                    RefKey = q.RefKey,
                    SectionCode = q.SectionCode,
                    Quote = q.Quote.Length > 300 ? q.Quote[..300] : q.Quote,
                    Boxes = JsonSerializer.Serialize((q.Boxes ?? []).Select(ToBoxDto), Json),
                });

            var old = await manuals.FindAsync(syllabus.Id, manifest.Issue, manifest.Revision, ct);
            var oldFolder = old?.Pages.Select(p => p.ImagePath).FirstOrDefault() is { } oldPath ? oldPath[..oldPath.LastIndexOf('/')] : null;
            if (old is not null) manuals.Remove(old);
            manuals.Add(edition);
            audit.Record(actor, AuditActions.ManualUploaded, "SYLLABUS", syllabus.Id.ToString(), new
            {
                syllabus.Code,
                manifest.Issue,
                manifest.Revision,
                Pages = edition.Pages.Count,
                Sections = edition.Sections.Count,
                Quotes = edition.Quotes.Count,
                Replaced = old is not null,
            });
            await uow.SaveChangesAsync(ct);
            if (oldFolder is not null) storage.DeleteFolder(oldFolder);
        }
        catch
        {
            storage.DeleteFolder(folder);
            throw;
        }
        return await GetManualAsync(syllabusId, ct);
    }

    private static Manifest ReadManifest(ZipArchive archive)
    {
        var entry = archive.GetEntry("manifest.json") ?? throw Invalid("Gói thiếu manifest.json");
        try
        {
            using var stream = entry.Open();
            return JsonSerializer.Deserialize<Manifest>(stream, Json) ?? throw Invalid("manifest.json rỗng");
        }
        catch (JsonException e)
        {
            throw Invalid($"manifest.json sai dạng: {e.Message}");
        }
    }

    private static void Validate(Manifest m, Syllabus syllabus, ZipArchive archive)
    {
        if (m.Format != 1) throw Invalid("Gói xuất bằng phiên bản script khác (format phải là 1)");
        if (!string.Equals(m.SyllabusCode, syllabus.Code, StringComparison.OrdinalIgnoreCase))
            throw Invalid($"Gói của {m.SyllabusCode}, không phải {syllabus.Code}");
        if (!IssuePart().IsMatch(m.Issue ?? "") || !IssuePart().IsMatch(m.Revision ?? "")) throw Invalid("Lần ban hành / sửa đổi không hợp lệ");
        if (m.PageCount is < 1 or > 2000) throw Invalid("Số trang không hợp lệ");
        if (m.Pages is null || m.Pages.Count == 0) throw Invalid("Gói không có trang nào");
        if (m.Sections is null) throw Invalid("Gói thiếu mục lục");
        var seen = new HashSet<int>();
        foreach (var p in m.Pages)
        {
            if (p.Index < 1 || p.Index > m.PageCount || !seen.Add(p.Index)) throw Invalid($"Trang {p.Index} không hợp lệ hoặc lặp");
            if (!PageFile().IsMatch(p.File ?? "") || archive.GetEntry(p.File!) is null) throw Invalid($"Thiếu ảnh {p.File}");
            if (p.Width is < 100 or > 5000 || p.Height is < 100 or > 8000) throw Invalid($"Kích thước ảnh trang {p.Index} không hợp lệ");
        }
        var codes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var s in m.Sections)
        {
            if (string.IsNullOrWhiteSpace(s.Code) || s.Code.Length > 32 || !codes.Add(s.Code)) throw Invalid($"Mục \"{s.Code}\" không hợp lệ hoặc lặp");
            if (string.IsNullOrWhiteSpace(s.Title)) throw Invalid($"Mục {s.Code} thiếu tiêu đề");
            if (s.StartPage < 1 || s.EndPage < s.StartPage || s.EndPage > m.PageCount) throw Invalid($"Trang của mục {s.Code} không hợp lệ");
        }
    }

    private static bool IsWebp(byte[] b) =>
        b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P';

    // ---------- Ảnh trang ----------

    public async Task<ManualPageFile?> GetPageImageAsync(Guid syllabusId, int pageIndex, CancellationToken ct = default)
    {
        if (pageIndex is < 1 or > short.MaxValue) return null;
        var page = await manuals.GetPageAsync(syllabusId, (short)pageIndex, ct);
        return page is not null && storage.Resolve(page.ImagePath) is { } path ? new ManualPageFile(path, page.Sha256) : null;
    }

    // ---------- Mục đang được trích (cho script xuất ảnh) ----------

    public async Task<ManualUsageDto> GetUsageAsync(CancellationToken ct = default)
    {
        var syllabi = await manuals.ListSyllabiAsync(ct);
        var texts = await manuals.ListReferenceTextsAsync(ct);
        var refs = texts.SelectMany(t => ManualReferenceParser.Parse(t.Text, t.DefaultSyllabusCode).Refs).ToList();
        return new ManualUsageDto([.. syllabi.Select(s => new ManualUsageSyllabusDto(s.Code, [..
            refs.Where(r => r.SyllabusCode == s.Code)
                .GroupBy(r => (r.Code, r.EndCode))
                .Select(g => new ManualUsageRefDto(g.Key.Code, g.Key.EndCode, [.. g.SelectMany(r => r.PageLabels).Distinct().Order()]))
                .OrderBy(r => r.Code, StringComparer.Ordinal)]))]);
    }

    // ---------- Tham chiếu của một phiên bản bài tập ----------

    private sealed record Use(ManualRef Ref, ReferenceUseDto Dto);

    public async Task<ExerciseReferencesDto> GetVersionReferencesAsync(Guid actorId, Guid versionId, CancellationToken ct = default)
    {
        // quyền xem bài (BR-12) như GET /exercise-versions/{id}
        var version = await exercises.GetVersionAsync(actorId, versionId, ct);
        var scenarios = (await manuals.ListScenariosWithStepsAsync([.. version.Stages.Select(s => s.ScenarioId).Distinct()], ct))
            .ToDictionary(s => s.Id);
        var syllabi = (await manuals.ListSyllabiAsync(ct)).ToDictionary(s => s.Code);
        var editions = (await manuals.ListCurrentAsync(ct)).ToDictionary(e => e.SyllabusId);

        var uses = new List<Use>();
        var others = new List<(string Text, ReferenceUseDto Use)>();
        void Collect(string? text, string? syllabus, ReferenceUseDto use)
        {
            var parsed = ManualReferenceParser.Parse(text, syllabus);
            uses.AddRange(parsed.Refs.Select(r => new Use(r, use with { Note = r.Note })));
            others.AddRange(parsed.OtherSources.Select(o => (o, use)));
        }

        var firstSyllabus = version.Stages.OrderBy(s => s.StageNumber).Select(s => scenarios.GetValueOrDefault(s.ScenarioId)?.Syllabus.Code).FirstOrDefault();
        Collect(version.ReferenceProcedure, firstSyllabus, new ReferenceUseDto(ReferenceUseKind.Exercise, null, "Quy trình tham chiếu của bài", null));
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
            var syllabus = syllabi.GetValueOrDefault(bySyllabus.Key);
            var edition = syllabus is null ? null : editions.GetValueOrDefault(syllabus.Id);
            var items = bySyllabus.GroupBy(u => (u.Ref.Code, u.Ref.EndCode))
                .Select(g => ToReference(g.Key.Code, g.Key.EndCode, [.. g], edition, quoteKeys))
                .OrderBy(i => i.StartPage ?? int.MaxValue).ThenBy(i => i.Code, StringComparer.Ordinal)
                .ToList();
            groups.Add(new ManualReferenceGroupDto(
                syllabus?.Id, bySyllabus.Key, syllabus?.Title, edition is null ? null : EditionLabel(edition),
                edition is not null && edition.Pages.Count > 0, syllabus is not null && edition is not null && Mismatch(syllabus, edition), items));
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

    private static BoxDto ToBoxDto(ManifestBox b) => new(b.Page, b.X, b.Y, b.W, b.H);

    private static string? WriteBox(ManifestBox? b) => b is null ? null : JsonSerializer.Serialize(ToBoxDto(b), Json);

    private static BoxDto? ReadBox(string? json) => json is null ? null : JsonSerializer.Deserialize<BoxDto>(json, Json);

    private static AppException NotFound(string message) => new(ErrorCodes.NotFound, message, AppErrorKind.NotFound);

    private static AppException Invalid(string message) =>
        new(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail("file", message)] };
}
