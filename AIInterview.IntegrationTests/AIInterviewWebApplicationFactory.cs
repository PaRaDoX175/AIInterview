using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace AIInterview.IntegrationTests;

public class AIInterviewWebApplicationFactory : WebApplicationFactory<Program>
{
    private IConfiguration? _configuration;
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, builder) =>
        {
            builder.AddJsonFile("appsettings.development.json", optional: true, reloadOnChange: true);
            _configuration = builder.Build();
        }).ConfigureTestServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
            services.RemoveAll(typeof(DbContextOptions<AppIdentityDbContext>));
            
            services.AddDbContext<AppDbContext>(options => 
                options.UseNpgsql(_configuration.GetConnectionString("DbTestConnection")));
            
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseNpgsql(_configuration.GetConnectionString("IdentityDbTestConnection")));
        });
    }
    
    private static T CreateDbContext<T>(IServiceCollection services) where T : DbContext
    {
        var serviceProvider = services.BuildServiceProvider();
        var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<T>();
        return dbContext;
    }

    // private static string? GetConnectionString()
    // {
    //     var configuration = new ConfigurationBuilder()
    //         .AddUserSecrets<AIInterviewWebApplicationFactory>()
    //         .Build();
    //     
    //     return configuration.GetConnectionString("DefaultConnection");
    // }
}