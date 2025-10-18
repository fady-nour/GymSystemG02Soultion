using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Repositories.Classes;
using GymSystemG02DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymSystemG02PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();
            #region Dependency injection 
            builder.Services.AddDbContext<GymuUserDbcontext>(Options => {
                //Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                Options.UseSqlServer(builder.Configuration.GetSection("ConectionStrings")["DefaultConnection"]);
 
            });

            #endregion
            builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            builder.Services.AddScoped(typeof(IPlanRepository),typeof(PlanRepository));

           

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
