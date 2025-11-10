using System.Text;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

        builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("IdentityDbConnection")));

        builder.Services.AddIdentityCore<AppUser>(_ => { }).AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddSignInManager<SignInManager<AppUser>>();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Token:Issuer"],
                ValidateIssuer = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:Key"])),
                ValidateAudience = false
            };
        });

        builder.Services.AddScoped<IInterviewsRepository, InterviewsRepository>();
        builder.Services.AddScoped<IAudioRecognition, VoskRecognition>();
        builder.Services.AddScoped<IAudioService, AudioService>();
        builder.Services.AddScoped<IAudioFormatConverter, AudioFormatConverter>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        builder.Services.AddScoped<ICookieService, CookieService>();

        builder.Services.AddTransient<AddressOpenAI>();
        builder.Services.AddTransient<AddressOpenAIDS>();
        builder.Services.AddTransient<AddressOpenAIPhi>();

        builder.Services.AddSingleton<IOpenAIServiceFactory, OpenAIServiceFactory>();

        builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        builder.Services.AddHttpClient();

        builder.Services.AddCors(opt =>
        {
            opt.AddPolicy("AllowAngular",
                policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().AllowCredentials()
                        .WithOrigins("http://localhost:4200");
                });
        });

        var app = builder.Build();

// Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseCors("AllowAngular");

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}


