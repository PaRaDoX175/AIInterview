using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Tests.ServicesTests;

public class TokenServiceTests
{
    private readonly ITokenService _sut;
    public TokenServiceTests()
    {
        _sut = new TokenService(GetConfiguration());
    }

    [Fact]
    public void GenerateAccessToken_AppUser_ReturnString()
    {
        var user = GetAppUser();
        
        var result = _sut.GenerateAccessToken(user);
        
        result.Should().NotBeNullOrEmpty();

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(result);
        
        token.Claims.Should().Contain(x => x.Type == "nameid" && x.Value == user.Id);
        token.Claims.Should().Contain(x => x.Type == "email" && x.Value == user.Email);
        token.Claims.Should().Contain(x => x.Type == "unique_name" && x.Value == user.DisplayName);
    }
    
    

    private AppUser GetAppUser()
    {
        return new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            DisplayName = "TestUser",
            Email = "test@test.com"
        };
    }

    private static IConfiguration GetConfiguration()
    {
        var kv = new List<KeyValuePair<string, string?>>
        {
            new("Token:Issuer", "localhost"),
            new("Token:Key", "This is me key fo signature. I think it can help me with protection")
        };
        
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(kv).Build();
        return config;
    }
}