
using API_AQUAGLISSE.Infrastructure;
using LIB_AQUAGLISSE;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

namespace API_AQUAGLISSE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddScoped<EmailService>();

            builder.Services.AddSingleton<BDD_AQUAGLISSE>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var cs = config.GetConnectionString("DefaultConnexion");
                return new BDD_AQUAGLISSE(cs);
            });

            builder.Services.AddSingleton<TokenProvider>();
            // 3. Configuration de l’authentification JWT
            // ------------------------------------------------------------

            builder.Services.AddAuthorization();

            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      policy.WithOrigins("https://aquaglisse-ana5bte6g8c7cjfm.francecentral-01.azurewebsites.net") // <- URL de ton Blazor
                                            .AllowAnyHeader()
                                            .AllowAnyMethod()
                                            .AllowCredentials(); // nécessaire si tu passes des cookies ou JWT
                                  });
            });
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    // Exige que les tokens soient transmis uniquement via HTTPS
                    opt.RequireHttpsMetadata = true;

                    // Paramètres de validation du JWT
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        // Clé secrète utilisée pour vérifier la signature du token
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])
                        ),

                        // Vérifie que le token provient bien de l'API
                        ValidIssuer = builder.Configuration["JWT:Issuer"],

                        // Vérifie que le token est destiné au client
                        ValidAudience = builder.Configuration["JWT:Audience"],

                        // Expiration stricte (pas de marge de 5 minutes)
                        ClockSkew = TimeSpan.Zero
                    };
                });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                 app.MapOpenApi();
                 app.MapScalarApiReference();    
            }

            app.UseHttpsRedirection();

            app.UseCors(MyAllowSpecificOrigins);
            app.UseAuthentication();
            app.UseAuthorization();

           
            app.MapControllers();

            app.Run();
        }
    }
}
