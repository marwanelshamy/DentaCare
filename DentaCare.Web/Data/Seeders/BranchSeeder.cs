using DentaCare.Web.Data;
using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace DentaCare.Web.Data.Seeders;

public static class BranchSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        // Idempotent: لو في أي فرع موجود (حتى المحذوف soft) ما نزرعش تاني
        if (await context.Branches.IgnoreQueryFilters().AnyAsync())
            return;

        var branch = new Branch
        {
            NameEn = "Main Branch",
            NameAr = "الفرع الرئيسي",
            AddressEn = "Cairo, Egypt",
            AddressAr = "القاهرة، مصر",
            Phone = "+20 2 0000 0000",
            WhatsAppE164 = "+201000000000",
            DisplayOrder = 1,
            IsActive = true
        };

        // 7 أيام: السبت → الخميس 10 صباحاً - 9 مساءً، والجمعة إجازة
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var isFriday = day == DayOfWeek.Friday;

            branch.WorkingHours.Add(new BranchWorkingHour
            {
                DayOfWeek = day,
                IsClosed = isFriday,
                OpenTime = isFriday ? null : new TimeOnly(10, 0),
                CloseTime = isFriday ? null : new TimeOnly(21, 0)
            });
        }

        context.Branches.Add(branch);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded default branch with {Count} working-hour rows.", branch.WorkingHours.Count);
    }
}