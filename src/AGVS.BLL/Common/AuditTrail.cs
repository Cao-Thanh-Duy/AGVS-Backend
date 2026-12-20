using System.Text.Json;
using System.Text.Json.Nodes;

using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Common;

/// <summary>
/// Ghi nhật ký kiểm tra (audit_logs, SRS 3.5.5, NFR-23). Dòng audit được thêm vào cùng unit of work với thay đổi
/// nghiệp vụ, nên lưu cùng một giao dịch. Không bao giờ ghi mật khẩu hay token vào Detail (BR-05).
/// </summary>
public interface IAuditTrail
{
    void Record(User actor, string action, string targetType, string? targetId, object? detail = null);
}

public sealed class AuditTrail(IAuditLogRepository audit, TimeProvider clock) : IAuditTrail
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public void Record(User actor, string action, string targetType, string? targetId, object? detail = null) =>
        audit.Add(new AuditLog
        {
            UserId = actor.Id,
            Role = actor.Role.ToString(),
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            Detail = detail is null ? null : AuditScrubber.Scrub(JsonSerializer.SerializeToNode(detail, Json)).ToJsonString(),
            OccurredAt = clock.GetUtcNow(),
        });
}

public static class AuditScrubber
{
    private static readonly string[] Sensitive = ["password", "token", "secret", "hash", "signature"];

    /// <summary>Xoá mọi thuộc tính có tên chứa password / token / secret / hash / signature — lưới an toàn cho BR-05.</summary>
    public static JsonNode Scrub(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject o:
                foreach (var key in o.Select(p => p.Key).Where(k => Sensitive.Any(s => k.Contains(s, StringComparison.OrdinalIgnoreCase))).ToList())
                    o.Remove(key);
                foreach (var child in o.Select(p => p.Value).ToList()) Scrub(child);
                break;
            case JsonArray a:
                foreach (var child in a) Scrub(child);
                break;
        }
        return node ?? JsonValue.Create<string?>(null)!;
    }
}

/// <summary>Mã hành động audit dùng chung (SRS 3.5.5).</summary>
public static class AuditActions
{
    public const string Login = "LOGIN";
    public const string Logout = "LOGOUT";
    public const string PasswordChanged = "PASSWORD_CHANGED";
    public const string UserCreated = "USER_CREATED";
    public const string UserUpdated = "USER_UPDATED";
    public const string UserDeactivated = "USER_DEACTIVATED";
    public const string PasswordReset = "PASSWORD_RESET";
    public const string RoleAssigned = "ROLE_ASSIGNED";
    public const string UsersImported = "USERS_IMPORTED";
    public const string ReleasePublished = "RELEASE_PUBLISHED";
    public const string ReleaseRolledBack = "RELEASE_ROLLED_BACK";
    public const string ReleaseTrashed = "RELEASE_TRASHED";
    public const string ReleaseRestored = "RELEASE_RESTORED";
    public const string ReleasePurged = "RELEASE_PURGED";
    public const string ManualUploaded = "MANUAL_UPLOADED";
    public const string ManualVehiclesSaved = "MANUAL_VEHICLES_SAVED";
    public const string VehicleSaved = "VEHICLE_SAVED";
    public const string VehicleTrashed = "VEHICLE_TRASHED";
    public const string VehicleRestored = "VEHICLE_RESTORED";
    public const string VehiclePurged = "VEHICLE_PURGED";
    public const string ScenarioSaved = "SCENARIO_SAVED";
    public const string PresetSaved = "PRESET_SAVED";
    public const string ScoringRuleChanged = "SCORING_RULE_CHANGED";
    public const string SpeedLimitChanged = "SPEED_LIMIT_CHANGED";
    public const string ExerciseSaved = "EXERCISE_SAVED";
    public const string ExerciseDeleted = "EXERCISE_DELETED";
    public const string ExerciseSubmitted = "EXERCISE_SUBMITTED";
    public const string ExerciseReviewed = "EXERCISE_REVIEWED";
    public const string ExercisePublished = "EXERCISE_PUBLISHED";
    public const string ExerciseWithdrawn = "EXERCISE_WITHDRAWN";
    public const string ExerciseRetired = "EXERCISE_RETIRED";
    public const string ClassSaved = "CLASS_SAVED";
    public const string CourseSaved = "COURSE_SAVED";
    public const string ClassJoined = "CLASS_JOINED";
    public const string ExerciseAssigned = "EXERCISE_ASSIGNED";
    public const string AssignmentCancelled = "ASSIGNMENT_CANCELLED";
    public const string ResultsExported = "RESULTS_EXPORTED";
}
