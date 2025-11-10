using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ICookieService _cookieService;

    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository,
        ICookieService cookieService
    )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _cookieService = cookieService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto register)
    {
        if (await _userManager.FindByEmailAsync(register.Email) != null)
        {
            return BadRequest("Есть такой email!"); 
        }

        var user = new AppUser
        {
            DisplayName = register.DisplayName,
            Email = register.Email,
            UserName = register.DisplayName
        };

        var result = await _userManager.CreateAsync(user, register.Password);

        if (!result.Succeeded) return BadRequest("Че то не получилось");

        var token = new RefreshToken
        {
            Token = _tokenService.GenerateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _refreshTokenRepository.AddToken(token);
        _cookieService.AddTokenToHttpOnly(token.Token);

        return new UserDto
        {
            DisplayName = register.DisplayName,
            AccessToken = _tokenService.GenerateAccessToken(user),
            Email = register.Email
        };
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto login)
    {
        var user = await _userManager.FindByEmailAsync(login.Email);
        if (user == null)
        {
            return NotFound("Нету такого email!");
        }

        var checkPassword = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);
        if (!checkPassword.Succeeded)
        {
            return BadRequest("Че то пароль не тот!");
        }

        var token = new RefreshToken
        {
            Token = _tokenService.GenerateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _refreshTokenRepository.AddToken(token);
        _cookieService.AddTokenToHttpOnly(token.Token);

        return new UserDto
        {
            DisplayName = user.DisplayName,
            Email = user.Email,
            AccessToken = _tokenService.GenerateAccessToken(user)
        };
    }

    [Authorize]
    [HttpGet("info")]
    public async Task<ActionResult<AppUser>> GetUserInfo()
    {
        var claims = HttpContext.User;
        var user = await _userManager.FindByEmailAsync(claims.FindFirstValue(ClaimTypes.Email));

        if (user == null) return NotFound("Нет такого юзера!");

        return user;
    }

    [HttpGet("refresh")]
    public async Task<ActionResult<TokenResponseDto>> Refresh()
    {
        var refreshToken = HttpContext.Request.Cookies["refreshToken"];

        var refreshTokenFromDb = await _refreshTokenRepository.FindTokenInDb(refreshToken);

        if (refreshTokenFromDb == null || refreshTokenFromDb.ExpiresAt < DateTime.UtcNow)
        {
            return Unauthorized("Че то истек рефреш токен!");
        }

        await _refreshTokenRepository.MakeTokenRevoke(refreshToken);

        var user = await _userManager.FindByIdAsync(refreshTokenFromDb.UserId);
        if (user == null) return NotFound("Нет такого юзера!");

        var newToken = new RefreshToken
        {
            Token = _tokenService.GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = refreshTokenFromDb.UserId
        };

        await _refreshTokenRepository.AddToken(newToken);
        _cookieService.AddTokenToHttpOnly(newToken.Token);

        return new TokenResponseDto
        {
            AccessToken = _tokenService.GenerateAccessToken(user)
        };
    }

    [HttpGet("logout")]
    public async Task Logout()
    {
        var refreshToken = HttpContext.Request.Cookies["refreshToken"];

        await _refreshTokenRepository.MakeTokenRevoke(refreshToken);
        _cookieService.RemoveTokenFromHttpOnly();
    }
}