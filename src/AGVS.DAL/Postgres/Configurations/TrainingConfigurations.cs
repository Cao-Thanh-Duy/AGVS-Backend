using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

// Danh mục: giáo trình, bản đồ, xe, bộ phận, kịch bản, thời tiết, quy tắc chấm (Physical ERD v7.0).

internal sealed class SyllabusConfiguration : IEntityTypeConfiguration<Syllabus>
{
    public void Configure(EntityTypeBuilder<Syllabus> b)
    {
        b.ToTable("syllabi");
        b.Property(x => x.Id).HasColumnName("syllabus_id");
        b.Property(x => x.Code).HasMaxLength(32);
        // mỗi dòng là một bản giáo trình: cùng mã, khác lần ban hành / sửa đổi (Duy 27/11)
        b.HasIndex(x => new { x.Code, x.Issue, x.Revision }).IsUnique();
        b.Property(x => x.Title).HasMaxLength(200);
        b.Property(x => x.Issue).HasMaxLength(8);
        b.Property(x => x.Revision).HasMaxLength(8);
        b.HasData(ReferenceData.Syllabi);
    }
}

internal sealed class VehicleSyllabusConfiguration : IEntityTypeConfiguration<VehicleSyllabus>
{
    public void Configure(EntityTypeBuilder<VehicleSyllabus> b)
    {
        b.ToTable("vehicle_syllabi");
        b.HasKey(x => new { x.VehicleId, x.SyllabusId });
        b.HasIndex(x => x.SyllabusId);
        b.HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Syllabus).WithMany().HasForeignKey(x => x.SyllabusId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ApronMapConfiguration : IEntityTypeConfiguration<ApronMap>
{
    public void Configure(EntityTypeBuilder<ApronMap> b)
    {
        b.ToTable("maps");
        b.Property(x => x.Id).HasColumnName("map_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Routes).HasColumnType("jsonb");
        b.Property(x => x.Stands).HasColumnType("jsonb");
        b.Property(x => x.StartPoints).HasColumnType("jsonb");
        b.Property(x => x.SpeedZones).HasColumnType("jsonb");
        b.HasData(ReferenceData.Maps);
    }
}

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> b)
    {
        b.Property(x => x.Id).HasColumnName("vehicle_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.ModelSource).HasMaxLength(16);
        b.HasOne(x => x.Type).WithMany().HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CurrentModel).WithMany().HasForeignKey(x => x.CurrentModelId).OnDelete(DeleteBehavior.SetNull);
        b.Property(x => x.Manufacturer).HasMaxLength(100);
        b.Property(x => x.Specifications).HasColumnType("jsonb");
        b.Property(x => x.Overview).HasColumnType("jsonb");
        b.Property(x => x.ModelAssetKey).HasMaxLength(100);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasData(ReferenceData.Vehicles);
    }
}

internal sealed class VehicleComponentConfiguration : IEntityTypeConfiguration<VehicleComponent>
{
    public void Configure(EntityTypeBuilder<VehicleComponent> b)
    {
        b.ToTable("vehicle_components");
        b.Property(x => x.Id).HasColumnName("component_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Zone).HasMaxLength(24);
        b.Property(x => x.Location).HasMaxLength(500);
        b.Property(x => x.HighlightKey).HasMaxLength(100);
        b.Property(x => x.Status).HasMaxLength(16);
        b.Property(x => x.Nodes).HasColumnType("jsonb").HasDefaultValueSql("'[]'::jsonb");
        b.Property(x => x.Rig).HasColumnType("jsonb");
        b.Property(x => x.Anchor).HasColumnType("jsonb");
        b.HasIndex(x => new { x.VehicleId, x.HighlightKey }).IsUnique();
        b.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Vehicle).WithMany(v => v.Components).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ScenarioConfiguration : IEntityTypeConfiguration<Scenario>
{
    public void Configure(EntityTypeBuilder<Scenario> b)
    {
        b.Property(x => x.Id).HasColumnName("scenario_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(150);
        b.Property(x => x.ExerciseGroup).HasMaxLength(24);
        b.Property(x => x.ManualSection).HasMaxLength(32);
        b.Property(x => x.ManualPages).HasMaxLength(32);
        b.Property(x => x.ApronTraffic).HasColumnType("jsonb");
        b.Property(x => x.FaultOptions).HasColumnType("jsonb");
        b.Property(x => x.RuleOptions).HasColumnType("jsonb");
        b.Property(x => x.StateVariants).HasColumnType("jsonb");
        b.Property(x => x.CompletionTolerances).HasColumnType("jsonb");
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasOne(x => x.Vehicle).WithMany(v => v.Scenarios).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Map).WithMany().HasForeignKey(x => x.MapId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Syllabus).WithMany().HasForeignKey(x => x.SyllabusId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(ReferenceData.Scenarios);
    }
}

internal sealed class ScenarioObjectiveConfiguration : IEntityTypeConfiguration<ScenarioObjective>
{
    public void Configure(EntityTypeBuilder<ScenarioObjective> b)
    {
        b.ToTable("scenario_objectives");
        b.Property(x => x.Id).HasColumnName("objective_id");
        b.Property(x => x.ObjectiveType).HasMaxLength(24);
        b.Property(x => x.Parameters).HasColumnType("jsonb");
        b.HasIndex(x => new { x.ScenarioId, x.ObjectiveOrder }).IsUnique();
        b.HasOne(x => x.Scenario).WithMany(s => s.Objectives).HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Cascade);
        b.HasData(ReferenceData.ScenarioObjectives);
    }
}

internal sealed class ScenarioStepConfiguration : IEntityTypeConfiguration<ScenarioStep>
{
    public void Configure(EntityTypeBuilder<ScenarioStep> b)
    {
        b.ToTable("scenario_steps");
        b.Property(x => x.Id).HasColumnName("step_id");
        b.Property(x => x.ManualReference).HasMaxLength(64);
        b.Property(x => x.HighlightKey).HasMaxLength(100);
        b.Property(x => x.CheckKey).HasMaxLength(64);
        b.HasOne(x => x.Objective).WithMany(o => o.Steps).HasForeignKey(x => x.ObjectiveId).OnDelete(DeleteBehavior.Cascade);
        b.HasData(ReferenceData.ScenarioSteps);
    }
}

internal sealed class WeatherPresetConfiguration : IEntityTypeConfiguration<WeatherPreset>
{
    public void Configure(EntityTypeBuilder<WeatherPreset> b)
    {
        b.ToTable("weather_presets", t =>
        {
            t.HasCheckConstraint("ck_weather_presets_visibility", "visibility_m BETWEEN 50 AND 10000");
            t.HasCheckConstraint("ck_weather_presets_friction", "surface_friction BETWEEN 0.30 AND 1.00");
        });
        b.Property(x => x.Id).HasColumnName("preset_id");
        b.Property(x => x.Name).HasMaxLength(60);
        b.HasIndex(x => x.Name).IsUnique();
        b.Property(x => x.Weather).HasMaxLength(8);
        b.Property(x => x.Intensity).HasMaxLength(12);
        b.Property(x => x.SurfaceFriction).HasPrecision(3, 2);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasData(ReferenceData.WeatherPresets);
    }
}

internal sealed class ScoreRuleConfiguration : IEntityTypeConfiguration<ScoreRule>
{
    public void Configure(EntityTypeBuilder<ScoreRule> b)
    {
        b.ToTable("score_rules", t =>
            t.HasCheckConstraint("ck_score_rules_range", "min_value <= default_value AND default_value <= max_value"));
        b.Property(x => x.Id).HasColumnName("score_rule_id");
        b.Property(x => x.RuleKey).HasMaxLength(32);
        b.HasIndex(x => x.RuleKey).IsUnique();
        b.Property(x => x.GroupKey).HasMaxLength(16);
        b.HasData(ReferenceData.ScoreRules);
    }
}

internal sealed class ScoringWeightConfiguration : IEntityTypeConfiguration<ScoringWeight>
{
    public void Configure(EntityTypeBuilder<ScoringWeight> b)
    {
        b.ToTable("scoring_weights", t =>
            t.HasCheckConstraint("ck_scoring_weights_range", "min_value <= value AND value <= max_value"));
        b.Property(x => x.Id).HasColumnName("scoring_weight_id");
        b.Property(x => x.Key).HasMaxLength(16);
        b.HasIndex(x => x.Key).IsUnique();
        b.Property(x => x.Label).HasMaxLength(64);
        b.Property(x => x.Value).HasPrecision(4, 2);
        b.Property(x => x.MinValue).HasPrecision(4, 2);
        b.Property(x => x.MaxValue).HasPrecision(4, 2);
        b.HasData(ReferenceData.ScoringWeights);
    }
}

// Bài tập: exercises, exercise_versions, exercise_stages, evaluation_rules.

internal sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> b)
    {
        b.Property(x => x.Id).HasColumnName("exercise_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(120);
        b.Property(x => x.Purpose).HasMaxLength(8);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        // FK vòng exercises ⇄ exercise_versions: current_version_id cho phép null, không xoá dây chuyền
        b.HasOne(x => x.CurrentVersion).WithMany().HasForeignKey(x => x.CurrentVersionId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ExerciseVersionConfiguration : IEntityTypeConfiguration<ExerciseVersion>
{
    public void Configure(EntityTypeBuilder<ExerciseVersion> b)
    {
        b.ToTable("exercise_versions");
        b.Property(x => x.Id).HasColumnName("version_id");
        b.UseRowVersion(x => x.RowVersion);
        b.HasIndex(x => new { x.ExerciseId, x.VersionNumber }).IsUnique();
        b.Property(x => x.ReviewedById).HasColumnName("reviewed_by");
        b.Property(x => x.RetiredById).HasColumnName("retired_by");
        b.Property(x => x.ReferenceProcedure).HasMaxLength(200);
        b.Property(x => x.TimeOfDay).HasMaxLength(8);
        b.Property(x => x.SpeedLimitKmh).HasPrecision(4, 1);
        b.Property(x => x.GroupWeights).HasColumnType("jsonb").HasDefaultValue("{}");
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasIndex(x => x.Status);
        b.HasOne(x => x.Exercise).WithMany(e => e.Versions).HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.ReviewedBy).WithMany().HasForeignKey(x => x.ReviewedById).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.RetiredBy).WithMany().HasForeignKey(x => x.RetiredById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ExerciseStageConfiguration : IEntityTypeConfiguration<ExerciseStage>
{
    public void Configure(EntityTypeBuilder<ExerciseStage> b)
    {
        b.ToTable("exercise_stages");
        b.Property(x => x.Id).HasColumnName("stage_id");
        b.HasIndex(x => new { x.VersionId, x.StageNumber }).IsUnique();
        b.Property(x => x.StartPointCode).HasMaxLength(32);
        b.Property(x => x.StartCondition).HasColumnType("jsonb");
        b.Property(x => x.RouteCode).HasMaxLength(32);
        b.Property(x => x.EndPointCode).HasMaxLength(32);
        b.Property(x => x.RequiredStepOrders).HasColumnType("smallint[]");
        b.Property(x => x.FaultCode).HasMaxLength(32);
        b.Property(x => x.FaultTrigger).HasColumnType("jsonb");
        b.Property(x => x.WeatherChangeTrigger).HasColumnType("jsonb");
        b.Property(x => x.CompletionConditions).HasColumnType("jsonb");
        b.Property(x => x.Branch).HasMaxLength(48);
        b.Property(x => x.Weight).HasDefaultValue((short)1);
        b.HasOne(x => x.Version).WithMany(v => v.Stages).HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Scenario).WithMany().HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StartWeatherPreset).WithMany().HasForeignKey(x => x.StartWeatherPresetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChangeWeatherPreset).WithMany().HasForeignKey(x => x.ChangeWeatherPresetId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class EvaluationRuleConfiguration : IEntityTypeConfiguration<EvaluationRule>
{
    public void Configure(EntityTypeBuilder<EvaluationRule> b)
    {
        b.ToTable("evaluation_rules", t =>
            t.HasCheckConstraint("ck_evaluation_rules_mistake_score_rule", "kind <> 'Mistake' OR score_rule_id IS NOT NULL"));
        b.Property(x => x.Id).HasColumnName("rule_id");
        b.Property(x => x.Kind).HasMaxLength(12);
        b.Property(x => x.TriggerEvent).HasMaxLength(40);
        b.Property(x => x.DetectionMethod).HasMaxLength(20);
        b.Property(x => x.Parameters).HasColumnType("jsonb");
        b.Property(x => x.Severity).HasMaxLength(8);
        b.Property(x => x.Source).HasMaxLength(64);
        b.HasOne(x => x.Stage).WithMany(s => s.Rules).HasForeignKey(x => x.StageId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.ScoreRule).WithMany().HasForeignKey(x => x.ScoreRuleId).OnDelete(DeleteBehavior.Restrict);
    }
}

// Lớp, giao bài, enrollment.

internal sealed class ClassMemberConfiguration : IEntityTypeConfiguration<ClassMember>
{
    public void Configure(EntityTypeBuilder<ClassMember> b)
    {
        b.ToTable("class_members");
        b.HasKey(x => new { x.ClassId, x.UserId });
        b.Property(x => x.AddedById).HasColumnName("added_by");
        b.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.AddedBy).WithMany().HasForeignKey(x => x.AddedById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ClassExerciseConfiguration : IEntityTypeConfiguration<ClassExercise>
{
    public void Configure(EntityTypeBuilder<ClassExercise> b)
    {
        b.ToTable("class_exercises");
        b.Property(x => x.Id).HasColumnName("class_exercise_id");
        b.HasIndex(x => new { x.ClassId, x.VersionId }).IsUnique();
        b.Property(x => x.AssignedById).HasColumnName("assigned_by");
        b.Property(x => x.Status).HasMaxLength(16);
        b.Property(x => x.ScoringMethod).HasMaxLength(8).HasDefaultValue(ScoringMethod.Best).HasSentinel(ScoringMethod.Best);
        b.Property(x => x.AllowLate).HasDefaultValue(true).HasSentinel(true);
        b.Property(x => x.Weight).HasDefaultValue((short)1).HasSentinel((short)1);
        b.ToTable(t =>
        {
            t.HasCheckConstraint("ck_class_exercises_max_attempts", "max_attempts IS NULL OR max_attempts BETWEEN 1 AND 20");
            t.HasCheckConstraint("ck_class_exercises_weight", "weight BETWEEN 1 AND 10");
        });
        b.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Version).WithMany().HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.AssignedBy).WithMany().HasForeignKey(x => x.AssignedById).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ExerciseEnrollmentConfiguration : IEntityTypeConfiguration<ExerciseEnrollment>
{
    public void Configure(EntityTypeBuilder<ExerciseEnrollment> b)
    {
        b.ToTable("exercise_enrollments");
        b.Property(x => x.Id).HasColumnName("enrollment_id");
        b.HasIndex(x => new { x.UserId, x.VersionId, x.EnrollmentType }).IsUnique();
        b.Property(x => x.EnrollmentType).HasMaxLength(12);
        b.Property(x => x.Status).HasMaxLength(12);
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Version).WithMany().HasForeignKey(x => x.VersionId).OnDelete(DeleteBehavior.Restrict);
    }
}

// Phiên tập: training_sessions, session_telemetry, session_stages, session_step_progress, violation_events.

internal sealed class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> b)
    {
        b.ToTable("training_sessions");
        b.HasKey(x => x.Id);
        // sessionId do client sinh (BR-18a) → không để CSDL tự sinh
        b.Property(x => x.Id).HasColumnName("session_id").ValueGeneratedNever();
        b.Property(x => x.Mode).HasMaxLength(12);
        b.Property(x => x.TimeOfDay).HasMaxLength(8);
        b.Property(x => x.Outcome).HasMaxLength(12);
        b.Property(x => x.EndReason).HasMaxLength(20);
        b.Property(x => x.ReactionTimeSec).HasPrecision(6, 2);
        b.Property(x => x.ElapsedSec).HasPrecision(8, 2);
        b.Property(x => x.InstructorComment).HasMaxLength(1000);
        b.Property(x => x.ClientVersion).HasMaxLength(32);
        b.HasIndex(x => new { x.EnrollmentId, x.StartedAt });
        b.HasIndex(x => x.StartedAt);
        // Học viên đang tập (BR-41): chỉ index các phiên IN_PROGRESS
        b.HasIndex(x => x.Outcome).HasFilter("outcome = 'InProgress'").HasDatabaseName("ix_training_sessions_in_progress");
        b.HasOne(x => x.Enrollment).WithMany(e => e.Sessions).HasForeignKey(x => x.EnrollmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.WeatherPreset).WithMany().HasForeignKey(x => x.WeatherPresetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CommentedBy).WithMany().HasForeignKey(x => x.CommentedById).OnDelete(DeleteBehavior.SetNull);
        b.HasOne(x => x.ClassExercise).WithMany().HasForeignKey(x => x.ClassExerciseId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SessionTelemetryConfiguration : IEntityTypeConfiguration<SessionTelemetry>
{
    public void Configure(EntityTypeBuilder<SessionTelemetry> b)
    {
        b.ToTable("session_telemetry");
        // Gửi lại cùng (session, sequence) thì bỏ qua → không nhân đôi (NFR-11)
        b.HasKey(x => new { x.SessionId, x.Sequence });
        b.Property(x => x.Samples).HasColumnType("jsonb");
        b.HasOne(x => x.Session).WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SessionStageConfiguration : IEntityTypeConfiguration<SessionStage>
{
    public void Configure(EntityTypeBuilder<SessionStage> b)
    {
        b.ToTable("session_stages");
        b.Property(x => x.Id).HasColumnName("session_stage_id");
        b.HasIndex(x => new { x.SessionId, x.StageNumber }).IsUnique();
        b.Property(x => x.FaultInjected).HasMaxLength(32);
        b.Property(x => x.FaultTriggeredAtSec).HasPrecision(8, 2);
        b.Property(x => x.StartedAtSec).HasPrecision(8, 2);
        b.Property(x => x.DurationSec).HasPrecision(8, 2);
        b.Property(x => x.WeatherChangedAtSec).HasPrecision(8, 2);
        b.Property(x => x.Outcome).HasMaxLength(8);
        b.Property(x => x.Entry).HasMaxLength(16);
        b.HasOne(x => x.Session).WithMany(s => s.Stages).HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Scenario).WithMany().HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.WeatherPreset).WithMany().HasForeignKey(x => x.WeatherPresetId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SessionStepProgressConfiguration : IEntityTypeConfiguration<SessionStepProgress>
{
    public void Configure(EntityTypeBuilder<SessionStepProgress> b)
    {
        b.ToTable("session_step_progress");
        b.Property(x => x.Id).HasColumnName("progress_id");
        b.HasIndex(x => new { x.SessionStageId, x.StepId }).IsUnique();
        b.Property(x => x.State).HasMaxLength(20);
        b.Property(x => x.PerformedAtSec).HasPrecision(8, 2);
        b.HasOne(x => x.SessionStage).WithMany(s => s.Steps).HasForeignKey(x => x.SessionStageId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Step).WithMany().HasForeignKey(x => x.StepId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ViolationEventConfiguration : IEntityTypeConfiguration<ViolationEvent>
{
    public void Configure(EntityTypeBuilder<ViolationEvent> b)
    {
        b.ToTable("violation_events");
        b.Property(x => x.Id).HasColumnName("violation_id");
        b.Property(x => x.AtSec).HasPrecision(8, 2);
        b.Property(x => x.X).HasPrecision(9, 2);
        b.Property(x => x.Z).HasPrecision(9, 2);
        b.Property(x => x.MistakeType).HasMaxLength(32);
        b.Property(x => x.Severity).HasMaxLength(8);
        b.Property(x => x.Detail).HasColumnType("jsonb");
        b.HasOne(x => x.SessionStage).WithMany(s => s.Violations).HasForeignKey(x => x.SessionStageId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Rule).WithMany().HasForeignKey(x => x.RuleId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("audit_logs");
        b.Property(x => x.Id).HasColumnName("audit_log_id");
        b.Property(x => x.Role).HasMaxLength(32);
        b.Property(x => x.Action).HasMaxLength(40);
        b.Property(x => x.TargetType).HasMaxLength(40);
        b.Property(x => x.TargetId).HasMaxLength(64);
        b.Property(x => x.Detail).HasColumnType("jsonb");
        b.HasIndex(x => new { x.OccurredAt, x.UserId, x.Action });
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ReleaseConfiguration : IEntityTypeConfiguration<Release>
{
    public void Configure(EntityTypeBuilder<Release> b)
    {
        b.ToTable("client_releases");
        b.KeyColumn("release_id");
        b.Property(x => x.ReleasedAt).HasColumnName("published_at");
        b.Property(x => x.DeletedAt).HasColumnName("deleted_at");
        b.Property(x => x.PurgedAt).HasColumnName("purged_at");
        b.Property(x => x.Status).HasMaxLength(16);
        b.Property(x => x.App).HasMaxLength(16);
        b.Property(x => x.Version).HasMaxLength(32);
        b.Property(x => x.FileName).HasMaxLength(200);
        b.Property(x => x.DownloadUrl).HasColumnType("text");
        b.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength();
        b.Property(x => x.Platform).HasMaxLength(32);
        // release_notes là text theo ERD; trong code vẫn là danh sách ý (mỗi ý một dòng)
        b.Property(x => x.Notes).HasColumnName("release_notes").HasColumnType("text")
            .HasConversion(
                v => string.Join('\n', v),
                v => string.IsNullOrEmpty(v) ? new List<string>() : v.Split('\n', StringSplitOptions.None).ToList(),
                new ValueComparer<List<string>>((a, c) => a!.SequenceEqual(c!), v => v.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())), v => v.ToList()));
        b.Property(x => x.PublishedById).HasColumnName("published_by");
        b.HasOne(x => x.PublishedBy).WithMany().HasForeignKey(x => x.PublishedById).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.App, x.Version }).IsUnique();
        b.HasIndex(x => new { x.App, x.ReleasedAt });
    }
}
