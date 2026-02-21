using API_CLIENT;
using BLAZOR_AQUAGLISSE.Components;
using BLAZOR_AQUAGLISSE.Security;
using BLAZOR_AQUAGLISSE.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net;

namespace BLAZOR_AQUAGLISSE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddLocalization();
            builder.Services.AddControllers();
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddScoped<CookieService>();
            builder.Services.AddScoped<AccessTokenService>();
            builder.Services.AddScoped<AuthService>();

            // ? UN SEUL CookieContainer partagé entre les deux HttpClient
            var cookieContainer = new CookieContainer();

            builder.Services.AddHttpClient<AuthService>(client =>
            {
                var apiUrl = builder.Configuration["ApiSettings:ApiBaseUrl"];
                client.BaseAddress = new Uri(apiUrl);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = cookieContainer  // ? partagé
            });

            builder.Services.AddScoped<APIService>();
            builder.Services.AddHttpClient<APIService>(client =>
            {
                var apiUrl = builder.Configuration["ApiSettings:ApiBaseUrl"];
                client.BaseAddress = new Uri(apiUrl);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = cookieContainer  // ? le même
            });

            builder.Services.AddScoped<ResourceService>();
            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication().AddScheme<CustomOption, JWTAuthentificationHandler>(
                    "JWTAuth", options => { }
                );
            builder.Services.AddScoped<JWTAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider, JWTAuthenticationStateProvider>();
            builder.Services.AddCascadingAuthenticationState();

            var app = builder.Build();

            string[] supportedCultures = ["fr-FR", "en-US", "de-CH"];
            var localizationOptions = new RequestLocalizationOptions()
                .SetDefaultCulture(supportedCultures[0])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.MapStaticAssets();
            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();
            app.UseAntiforgery();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}