using GymManagementSystem.Contexts;
using GymManagementSystem.IRepositories;
using GymManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            //Now you don't need to modify (depends on substractions & single resposibility)
            //builder.Services.AddKeyedScoped<IPlanRepository,MockPlanRepository>("Mock");

            builder.Services.AddScoped<IMembershipRepository,MembershipRepository>();
            //AddDbContext >> scoped
            builder.Services.AddDbContext<GymManagementContext>(options =>
            {
                //options Mean optionBuilder
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConntection"]);

                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConntection"));

               //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConntection"]);
            });

            var app = builder.Build();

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
