namespace AGVS.DAL.Entities;

/// <summary>Phương tiện mô phỏng: BLISS-FOX F16D, F4D.</summary>
public class Vehicle : BaseEntity
{
    /// <summary>Mã ngắn: F16D, F4D</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public VehicleKind Kind { get; set; }
    public string? Description { get; set; }
    public ICollection<Scenario> Scenarios { get; set; } = [];
    public uint RowVersion { get; set; }
}
