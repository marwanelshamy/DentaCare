using DentaCare.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Data.Seed;

public static class ServiceCatalogSeeder
{
    private static readonly (string Slug, string En, string Ar)[] Categories =
    {
        ("preventive",   "Preventive Care",     "الوقاية والكشف"),
        ("restorative",  "Restorative",         "الحشوات والترميم"),
        ("endodontics",  "Root Canal",          "علاج الجذور"),
        ("orthodontics", "Orthodontics",        "تقويم الأسنان"),
        ("cosmetic",     "Cosmetic Dentistry",  "تجميل الأسنان"),
        ("surgery",      "Oral Surgery",        "الجراحة والزراعة"),
        ("prosthetics",  "Crowns and Bridges",  "التركيبات"),
        ("pediatric",    "Pediatric Dentistry", "أسنان الأطفال"),
    };

    // (Slug, CategorySlug, English, Arabic, DurationMinutes)
    private static readonly (string Slug, string Category, string En, string Ar, int Minutes)[] Services =
    {
        ("checkup-consultation", "preventive",   "Check-up and Consultation", "كشف واستشارة",         20),
        ("scaling-polishing",    "preventive",   "Scaling and Polishing",     "تنظيف وتلميع الأسنان",  40),
        ("composite-filling",    "restorative",  "Composite Filling",         "حشو تجميلي",            45),
        ("root-canal-treatment", "endodontics",  "Root Canal Treatment",      "علاج عصب الأسنان",      60),
        ("metal-braces",         "orthodontics", "Metal Braces",              "تقويم معدني",           60),
        ("clear-aligners",       "orthodontics", "Clear Aligners",            "تقويم شفاف",            60),
        ("teeth-whitening",      "cosmetic",     "Teeth Whitening",           "تبييض الأسنان",         60),
        ("veneers",              "cosmetic",     "Veneers",                   "فينير",                 90),
        ("tooth-extraction",     "surgery",      "Tooth Extraction",          "خلع سن",                30),
        ("dental-implant",       "surgery",      "Dental Implant",            "زراعة سن",              90),
        ("dental-crown",         "prosthetics",  "Dental Crown",              "تلبيسة (تاج)",          60),
        ("kids-checkup",         "pediatric",    "Children Check-up",         "كشف أطفال",             30),
    };

    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        // IgnoreQueryFilters: a soft-deleted row must NOT be recreated
        var existingCategories = await db.ServiceCategories.IgnoreQueryFilters()
            .ToDictionaryAsync(c => c.Slug, c => c.Id);

        var addedCategories = 0;
        for (var i = 0; i < Categories.Length; i++)
        {
            var (slug, en, ar) = Categories[i];
            if (existingCategories.ContainsKey(slug)) continue;

            db.ServiceCategories.Add(new ServiceCategory
            {
                Slug = slug,
                NameEn = en,
                NameAr = ar,
                DisplayOrder = i + 1,
                IsActive = true
            });
            addedCategories++;
        }

        if (addedCategories > 0)
        {
            await db.SaveChangesAsync();
            existingCategories = await db.ServiceCategories.IgnoreQueryFilters()
                .ToDictionaryAsync(c => c.Slug, c => c.Id);
            logger.LogInformation("Seeded {Count} service categories", addedCategories);
        }

        var existingServices = await db.DentalServices.IgnoreQueryFilters()
            .Select(s => s.Slug).ToListAsync();

        var addedServices = 0;
        for (var i = 0; i < Services.Length; i++)
        {
            var (slug, categorySlug, en, ar, minutes) = Services[i];
            if (existingServices.Contains(slug)) continue;

            // Look the category up by its slug, never by a hard-coded ID (PDF section 30)
            if (!existingCategories.TryGetValue(categorySlug, out var categoryId)) continue;

            db.DentalServices.Add(new DentalService
            {
                Slug = slug,
                CategoryId = categoryId,
                NameEn = en,
                NameAr = ar,
                DurationMinutes = minutes,
                Price = 0,
                ShowPrice = false,       // "Price on consultation" until the admin sets a real price
                IsBookableOnline = true,
                DisplayOrder = i + 1,
                IsActive = true
            });
            addedServices++;
        }

        if (addedServices > 0)
        {
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} services", addedServices);
        }
    }
}