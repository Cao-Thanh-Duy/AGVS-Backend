using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> b)
    {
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
        b.Property(x => x.Code).HasMaxLength(48);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(128);
        b.HasOne(x => x.Vehicle).WithMany(v => v.Scenarios).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ReferenceData.Scenarios);
    }
}

internal sealed class ScoringParameterConfiguration : IEntityTypeConfiguration<ScoringParameter>
{
    public void Configure(EntityTypeBuilder<ScoringParameter> b)
    {
        b.Property(x => x.Key).HasMaxLength(64);
        b.Property(x => x.Value).HasPrecision(12, 4);
        b.Property(x => x.Unit).HasMaxLength(16);
        b.HasIndex(x => new { x.ScenarioId, x.Key }).IsUnique();
        b.HasOne(x => x.Scenario).WithMany(s => s.ScoringParameters).HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Cascade);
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

internal sealed class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> b)
    {
        b.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Trainee).WithMany().HasForeignKey(x => x.TraineeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.AssignedBy).WithMany().HasForeignKey(x => x.AssignedById).OnDelete(DeleteBehavior.Restrict);
        // Đúng một đích: hoặc lớp, hoặc học viên
        b.ToTable(t => t.HasCheckConstraint("ck_assignments_target", "(class_id IS NULL) <> (trainee_id IS NULL)"));
        b.HasIndex(x => x.DueAt);
    }
}

internal sealed class AttemptConfiguration : IEntityTypeConfiguration<Attempt>
{
    public void Configure(EntityTypeBuilder<Attempt> b)
    {
        b.Property(x => x.Score).HasPrecision(5, 2);
        b.HasOne(x => x.Trainee).WithMany().HasForeignKey(x => x.TraineeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Scenario).WithMany().HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Assignment).WithMany().HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.SetNull);
        b.HasIndex(x => new { x.TraineeId, x.StartedAt });
    }
}

internal sealed class ReleaseConfiguration : IEntityTypeConfiguration<Release>
{
    public void Configure(EntityTypeBuilder<Release> b)
    {
        b.Property(x => x.Version).HasMaxLength(32);
        b.Property(x => x.FileName).HasMaxLength(160);
        b.Property(x => x.DownloadUrl).HasMaxLength(512);
        b.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength();
        b.Property(x => x.Platform).HasMaxLength(32);
        b.HasIndex(x => new { x.App, x.Version }).IsUnique();
        b.HasIndex(x => new { x.App, x.ReleasedAt });
    }
}
