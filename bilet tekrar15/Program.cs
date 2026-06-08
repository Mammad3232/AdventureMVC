using bilet_tekrar15.DAL;
using bilet_tekrar15.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace bilet_tekrar15
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer("Server=.\\SQLEXPRESS;Database=Eventtd;Trusted_Connection=True;TrustServerCertificate=True;");
            });
           
            var app = builder.Build();
            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
            app.MapControllerRoute(name: "default",
                pattern:"{Controller=Home}/{Action=Index}"
                );

            app.UseStaticFiles();
            app.Run();
        }
    }
}
