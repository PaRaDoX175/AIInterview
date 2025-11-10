using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace AIInterview.IntegrationTests.Controllers;

[Collection("Integration Tests Collection")]
public class InterviewControllerTests : IClassFixture<AIInterviewWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly AIInterviewWebApplicationFactory _application;
    private readonly AIInterviewTestsFixture _testsFixture;
    
    public InterviewControllerTests(AIInterviewTestsFixture fixture)
    {
        _testsFixture = fixture;
        _application = fixture.Factory;
        _client = _application.CreateClient();
    }

    [Fact]
    public async Task SaveData_ReturnPassedInterviewDto()
    {
        // Arrange
        var loginDto = new LoginDto
        {
            Email = _testsFixture.BaseUser.Email,
            Password = "@Yhjuik13"
        };

        var passedInterview = new PassedInterview
        {
            NameOfProfession = "Name of profession",
            Industry = "Industry",
            CountOfScore = 10,
            CountOfSuccessScore = 3,
            Questions = new List<Question>(),
            Level = "Level",
        };
        
        var userDto = await _client.PostAsJsonAsync("api/account/login", loginDto);
        var accessToken = (await userDto.Content.ReadFromJsonAsync<UserDto>()).AccessToken;
        
        var reqMessage = new HttpRequestMessage(HttpMethod.Post, "/api/interview");
        
        reqMessage.Headers.Add("Authorization", $"Bearer {accessToken}");
        reqMessage.Content = new StringContent(JsonSerializer.Serialize(passedInterview), Encoding.UTF8, "application/json");
        
        // Act
        var result = await _client.SendAsync(reqMessage);
        
        // Assert
        result.EnsureSuccessStatusCode();
        
        var passedInterviewDto = await result.Content.ReadFromJsonAsync<PassedInterviewDto>();
        passedInterviewDto.NameOfProfession.Should().Be(passedInterview.NameOfProfession);
        passedInterviewDto.Level.Should().Be(passedInterview.Level);
        
        using var scope = _application.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var token = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);
        var currentUserId = token.Claims.First(claim => claim.Type == "nameid").Value;
        
        var addedInterview = await dbContext.PassedInterviews.FirstOrDefaultAsync(x => x.Id == passedInterview.Id);
        addedInterview.UserId.Should().Be(currentUserId);
    }
}