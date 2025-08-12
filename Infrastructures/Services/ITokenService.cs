using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Saga.DomainShared.Constants;
using Saga.Persistence.Context;
using Saga.Persistence.Models;
using Saga.WebApi.Infrastructures.Models;
using SidoAgung.Common.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Saga.WebApi.Infrastructures.Services;

public interface ITokenService
{
    Task<string> BuildToken(UserInformation user);
    Task<(bool, string?)> ValidateToken(string token);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly JwtConfig _jwtConfig;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IDataContext _context;

    public TokenService(
        IConfiguration configuration,
        IOptions<JwtConfig> option,
        UserManager<ApplicationUser> userManager,
        IDataContext context)
    {
        _configuration = configuration;
        _jwtConfig = option.Value;
        _userManager = userManager;
        _context = context;
    }

    public async Task<string> BuildToken(UserInformation user)
    {
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtConfig.Key);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(SessionLogin.UserId, user.UserId.ToString())
                //new Claim(ClaimTypes.NameIdentifier, user.UserId),
                //new Claim(ClaimTypes.Role, user.Role.ToString()),
                // Add more claims as needed
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _jwtConfig.Issuer,
            Audience = _jwtConfig.Audience
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return await Task.FromResult(tokenHandler.WriteToken(token));
        
        //var identity = await _userManager.FindByIdAsync(user.UserId.ToString());
        //var claims = await _userManager.GetClaimsAsync(identity);

        //claims.Add(new Claim(SessionLogin.UserId, user.UserId.ToString()));
        //claims.Add(new Claim(JwtRegisteredClaimNames.Sub, _jwtConfig.Subject));
        //claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
        //claims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()));

        //var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Key));
        //var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
        //var tokenDescriptor = new JwtSecurityToken(
        //    _jwtConfig.Issuer,
        //    _jwtConfig.Audience,
        //    claims,
        //    expires: DateTime.Now.AddMinutes(_jwtConfig.ExpireMinutes),
        //    signingCredentials: credentials
        //);
        //return await Task.FromResult(new JwtSecurityTokenHandler().WriteToken(tokenDescriptor));
    }

    public async Task<(bool, string)> ValidateToken(string token)
    {
        var secret = Encoding.UTF8.GetBytes(_jwtConfig.Key);
        var securityKey = new SymmetricSecurityKey(secret);
        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            tokenHandler.ValidateToken(token,
                new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _jwtConfig.Issuer,
                    ValidAudience = _jwtConfig.Audience,
                    IssuerSigningKey = securityKey,
                }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            //var userId = (jwtToken.Claims.First(x => x.Type == SessionLogin.UserId).Value).ToString();
            var userId = (jwtToken.Claims.First(x => x.Type == SessionLogin.UserId).Value).ToString();
            
            var result = (true, userId);
            return await Task.FromResult<(bool, string)>(result);
        }
        catch
        {
            return await Task.FromResult<(bool, string)>((false, string.Empty));
        }
    }
}