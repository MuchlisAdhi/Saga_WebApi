using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Saga.DomainShared.Interfaces;
using Saga.WebApi.Infrastructures.Services;
using System.Text;
namespace Saga.WebApi;

public static class ConfigureService
{
    public static IServiceCollection AddConfigureService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddTransient<ICurrentUser, CurrentUserService>();
        services.AddTransient<IRepositoryService, RepositoryService>();

        services.AddTransient<IAuthService, AuthService>();

        services.AddTransient<ITokenService, TokenService>();
        services.AddScoped<Infrastructures.Services.IRazorRendererHelper, RazorRendererHelper>();
        services.AddTransient<Infrastructures.Services.IEmailService, EmailService>();
        services.AddTransient<Infrastructures.Services.IUrlService, UrlService>();

        return services;
    }
}