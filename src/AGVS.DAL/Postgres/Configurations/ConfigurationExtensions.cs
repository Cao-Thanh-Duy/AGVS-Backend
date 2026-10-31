using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

internal static class ConfigurationExtensions
{
    /// <summary>Đặt tên cột khoá chính theo Physical ERD (user_id, class_id…).</summary>
    public static void KeyColumn<T>(this EntityTypeBuilder<T> b, string column) where T : BaseEntity =>
        b.Property(x => x.Id).HasColumnName(column);

    /// <summary>row_version xid của ERD = cột hệ thống xmin của Postgres, dùng làm khoá tương tranh.</summary>
    public static void UseRowVersion<T>(this EntityTypeBuilder<T> b, System.Linq.Expressions.Expression<Func<T, uint>> property)
        where T : class =>
        b.Property(property).HasColumnName("xmin").HasColumnType("xid").ValueGeneratedOnAddOrUpdate().IsConcurrencyToken();
}
