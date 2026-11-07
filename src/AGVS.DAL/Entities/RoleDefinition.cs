namespace AGVS.DAL.Entities;

/// <summary>Bảng roles (Physical ERD v7.0): 4 vai trò cố định, seed theo migration. Khoá chính là chính enum <see cref="UserRole"/>.</summary>
public class RoleDefinition
{
    public UserRole Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
}
