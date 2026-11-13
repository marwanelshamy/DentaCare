using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentaCare.Web.Data.Configurations;

public class BranchWorkingHourConfiguration : IEntityTypeConfiguration<BranchWorkingHour>
{
    public void Configure(EntityTypeBuilder<BranchWorkingHour> builder)
    {
        // A branch cannot have two rows for the same day
        builder.HasIndex(w => new { w.BranchId, w.DayOfWeek }).IsUnique();

        // Deleting a branch deletes its own working-hour rows too — these rows have no
        // meaning without their branch, unlike DentalServices under a ServiceCategory.
        builder.HasOne(w => w.Branch)
               .WithMany(b => b.WorkingHours)
               .HasForeignKey(w => w.BranchId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}