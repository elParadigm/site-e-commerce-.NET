using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using site_e_commerce.Data;
using site_e_commerce.Models;

namespace site_e_commerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString)
                    // Les migrations sont appliquées au démarrage : on évite qu'un simple écart
                    // de snapshot (migration écrite à la main) empêche l'application de démarrer.
                    .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Apply the local database migrations automatically during development.
            // This creates the Identity and shop tables before the first request.
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.Migrate();

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                const string demoEmail = "demo@studystore.local";
                const string demoPassword = "DevUser123!";
                await FindOrCreateDevelopmentUserAsync(userManager, demoEmail, demoPassword);

                const string adminRole = "Admin";
                if (!await roleManager.RoleExistsAsync(adminRole))
                {
                    await roleManager.CreateAsync(new IdentityRole(adminRole));
                }

                const string adminEmail = "admin@studystore.local";
                const string adminPassword = "DevAdmin123!";
                var admin = await FindOrCreateDevelopmentUserAsync(userManager, adminEmail, adminPassword, "Administrateur", "StudyStore");
                if (!await userManager.IsInRoleAsync(admin, adminRole))
                {
                    await userManager.AddToRoleAsync(admin, adminRole);
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }

        private static async Task<ApplicationUser> FindOrCreateDevelopmentUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string firstName = "Utilisateur",
            string lastName = "Démo")
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is not null)
            {
                user.EmailConfirmed = true;
                user.LockoutEnd = null;
                user.AccessFailedCount = 0;
                if (string.IsNullOrWhiteSpace(user.FirstName)) user.FirstName = firstName;
                if (string.IsNullOrWhiteSpace(user.LastName)) user.LastName = lastName;
                await userManager.UpdateAsync(user);

                var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await userManager.ResetPasswordAsync(user, resetToken, password);
                if (!resetResult.Succeeded)
                {
                    var errors = string.Join("; ", resetResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not reset the development account password: {errors}");
                }

                return user;
            }

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not create the development account: {errors}");
            }

            return user;
        }
    }
}
