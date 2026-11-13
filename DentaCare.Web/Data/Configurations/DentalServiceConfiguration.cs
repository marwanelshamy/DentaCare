using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentaCare.Web.Data.Configurations;

public class DentalServiceConfiguration : IEntityTypeConfiguration<DentalService>
{
    public void Configure(EntityTypeBuilder<DentalService> builder)
    {
        builder.Property(s => s.NameEn).HasMaxLength(150).IsRequired();
        builder.Property(s => s.NameAr).HasMaxLength(150).IsRequired();
        builder.Property(s => s.DescriptionEn).HasMaxLength(2000);
        builder.Property(s => s.DescriptionAr).HasMaxLength(2000);
        builder.Property(s => s.Slug).HasMaxLength(170).IsRequired();

        // Money: 18 digits in total, 2 after the decimal point
        builder.Property(s => s.Price).HasPrecision(18, 2);

        // The relationship from the PDF (section 9): Restrict, so a category with services cannot be wiped by accident
        builder.HasOne(s => s.Category)
               .WithMany(c => c.Services)
               .HasForeignKey(s => s.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.Slug)
               .IsUnique()
               .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(s => new { s.CategoryId, s.IsActive, s.DisplayOrder });
    }
}