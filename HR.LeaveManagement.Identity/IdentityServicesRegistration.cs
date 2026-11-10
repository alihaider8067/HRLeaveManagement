
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Identity.Data;
using HR.LeaveManagement.Identity.Models;
using HR.LeaveManagement.Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace HR.LeaveManagement.Identity;
public static class IdentityServicesRegistration
    {
        public static IServiceCollection ConfigureIdentityServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
        services.Configure<JwtSettings>(
  configuration.GetSection("JwtSettings"));
            // 2. Identity Configuration
            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is missing.");

        Console.WriteLine(
            $"Identity Connection String: {connectionString ?? "NULL"}");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(
                    typeof(ApplicationDbContext).Assembly.GetName().Name)));
            return services;
        }
    }


