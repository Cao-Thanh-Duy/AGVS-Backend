using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

// Phương tiện tự thêm trên Portal (contract.54) — các bảng này lệch ERD v7.0 có chủ ý (nhận xét hội đồng 12/12).

internal sealed class VehicleTypeConfiguration : IEntityTypeConfiguration<VehicleType>
{
    public void Configure(EntityTypeBuilder<VehicleType> b)
    {
        b.ToTable("vehicle_types");
        b.Property(x => x.Id).HasColumnName("vehicle_type_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Group).HasColumnName("type_group").HasMaxLength(16);
        b.HasData(ReferenceData.VehicleTypes);
    }
}

internal sealed class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
{
    public void Configure(EntityTypeBuilder<VehicleModel> b)
    {
        b.ToTable("vehicle_models");
        b.Property(x => x.Id).HasColumnName("model_id");
        b.HasIndex(x => new { x.VehicleId, x.Version }).IsUnique();
        b.Property(x => x.FileName).HasMaxLength(255);
        b.Property(x => x.FilePath).HasMaxLength(255);
        b.Property(x => x.Sha256).HasMaxLength(64);
        b.Property(x => x.ThumbnailPath).HasMaxLength(255);
        b.Property(x => x.ThumbnailSha256).HasMaxLength(64);
        b.Property(x => x.Nodes).HasColumnType("jsonb");
        b.Property(x => x.Clips).HasColumnType("jsonb");
        b.Property(x => x.Bounds).HasColumnType("jsonb");
        b.Property(x => x.Warnings).HasColumnType("jsonb");
        b.Property(x => x.Parts).HasColumnType("jsonb").HasDefaultValueSql("'[]'::jsonb");
        b.HasOne(x => x.Vehicle).WithMany(v => v.Models).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.UploadedBy).WithMany().HasForeignKey(x => x.UploadedById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ActionTypeConfiguration : IEntityTypeConfiguration<ActionType>
{
    public void Configure(EntityTypeBuilder<ActionType> b)
    {
        b.ToTable("action_types");
        b.Property(x => x.Id).HasColumnName("action_type_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.ParamSchema).HasColumnType("jsonb");
        b.Property(x => x.MinClientVersion).HasMaxLength(16);
        b.HasData(ReferenceData.ActionTypes);
    }
}

internal sealed class ComponentActionConfiguration : IEntityTypeConfiguration<ComponentAction>
{
    public void Configure(EntityTypeBuilder<ComponentAction> b)
    {
        b.ToTable("component_actions");
        b.Property(x => x.Id).HasColumnName("action_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Title).HasMaxLength(100);
        b.Property(x => x.Source).HasMaxLength(200);
        b.Property(x => x.DataNote).HasMaxLength(500);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasOne(x => x.Component).WithMany(c => c.Actions).HasForeignKey(x => x.ComponentId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ActionStepConfiguration : IEntityTypeConfiguration<ActionStep>
{
    public void Configure(EntityTypeBuilder<ActionStep> b)
    {
        b.ToTable("action_steps");
        b.Property(x => x.Id).HasColumnName("action_step_id");
        b.Property(x => x.Caption).HasMaxLength(500);
        b.Property(x => x.Source).HasMaxLength(200);
        b.Property(x => x.Note).HasMaxLength(500);
        b.Property(x => x.Camera).HasColumnType("jsonb");
        b.Property(x => x.HoldSec).HasPrecision(6, 2);
        b.Property(x => x.MinDurationSec).HasPrecision(6, 2);
        // Lưu hoạt động là thay trọn danh sách bước (xoá cũ, thêm mới trong một lần) nên thứ tự không đặt khoá duy nhất
        b.HasIndex(x => new { x.ActionId, x.StepOrder });
        b.HasOne(x => x.Action).WithMany(a => a.Steps).HasForeignKey(x => x.ActionId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class StepMotionConfiguration : IEntityTypeConfiguration<StepMotion>
{
    public void Configure(EntityTypeBuilder<StepMotion> b)
    {
        b.ToTable("step_motions");
        b.Property(x => x.Id).HasColumnName("motion_id");
        b.Property(x => x.Nodes).HasColumnType("jsonb");
        b.Property(x => x.Params).HasColumnType("jsonb");
        b.Property(x => x.DelaySec).HasPrecision(6, 2);
        b.Property(x => x.DurationSec).HasPrecision(6, 2);
        b.Property(x => x.Role).HasMaxLength(16);
        b.HasOne(x => x.Step).WithMany(s => s.Motions).HasForeignKey(x => x.StepId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.ActionType).WithMany().HasForeignKey(x => x.ActionTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}
