namespace AGVS.DAL.Entities;

/// <summary>Tham số chấm điểm của kịch bản (chỉnh trên Portal). Backend chấm lại lượt tập theo bảng này.</summary>
public class ScoringParameter : BaseEntity
{
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    /// <summary>vd. max_speed_kmh, stop_tolerance_m, violation_penalty</summary>
    public required string Key { get; set; }
    public decimal Value { get; set; }
    public string? Unit { get; set; }
    public string? Description { get; set; }
}
