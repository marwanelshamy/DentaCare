using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentaCare.Web.Data.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.Property(b => b.NameEn).HasMaxLength(150).IsRequired();
        builder.Property(b => b.NameAr).HasMaxLength(150).IsRequired();
        builder.Property(b => b.AddressEn).HasMaxLength(300).IsRequired();
        builder.Property(b => b.AddressAr).HasMaxLength(300).IsRequired();
        builder.Property(b => b.Phone).HasMaxLength(30).IsRequired();
        builder.Property(b => b.WhatsAppE164).HasMaxLength(20);

        builder.HasIndex(b => new { b.IsActive, b.DisplayOrder });
    }
}