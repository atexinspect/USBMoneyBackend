using System.Security.Cryptography;
using System.Text;

namespace USBMoneyBackend;

/// <summary>
/// Requires every /tables request to carry the shared key configured in Sync:ApiKey.
/// </summary>
public static class ApiKeyAuthentication
{
    public const string HeaderName = "X-API-Key";

    public static WebApplication UseSyncApiKey(this WebApplication app)
    {
        var apiKey = app.Configuration["Sync:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            if (!app.Environment.IsDevelopment())
                throw new InvalidOperationException(
                    "Sync:ApiKey must be configured outside Development. Set Sync__ApiKey in the App Service settings.");
            app.Logger.LogWarning("Sync:ApiKey is not configured; the sync API is unauthenticated (Development only).");
            return app;
        }

        var expected = Encoding.UTF8.GetBytes(apiKey);
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/tables"))
            {
                var supplied = Encoding.UTF8.GetBytes(context.Request.Headers[HeaderName].ToString());
                if (!CryptographicOperations.FixedTimeEquals(supplied, expected))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }
            }
            await next(context);
        });
        return app;
    }
}
