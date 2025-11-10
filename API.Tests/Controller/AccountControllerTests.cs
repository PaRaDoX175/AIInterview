using System.Security.Cryptography;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace API.Tests.Controller;

public class AccountControllerTests
{
    private readonly AccountController _sut;
    private readonly Mock<UserManager<AppUser>> _userManager = MockUserManager();
    private readonly Mock<SignInManager<AppUser>> _signInManager = MockSignInManager();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<ICookieService> _cookieService = new();
    private readonly RegisterDto _registerDto;
    
    public AccountControllerTests()
    {
        _registerDto = new RegisterDto
        {
            DisplayName = "TestName",
            Email = "test@test.com",
            Password = "test",
        };
        
        _sut = new AccountController(
            _userManager.Object,
            _signInManager.Object,
            _tokenService.Object,
            _refreshTokenRepository.Object,
            _cookieService.Object);
    }

    [Fact]
    public async Task AccountController_Register_ReturnUserDto()
    {
        _userManager.Setup(x => x.FindByEmailAsync(_registerDto.Email)).ReturnsAsync(() => null);
        
        _userManager.Setup(x => x.CreateAsync(
            It.Is<AppUser>(u =>
                u.DisplayName == _registerDto.DisplayName 
                && u.Email == _registerDto.Email 
                && u.UserName == _registerDto.DisplayName), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        
        _tokenService.Setup(x => x.GenerateRefreshToken())
            .Returns(Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)));
        
        _tokenService.Setup(x => x.GenerateAccessToken(It.IsAny<AppUser>())).Returns("access_token");
        
        _refreshTokenRepository.Setup(x => x.AddToken(It.IsAny<RefreshToken>())).Returns(Task.CompletedTask);
        _cookieService.Setup(x => x.AddTokenToHttpOnly(It.IsAny<string>())).Verifiable();
        
        var result = await _sut.Register(_registerDto);
        
        result.Should().NotBeNull();
        var okResult = Assert.IsType<ActionResult<UserDto>>(result);
        var userDto = Assert.IsType<UserDto>(okResult.Value);
        
        userDto.DisplayName.Should().Be(_registerDto.DisplayName);
        userDto.Email.Should().Be(_registerDto.Email);
        userDto.AccessToken.Should().Be("access_token");

        _cookieService.Verify(x => x.AddTokenToHttpOnly(It.IsAny<string>()), Times.Once);
        _refreshTokenRepository.Verify(x => x.AddToken(It.IsAny<RefreshToken>()), Times.Once);
        _userManager.Verify(x => x.CreateAsync(It.Is<AppUser>(u =>
                u.Email == _registerDto.Email &&
                u.DisplayName == _registerDto.DisplayName &&
                u.UserName == _registerDto.DisplayName),
            _registerDto.Password), Times.Once);
    }

    [Fact]
    public async Task Register_EmailAlreadyExist_ReturnBadRequest()
    {
        var user = new AppUser
        {
            DisplayName = _registerDto.DisplayName,
            Email = _registerDto.Email,
            UserName = _registerDto.DisplayName,
        };
        _userManager.Setup(x => x.FindByEmailAsync(_registerDto.Email)).ReturnsAsync(user);
        
        var result = await _sut.Register(_registerDto);
        
        result.Should().NotBeNull();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();

        var value = badRequestResult.Value as string;
        value.Should().BeEquivalentTo("Есть такой email!");
    }

    [Fact]
    public async Task Register_CreateUserFailed_ReturnBadRequest()
    {
        _userManager.Setup(x => x.FindByEmailAsync(_registerDto.Email)).ReturnsAsync(() => null);
        _userManager.Setup(x => x.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed());
        
        var result = await _sut.Register(_registerDto);
        result.Should().NotBeNull();
        
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        var value = badRequestResult.Value as string;

        value.Should().BeEquivalentTo("Че то не получилось");
    }

    [Fact]
    public async Task Login_ValidData_ReturnUserDto()
    {
        var loginDto = GetLoginDto();
        var user = GetUser("TestName", loginDto.Email);
        _userManager.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
        
        _signInManager.Setup(x => x.CheckPasswordSignInAsync(
            It.IsAny<AppUser>(), It.IsAny<string>(), false))
            .ReturnsAsync(SignInResult.Success);
        
        _tokenService.Setup(x => x.GenerateRefreshToken()).Returns(Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)));
        _tokenService.Setup(x => x.GenerateAccessToken(It.IsAny<AppUser>())).Returns("access_token");
        _refreshTokenRepository.Setup(x => x.AddToken(It.IsAny<RefreshToken>())).Returns(Task.CompletedTask);
        _cookieService.Setup(x => x.AddTokenToHttpOnly(It.IsAny<string>())).Verifiable();
        
        var result = await _sut.Login(loginDto);
        result.Should().NotBeNull();
        _cookieService.Verify(x => x.AddTokenToHttpOnly(It.IsAny<string>()), Times.Once);
        _refreshTokenRepository.Verify(x => x.AddToken(It.IsAny<RefreshToken>()), Times.Once);
        
        var okResult = Assert.IsType<ActionResult<UserDto>>(result);
        var userDto = Assert.IsType<UserDto>(okResult.Value);
        
        userDto.DisplayName.Should().Be(user.DisplayName);
        userDto.Email.Should().Be(user.Email);
        userDto.AccessToken.Should().Be("access_token");
    }

    private LoginDto GetLoginDto()
    {
        return new LoginDto
        {
            Email = "test@test.com",
            Password = "test"
        };
    }

    private AppUser GetUser(string displayName = "TestName", string email = "test@test.com")
    {
        return new AppUser
        {
            DisplayName = displayName,
            Email = email,
            UserName = displayName,
        };
    }
    
    private static Mock<UserManager<AppUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<AppUser>>();
        return new Mock<UserManager<AppUser>>(store.Object, null, null, null, null, null, null, null, null);
    }

    private static Mock<SignInManager<AppUser>> MockSignInManager()
    {
        var userManager = MockUserManager();
        return new Mock<SignInManager<AppUser>>(userManager.Object, new Mock<IHttpContextAccessor>().Object, new Mock<IUserClaimsPrincipalFactory<AppUser>>().Object, null, null, null, null);
    }
}