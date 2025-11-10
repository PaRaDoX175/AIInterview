using Microsoft.EntityFrameworkCore;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppIdentityDbContext _dbContext;

    public RefreshTokenRepository(AppIdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddToken(RefreshToken token)
    {
        await _dbContext.RefreshTokens.AddAsync(token);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<RefreshToken?> FindTokenInDb(string token)
    {
        var refreshToken = await _dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token
            && x.ExpiresAt > DateTime.UtcNow
            && (x.RevokedAt == null || x.RevokedAt > DateTime.UtcNow));

        return refreshToken;
    }

    public async Task MakeTokenRevoke(string token)
    {
        var refreshToken = await FindTokenInDb(token);
        if (refreshToken != null)
        {
            refreshToken.RevokedAt = DateTime.UtcNow.AddSeconds(30);
            await _dbContext.SaveChangesAsync();
        }
    }
}
