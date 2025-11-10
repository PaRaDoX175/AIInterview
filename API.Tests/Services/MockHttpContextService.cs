using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Tests.Services;

public class MockHttpContextService
{
    public static DefaultHttpContext GetHttpContext(List<Claim> claims)
    {
        var claimsIdentity = new ClaimsIdentity(claims);
        var user = new ClaimsPrincipal(claimsIdentity);

        return new DefaultHttpContext
        {
            User = user
        };
    }
}