
using EventManagement.Interfaces;
using EventManagement.Models;
using EventManagement.Seeders;
using EventManagement.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace EventManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddLogging(logBuilder => logBuilder.AddConsole());


            //Add SQLite
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            //Configure Identity
            builder.Services.AddIdentityCore<AppUser>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddSignInManager();
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                

            });

            builder.Services.AddAuthentication().AddCookie("Identity.Application",options =>
            {
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = context =>
                    {
                        //Throw 401. or redirect to a login view
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }
                };
            });
            //Add seeders
            builder.Services.AddScoped<IDataSeeder<AppUser>, UserSeeder>();



            builder.Services.AddSingleton<TimeProvider>(TimeProvider.System); // Needed for SignInManager


            builder.Services.AddScoped<IEventService, EventService>();












            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            
            var app = builder.Build();


            //Seed database
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                await services.GetRequiredService<IDataSeeder<AppUser>>().Seed();
            }


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                builder.Services.AddLogging(logBuilder =>
                {
                    logBuilder.AddDebug();
                });
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();


        }

      
    }
}
