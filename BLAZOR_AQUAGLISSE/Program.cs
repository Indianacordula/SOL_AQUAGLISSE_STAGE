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
            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddScoped<CookieService>();
            builder.Services.AddScoped<AccessTokenService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddHttpClient<AuthService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7068");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer()
            });

            builder.Services.AddScoped<APIService>();
            builder.Services.AddHttpClient<APIService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7068");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer()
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

            string[] supportedCultures = ["fr-FR","en-US", "de-CH"];
            var localizationOptions = new RequestLocalizationOptions()
                .SetDefaultCulture(supportedCultures[0])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
