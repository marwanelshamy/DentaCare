using System.Globalization;
using DentaCare.Web.Configuration;
using DentaCare.Web.Helpers;
using DentaCare.Web.Services.Implementations;
using DentaCare.Web.Services.Interfaces;
using Microsoft.AspNetCore.Localization;

namespace DentaCare.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISpecializationService, SpecializationService>();
        services.AddScoped<IServiceCategoryService, ServiceCategoryService>();
        services.AddScoped<IDentalServiceService, DentalServiceService>();
        // Each new feature service is registered here.
        return services;
    }

    public static IServiceCollection AddLocalizationConfiguration(
        this IServiceCollection services, IConfiguration config)
    {
        var clinic = config.GetSection(ClinicOptions.SectionName).Get<ClinicOptions>() ?? new ClinicOptions();

        services.AddLocalization(options => options.ResourcesPath = "Resources");

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = clinic.SupportedCultures
                .Select(lang => new CultureInfo(LanguageHelper.ToCultureName(lang)))
                .ToList();

            options.DefaultRequestCulture = new RequestCulture(LanguageHelper.ToCultureName(clinic.DefaultCulture));
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;

            options.RequestCultureProviders.Clear();
            options.RequestCultureProviders.Add(new CustomRequestCultureProvider(context =>
            {
                var lang = context.Request.RouteValues["culture"]?.ToString();
                if (string.IsNullOrWhiteSpace(lang))
                    return Task.FromResult<ProviderCultureResult?>(null);

                return Task.FromResult<ProviderCultureResult?>(
                    new ProviderCultureResult(LanguageHelper.ToCultureName(lang)));
            }));
        });

        return services;
    }
}