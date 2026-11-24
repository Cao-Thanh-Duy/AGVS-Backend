using AGVS.DAL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AGVS.DAL.Postgres.Configurations;

// Ảnh trang + mục lục giáo trình (tab Tham chiếu giáo trình) — 4 bảng kỹ thuật ngoài ERD v7.0.

internal sealed class ManualEditionConfiguration : IEntityTypeConfiguration<ManualEdition>
{
    public void Configure(EntityTypeBuilder<ManualEdition> b)
    {
        b.ToTable("manual_editions");
        b.Property(x => x.Id).HasColumnName("edition_id");
        b.Property(x => x.Issue).HasMaxLength(8);
        b.Property(x => x.Revision).HasMaxLength(8);
        b.Property(x => x.SourceSha256).HasMaxLength(64);
        b.HasIndex(x => new { x.SyllabusId, x.Issue, x.Revision }).IsUnique();
        b.HasOne(x => x.Syllabus).WithMany().HasForeignKey(x => x.SyllabusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.UploadedBy).WithMany().HasForeignKey(x => x.UploadedById).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(x => x.Pages).WithOne(x => x.Edition).HasForeignKey(x => x.EditionId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Sections).WithOne(x => x.Edition).HasForeignKey(x => x.EditionId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Quotes).WithOne(x => x.Edition).HasForeignKey(x => x.EditionId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ManualPageConfiguration : IEntityTypeConfiguration<ManualPage>
{
    public void Configure(EntityTypeBuilder<ManualPage> b)
    {
        b.ToTable("manual_pages");
        b.Property(x => x.Id).HasColumnName("page_id");
        b.Property(x => x.PageLabel).HasMaxLength(16);
        b.Property(x => x.ImagePath).HasMaxLength(200);
        b.Property(x => x.Sha256).HasMaxLength(64);
        b.Property(x => x.LabelBox).HasColumnType("jsonb");
        b.HasIndex(x => new { x.EditionId, x.PageIndex }).IsUnique();
    }
}

internal sealed class ManualSectionConfiguration : IEntityTypeConfiguration<ManualSection>
{
    public void Configure(EntityTypeBuilder<ManualSection> b)
    {
        b.ToTable("manual_sections");
        b.Property(x => x.Id).HasColumnName("section_id");
        b.Property(x => x.Code).HasMaxLength(32);
        b.Property(x => x.ParentCode).HasMaxLength(32);
        b.Property(x => x.Title).HasMaxLength(300);
        b.Property(x => x.StartPageLabel).HasMaxLength(16);
        b.Property(x => x.TitleBox).HasColumnType("jsonb");
        b.HasIndex(x => new { x.EditionId, x.Code }).IsUnique();
    }
}

internal sealed class ManualQuoteConfiguration : IEntityTypeConfiguration<ManualQuote>
{
    public void Configure(EntityTypeBuilder<ManualQuote> b)
    {
        b.ToTable("manual_quotes");
        b.Property(x => x.Id).HasColumnName("quote_id");
        b.Property(x => x.RefKey).HasMaxLength(100);
        b.Property(x => x.SectionCode).HasMaxLength(32);
        b.Property(x => x.Quote).HasMaxLength(300);
        b.Property(x => x.Boxes).HasColumnType("jsonb").HasDefaultValueSql("'[]'::jsonb");
        b.HasIndex(x => new { x.EditionId, x.RefKey });
    }
}
