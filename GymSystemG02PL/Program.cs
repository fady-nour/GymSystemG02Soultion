using GymSystemG02BLL;
using GymSystemG02BLL.Services.Classes;
using GymSystemG02BLL.Services.Interfaces;
using GymSystemG02DAL.Data.Contexts;
using GymSystemG02DAL.Data.DataSeed;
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

          
            #region Dependency injection 
            builder.Services.AddDbContext<GymuUserDbcontext>(Options => {
                //Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                Options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
 
            });

            #endregion
            builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            builder.Services.AddScoped(typeof(IPlanRepository),typeof(PlanRepository));
            builder.Services.AddScoped<IUnitWork,UnitOfWork>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfiles()));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IAnalysticsService,AnalysticsService>();
            builder.Services.AddScoped<IPlanServices, PlanService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            var app = builder.Build();
            #region Data Seeddd
            var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymuUserDbcontext>();
            var PendingMigrations = dbcontext.Database.GetPendingMigrations();
            if (PendingMigrations?.Any() ?? false)
                dbcontext.Database.Migrate();
            GymDbcontextSeeding.seedData(dbcontext);

            #endregion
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
