using System.Text.Json;

using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Catalog.Validators;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.BLL.Modules.Exercises.Validators;
using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.BLL.Modules.Settings.Validators;

using FluentValidation;

using Xunit;

namespace AGVS.BLL.Tests;

/// <summary>
/// QA 03/12: body thiếu danh sách (stages, steps, rules, limits…) phải trả lỗi kiểm tra (400), không ném lỗi máy chủ (500).
/// Dựng DTO bằng System.Text.Json như API để danh sách thiếu thành null.
/// </summary>
public class ValidatorNullListTests
{
    private static T From<T>(string json) => JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Web)!;

    private static async Task AssertInvalid<T>(IValidator<T> validator, T input, string field)
    {
        var result = await validator.ValidateAsync(input);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Equals(field, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public Task Bai_tap_thieu_stages_la_loi_kiem_tra() =>
        AssertInvalid(new ExerciseVersionInputValidator(), From<ExerciseVersionInput>("""{"name":"QA"}"""), "Stages");

    [Fact]
    public Task Stage_thieu_buoc_bat_buoc_la_loi_kiem_tra() =>
        AssertInvalid(new ExerciseVersionInputValidator(),
            From<ExerciseVersionInput>("""{"name":"QA","stages":[{"stageNumber":1,"scenarioId":"01a00000-0000-7000-8000-000000000001"}]}"""),
            "Stages[0].RequiredStepOrders");

    [Fact]
    public Task Kich_ban_thieu_buoc_va_vung_toc_do_la_loi_kiem_tra() =>
        AssertInvalid(new UpdateScenarioRequestValidator(), From<UpdateScenarioRequest>("""{"description":"QA"}"""), "Steps");

    [Fact]
    public Task Quy_tac_cham_thieu_danh_sach_la_loi_kiem_tra() =>
        AssertInvalid(new ScoringSettingsValidator(), From<ScoringSettingsDto>("{}"), "Rules");

    [Fact]
    public Task Gioi_han_toc_do_thieu_danh_sach_la_loi_kiem_tra() =>
        AssertInvalid(new SpeedLimitSettingsValidator(), From<SpeedLimitSettingsDto>("{}"), "Limits");
}
