using DentaCare.Web.Configuration;
using Microsoft.Extensions.Options;

namespace DentaCare.Web.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>Redirects GET requests without a language prefix to the default language.</summary>
    public static IApplicationBuilder UseDefaultCultureRedirect(this IApplicationBuilder app)
    {
        var clinic = app.ApplicationServices.GetRequiredService<IOptions<ClinicOptions>>().Value;

        return app.Use(async (context, next) =>
        {
            var path = context.Request.Path.Value ?? "/";
            var firstSegment = path.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            var hasCulture = firstSegment != null &&
                             clinic.SupportedCultures.Contains(firstSegment, StringComparer.OrdinalIgnoreCase);
            var isFile = Path.HasExtension(path);   // /css/site.css, /favicon.ico
            var isInternal = path.StartsWith("/_"); // /_framework, /_vs
            var isGet = HttpMethods.IsGet(context.Request.Method);

            if (isGet && !hasCulture && !isFile && !isInternal)
            {
                var rest = path == "/" ? "" : path;
                context.Response.Redirect($"/{clinic.DefaultCulture}{rest}{context.Request.QueryString}");
                return;
            }

            await next();
        });
    }
}