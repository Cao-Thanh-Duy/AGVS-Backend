using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Fakes;

/// <summary>Nạp bản sao dữ liệu tham chiếu vào kho giả — không sửa mảng static của ReferenceData giữa các test.</summary>
public static class ReferenceSeed
{
    public static InMemoryStore WithReferenceData(this InMemoryStore store)
    {
        store.Vehicles.AddRange(ReferenceData.Vehicles.Select(v => new Vehicle
        {
            Id = v.Id,
            Code = v.Code,
            Name = v.Name,
            Category = v.Category,
            Manufacturer = v.Manufacturer,
            ModelAssetKey = v.ModelAssetKey,
        }));
        store.Syllabi.AddRange(ReferenceData.Syllabi.Select(s => new Syllabus
        {
            Id = s.Id,
            Code = s.Code,
            Title = s.Title,
            Issue = s.Issue,
            Revision = s.Revision,
            IssueDate = s.IssueDate,
        }));
        store.Maps.AddRange(ReferenceData.Maps.Select(m => new ApronMap
        {
            Id = m.Id,
            Code = m.Code,
            Name = m.Name,
            Routes = m.Routes,
            Stands = m.Stands,
            StartPoints = m.StartPoints,
            SpeedZones = m.SpeedZones,
        }));
        store.Scenarios.AddRange(ReferenceData.Scenarios.Select(s => new Scenario
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            VehicleId = s.VehicleId,
            MapId = s.MapId,
            SyllabusId = s.SyllabusId,
            ExerciseGroup = s.ExerciseGroup,
            Description = s.Description,
            ManualSection = s.ManualSection,
            FaultOptions = s.FaultOptions,
            RuleOptions = s.RuleOptions,
            StateVariants = s.StateVariants,
            UpdatedAt = s.UpdatedAt,
        }));
        store.Presets.AddRange(ReferenceData.WeatherPresets.Select(p => new WeatherPreset
        {
            Id = p.Id,
            Name = p.Name,
            Weather = p.Weather,
            Intensity = p.Intensity,
            VisibilityM = p.VisibilityM,
            SurfaceFriction = p.SurfaceFriction,
        }));
        store.ScoreRules.AddRange(ReferenceData.ScoreRules.Select(r => new ScoreRule
        {
            Id = r.Id,
            RuleKey = r.RuleKey,
            DefaultValue = r.DefaultValue,
            MinValue = r.MinValue,
            MaxValue = r.MaxValue,
            Critical = r.Critical,
            GroupKey = r.GroupKey,
        }));
        store.ScoringWeights.AddRange(ReferenceData.ScoringWeights.Select(w => new ScoringWeight
        {
            Id = w.Id,
            Key = w.Key,
            Label = w.Label,
            Value = w.Value,
            MinValue = w.MinValue,
            MaxValue = w.MaxValue,
            DisplayOrder = w.DisplayOrder,
        }));
        return store;
    }

    /// <summary>Một stage của phiên bản bài tập ở trạng thái <paramref name="status"/>.</summary>
    public static ExerciseStage Stage(Guid scenarioId, VersionStatus status, Guid? presetId = null, string? faultCode = null) => new()
    {
        ScenarioId = scenarioId,
        RouteCode = "PB-01",
        FaultCode = faultCode,
        StartWeatherPresetId = presetId ?? ReferenceData.ClearPresetId,
        Version = new ExerciseVersion { ExerciseId = Guid.CreateVersion7(), LearningObjective = "x", ReferenceProcedure = "x", Status = status },
    };
}
