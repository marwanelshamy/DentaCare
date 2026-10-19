using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentaCare.Web.Data.Configurations;

public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        builder.Property(s => s.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(s => s.NameAr).HasMaxLength(100).IsRequired();
        builder.Property(s => s.DescriptionEn).HasMaxLength(1000);
        builder.Property(s => s.DescriptionAr).HasMaxLength(1000);
        builder.Property(s => s.Slug).HasMaxLength(120).IsRequired();

        // Slug must be unique among NOT-deleted rows (a deleted row must not block reusing the slug)
        builder.HasIndex(s => s.Slug)
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(s => new { s.IsActive, s.DisplayOrder });
    }
}