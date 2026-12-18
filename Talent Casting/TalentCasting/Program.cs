using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using TalentCasting.Core;
using TalentCasting.Services;
using TalentCasting.Services.Interfaces;
using TalentCasting.Shared.Models;

namespace TalentCasting
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var cultureInfo = new CultureInfo("id-ID");
            cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
            cultureInfo.NumberFormat.CurrencyDecimalSeparator = ".";

            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;  

            var builder = WebApplication.CreateBuilder(args);

            // For request localization
            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture("id-ID");
                options.SupportedCultures = new List<CultureInfo> { cultureInfo };
                options.SupportedUICultures = new List<CultureInfo> { cultureInfo };
            });

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //builder.Services.AddDbContext<AppDbContext>(options =>
            //    options.UseSqlServer(builder.Configuration.GetConnectionString("HrisConnection")));

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                });

            builder.Services.AddHttpClient<ApiService>();
            builder.Services.AddScoped<ICompanyService, CompanyService>();

            builder.Services.AddScoped<MenuService>();

            builder.Services.AddControllersWithViews()
                            .AddRazorRuntimeCompilation();

            builder.Services.Configure<SecuritySettings>(
                builder.Configuration.GetSection("Security"));

            builder.Services.AddScoped<ActivityLogService>();
            builder.Services.AddScoped<FileUploadService>();
            builder.Services.AddScoped<IOriginDomainService, OriginDomainService>();

            builder.Services.AddRateLimiter(options =>
            {
                
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("StrictCreateDataPolicy", httpContext =>
                {
                    string identityKey = httpContext.User.Identity?.Name
                                         ?? httpContext.Connection.RemoteIpAddress?.ToString()
                                         ?? "unknown_user";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: identityKey,
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 3,                          
                            Window = TimeSpan.FromDays(1),           
                            QueueLimit = 0                            
                        });
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("TrustedOriginsPolicy", policy =>
                {
                    var allowedOrigins = builder.Configuration.GetSection("Security:AllowedOrigins").Get<string[]>()
                        ?? new[] { "http://localhost:5163" };
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            // ------------------------------------------------------
            // 🔸 Swagger (opsional) - aktifkan jika nanti butuh API doc
            // builder.Services.AddEndpointsApiExplorer();
            // builder.Services.AddSwaggerGen();
            // ------------------------------------------------------

            var app = builder.Build();

            if (app.Configuration.GetValue<bool>("DemoMode"))
            {
                using var scope = app.Services.CreateScope();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    context.Database.Migrate();
                    TalentCasting.Data.DemoDataSeeder.Seed(context);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "DemoMode auto-migration/seeding skipped.");
                }
            }

            app.UseRequestLocalization();

            

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Serve uploaded assets (Assets/Uploads/...) located outside wwwroot
            var assetsPath = Path.Combine(app.Environment.ContentRootPath, "Assets");
            if (!Directory.Exists(assetsPath))
            {
                Directory.CreateDirectory(assetsPath);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(assetsPath),
                RequestPath = "/Assets"
            });

            app.UseRouting();

            app.UseCors("TrustedOriginsPolicy");

            app.Use(async (context, next) =>
            {
                context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.Response.Headers["Pragma"] = "no-cache";
                context.Response.Headers["Expires"] = "0";

                // --- TAMBAHAN SECURITY HEADERS BARU ---

                context.Response.Headers.Append("X-Frame-Options", "DENY");

                context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
          
                context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");

                context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");

                await next();
            });

            app.UseAuthentication();
            app.UseAuthorization();

            // ------------------------------------------------------
            // 🔸 Swagger Middleware (opsional)
            // if (app.Environment.IsDevelopment())
            // {
            //     app.UseSwagger();
            //     app.UseSwaggerUI();
            // }
            // ------------------------------------------------------

            // 🔹 Default routing MVC
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
