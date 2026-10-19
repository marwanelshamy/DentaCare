using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Data.Seed;

public static class SpecializationSeeder
{
    private static readonly (string Slug, string En, string Ar)[] Items =
    {
        ("general-dentistry",          "General Dentistry",              "طب الأسنان العام"),
        ("orthodontics",               "Orthodontics",                   "تقويم الأسنان"),
        ("endodontics",                "Endodontics (Root Canal)",       "علاج الجذور وحشو العصب"),
        ("periodontics",               "Periodontics (Gum Care)",        "أمراض اللثة"),
        ("prosthodontics",             "Prosthodontics",                 "التركيبات والتعويضات"),
        ("oral-maxillofacial-surgery", "Oral and Maxillofacial Surgery", "جراحة الفم والوجه والفكين"),
        ("pediatric-dentistry",        "Pediatric Dentistry",            "أسنان الأطفال"),
        ("cosmetic-dentistry",         "Cosmetic Dentistry",             "تجميل الأسنان"),
        ("dental-implants",            "Dental Implants",                "زراعة الأسنان"),
    };

    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        // IgnoreQueryFilters so a soft-deleted specialization is NOT recreated
        var existing = await db.Specializations
            .IgnoreQueryFilters()
            .Select(s => s.Slug)
            .ToListAsync();

        var added = 0;
        for (var i = 0; i < Items.Length; i++)
        {
            var (slug, en, ar) = Items[i];
            if (existing.Contains(slug)) continue;

            db.Specializations.Add(new Specialization
            {
                Slug = slug,
                NameEn = en,
                NameAr = ar,
                DisplayOrder = i + 1,
                IsActive = true
            });
            added++;
        }

        if (added > 0)
        {
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} specializations", added);
        }
    }
}