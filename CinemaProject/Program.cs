

using CinemaProject.Data;
using CinemaProject.Models;
using CinemaProject.Repositories;
using CinemaProject.Repositories.IRepository;
using CinemaProject.Utitlies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           
            builder.Services.AddControllersWithViews();

       
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=.;Initial Catalog=CinemaDB;Integrated Security=True;Trust Server Certificate=True";

            builder.Services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(connectionString));

       
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<ApplicationDBContext>()
            .AddDefaultTokenProviders();

           
            builder.Services.AddSingleton<IEmailSender, EmailSender>();

         
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

         
            builder.Services.AddAuthentication()
                .AddGoogle(opt =>
                {
                    var googleAuth = builder.Configuration.GetSection("Authentication:Google");
                    opt.ClientId = googleAuth["ClientId"] ?? "";
                    opt.ClientSecret = googleAuth["ClientSecret"] ?? "";
                    opt.SignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddFacebook(opt =>
                {
                    opt.AppId = builder.Configuration["Authentication:Facebook:AppId"] ?? "";
                    opt.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? "";
                });

            var app = builder.Build();

          
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
                db.Database.Migrate();
            }

           
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

           
            app.MapControllerRoute(
                name: "default",
                pattern: "{area=Admin}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
