public interface ICookieService
{
    void AddTokenToHttpOnly(string token);
    void RemoveTokenFromHttpOnly();
}