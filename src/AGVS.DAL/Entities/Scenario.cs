namespace AGVS.DAL.Entities;

/// <summary>Kịch bản trong Unity (12 kịch bản + 2 bài thử thách). Code khớp với scene/asset bên Unity.</summary>
public class Scenario : BaseEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public bool IsChallenge { get; set; }
    public string? Description { get; set; }
    public ICollection<ScoringParameter> ScoringParameters { get; set; } = [];
}
