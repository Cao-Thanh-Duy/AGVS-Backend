using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> b)
    {
        b.KeyColumn("vehicle_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasMaxLength(16);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(64);
        b.HasData(ReferenceData.Vehicles);
    }
}

internal sealed class ScenarioConfiguration : IEntityTypeConfiguration<Scenario>
{
    public void Configure(EntityTypeBuilder<Scenario> b)
    {
        b.KeyColumn("scenario_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasMaxLength(48);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(128);
        b.HasOne(x => x.Vehicle).WithMany(v => v.Scenarios).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ReferenceData.Scenarios);
    }
}

internal sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> b)
    {
        b.Property(x => x.Title).HasMaxLength(160);
        b.HasOne(x => x.Scenario).WithMany().HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ReleaseConfiguration : IEntityTypeConfiguration<Release>
{
    public void Configure(EntityTypeBuilder<Release> b)
    {
        b.ToTable("client_releases");
        b.KeyColumn("release_id");
        b.Property(x => x.ReleasedAt).HasColumnName("published_at");
        b.Property(x => x.Status).HasMaxLength(16);
        b.Property(x => x.Version).HasMaxLength(32);
        b.Property(x => x.FileName).HasMaxLength(160);
        b.Property(x => x.DownloadUrl).HasMaxLength(512);
        b.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength();
        b.Property(x => x.Platform).HasMaxLength(32);
        b.HasIndex(x => new { x.App, x.Version }).IsUnique();
        b.HasIndex(x => new { x.App, x.ReleasedAt });
    }
}
