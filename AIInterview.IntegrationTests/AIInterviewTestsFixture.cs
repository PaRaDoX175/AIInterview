using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AIInterview.IntegrationTests;

public class AIInterviewTestsFixture : IAsyncLifetime
{
    public AIInterviewWebApplicationFactory Factory { get; private set; }
    public AppUser BaseUser { get; private set; }
    public RefreshToken BaseRefreshToken { get; private set; }
    
        
    public async Task InitializeAsync()
    {
        Factory = new AIInterviewWebApplicationFactory();

        using var scope = Factory.Services.CreateScope();
        await CreateEmptyDbContext<AppDbContext>(scope);
        await CreateEmptyDbContext<AppIdentityDbContext>(scope);
        
        var userId = await SeedUserData(scope);
        await SeedRefreshToken(scope, userId);
    }

    private async Task<string> SeedUserData(IServiceScope scope)
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var user = new AppUser
        {
            DisplayName = "Rusik",
            Email = "rusik@gmail.com",
            UserName = "Rusik",
        };
        
        var result = await userManager.CreateAsync(user, "@Yhjuik13");
        
        if (!result.Succeeded)
        {
            throw new Exception("Не удалось создать тестового пользователя: " + 
                                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        
        BaseUser = await userManager.FindByEmailAsync(user.Email);

        return user.Id;
    }
    private async Task SeedRefreshToken(IServiceScope scope, string userId)
    {
        var refTokenRepo = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();

        var refreshToken = new RefreshToken
        {
            Token = tokenService.GenerateRefreshToken(),
            UserId = userId
        };
        
        BaseRefreshToken = refreshToken;
        
        await refTokenRepo.AddToken(refreshToken);
    }
    private static async Task CreateEmptyDbContext<T>(IServiceScope scope) where T : DbContext
    {
        var context = scope.ServiceProvider.GetRequiredService<T>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
    }
}