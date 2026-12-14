using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.KeyColumn("user_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Ignore(x => x.IsActive);
        b.Property(x => x.Status).HasMaxLength(16);
        b.Property(x => x.Role).HasColumnName("role_id").HasConversion(RoleDefinitionConfiguration.IdConverter);
        b.HasOne<RoleDefinition>().WithMany().HasForeignKey(x => x.Role).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Username).HasMaxLength(32);
        // index duy nhất trên lower(username) tạo bằng SQL ở migration UsernameKeepsCase (EF không khai được index biểu thức)
        b.Property(x => x.PasswordHash).HasMaxLength(100);
        b.Property(x => x.FullName).HasMaxLength(100);
        b.Property(x => x.Email).HasMaxLength(256);
    }
}

internal sealed class TrainingClassConfiguration : IEntityTypeConfiguration<TrainingClass>
{
    public void Configure(EntityTypeBuilder<TrainingClass> b)
    {
        b.ToTable("classes");
        b.KeyColumn("class_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasColumnName("class_code").HasMaxLength(6).IsFixedLength();
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Description).HasMaxLength(500);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasOne(x => x.Instructor).WithMany().HasForeignKey(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.CourseId).HasColumnName("course_id").HasDefaultValue(ReferenceData.DefaultCourseId);
        b.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> b)
    {
        b.ToTable("courses");
        b.KeyColumn("course_id");
        b.UseRowVersion(x => x.RowVersion);
        b.Property(x => x.Code).HasMaxLength(16);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.Description).HasMaxLength(500);
        b.Property(x => x.Status).HasMaxLength(16);
        b.HasData(new Course
        {
            Id = ReferenceData.DefaultCourseId,
            Code = ReferenceData.DefaultCourseCode,
            Name = "Khoá chung",
            Description = "Các lớp tạo trước khi có khoá học.",
            Status = CourseStatus.Active,
            CreatedAt = ReferenceData.CourseSeeded,
        });
    }
}

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.Property(x => x.TokenHash).HasMaxLength(64);
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.Property(x => x.ReplacedByHash).HasMaxLength(64);
        b.Property(x => x.Client).HasMaxLength(16);
        b.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.UserId, x.Client });
    }
}

internal sealed class LaunchTicketConfiguration : IEntityTypeConfiguration<LaunchTicket>
{
    public void Configure(EntityTypeBuilder<LaunchTicket> b)
    {
        b.Property(x => x.TicketHash).HasMaxLength(64);
        b.HasIndex(x => x.TicketHash).IsUnique();
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class RoleDefinitionConfiguration : IEntityTypeConfiguration<RoleDefinition>
{
    private static readonly Dictionary<UserRole, Guid> RoleIds = new()
    {
        [UserRole.Admin] = Guid.Parse("0197a000-0000-7000-8000-000000000001"),
        [UserRole.TrainingManager] = Guid.Parse("0197a000-0000-7000-8000-000000000002"),
        [UserRole.Instructor] = Guid.Parse("0197a000-0000-7000-8000-000000000003"),
        [UserRole.Trainee] = Guid.Parse("0197a000-0000-7000-8000-000000000004"),
    };

    /// <summary>Mỗi vai trò có một uuid cố định (roles.role_id); trong C# vẫn dùng enum <see cref="UserRole"/>.</summary>
    internal static readonly Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<UserRole, Guid> IdConverter = new(
        r => RoleIds[r],
        g => RoleIds.First(p => p.Value == g).Key);

    public void Configure(EntityTypeBuilder<RoleDefinition> b)
    {
        b.ToTable("roles");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("role_id").HasConversion(IdConverter);
        b.Property(x => x.Code).HasMaxLength(32);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.Name).HasMaxLength(64);
        b.HasData(
            new RoleDefinition { Id = UserRole.Admin, Code = "ADMIN", Name = "Administrator" },
            new RoleDefinition { Id = UserRole.TrainingManager, Code = "TRAINING_MANAGER", Name = "Training Manager" },
            new RoleDefinition { Id = UserRole.Instructor, Code = "INSTRUCTOR", Name = "Instructor" },
            new RoleDefinition { Id = UserRole.Trainee, Code = "TRAINEE", Name = "Trainee" });
    }
}
