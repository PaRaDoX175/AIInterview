
using Microsoft.AspNetCore.Http;

public class CookieService : ICookieService
{
    private readonly IHttpContextAccessor _httpContext;

    public CookieService(IHttpContextAccessor httpContext)
    {
        _httpContext = httpContext;
    }

    public void AddTokenToHttpOnly(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };
        
        _httpContext.HttpContext.Response.Cookies.Append("refreshToken", token, cookieOptions);
    }

    public void RemoveTokenFromHttpOnly()
    {
        _httpContext.HttpContext.Response.Cookies.Delete("refreshToken");
    }
}
