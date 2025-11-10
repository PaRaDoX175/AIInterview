using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace AIInterview.IntegrationTests.Controllers;

[Collection("Integration Tests Collection")]
public class AccountControllerTests
{
    private readonly AIInterviewWebApplicationFactory _application;
    private readonly HttpClient _client;
    private AIInterviewTestsFixture _testsFixture;

    public AccountControllerTests(AIInterviewTestsFixture fixture)
    {
        _testsFixture = fixture;
        _application = fixture.Factory;
        _client = _application.CreateClient();
    }

    [Fact]
    public async Task Register_ValidData_ReturnUserDto()
    {
        // Arrange
        using var scope = _application.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var registerDto = new RegisterDto
        {
            DisplayName = "JohnDoe",
            Email = "john.doe@gmail.com",
            Password = "@Yhjuik13",
        };
        
        // Act
        var result = await _client.PostAsJsonAsync("api/account/register", registerDto);
        
        // Assert
        result.EnsureSuccessStatusCode();
        
        var userInDb = await userManager.FindByEmailAsync(registerDto.Email);
        userInDb.Should().NotBeNull();
        
        var userDto = await result.Content.ReadFromJsonAsync<UserDto>();
        
        userDto.DisplayName.Should().Be(registerDto.DisplayName);
        userDto.Email.Should().Be(registerDto.Email);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(userDto.AccessToken);
        
        token.Claims.Should().Contain(x => x.Type == "email" && x.Value == userDto.Email);
        token.Claims.Should().Contain(x => x.Type == "unique_name" && x.Value == userDto.DisplayName);
        
        result.Headers.Should().ContainKey("Set-Cookie");
    }

    [Fact]
    public async Task Login_ValidData_ReturnUserDto()
    {
        var loginDto = new LoginDto
        {
            Email = "rusik@gmail.com",
            Password = "@Yhjuik13"
        };
        
        var result = await _client.PostAsJsonAsync("api/account/login", loginDto);
        
        result.EnsureSuccessStatusCode();
        
        var user = await result.Content.ReadFromJsonAsync<UserDto>();
        user.Email.Should().Be(loginDto.Email);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(user.AccessToken);
        
        token.Claims.Should().Contain(x => x.Type == "email" && x.Value == user.Email);
        token.Claims.Should().Contain(x => x.Type == "unique_name" && x.Value == user.DisplayName);
        
        result.Headers.Should().ContainKey("Set-Cookie");
    }

    [Fact]
    public async Task Refresh_ReturnTokenResponseDto()
    {
        // Arrange
        var scope = _application.Services.CreateScope();
        var refreshTokenRepo = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
        
        var token = _testsFixture.BaseRefreshToken.Token;
        var user = _testsFixture.BaseUser;
        
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/account/refresh");
        request.Headers.Add("Cookie", $"refreshToken={token}");
        
        // Act
        var result = await _client.SendAsync(request);
        
        // Assert
        result.EnsureSuccessStatusCode();
        var refreshToken = result.Headers.GetValues("Set-Cookie").First();
        var rawToken = refreshToken.Substring(refreshToken.IndexOf('=') + 1);
        rawToken.Should().NotBeNullOrEmpty();
        rawToken.Should().NotBe(token);

        var isTokenRevoke = await refreshTokenRepo.FindTokenInDb(token);
        isTokenRevoke.RevokedAt.Should().NotBeNull();

        var tokenResponse = await result.Content.ReadFromJsonAsync<TokenResponseDto>();

        var handler = new JwtSecurityTokenHandler();
        var accessToken = handler.ReadJwtToken(tokenResponse.AccessToken);

        accessToken.Should().NotBeNull();
        accessToken.Claims.Should().Contain(x => x.Type == "email" && x.Value == user.Email);
        accessToken.Claims.Should().Contain(x => x.Type == "unique_name" && x.Value == user.DisplayName);
    }
}