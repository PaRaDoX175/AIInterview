public interface IRefreshTokenRepository
{
    Task AddToken(RefreshToken token);
    Task<RefreshToken> FindTokenInDb(string token);
    Task MakeTokenRevoke(string token);
}