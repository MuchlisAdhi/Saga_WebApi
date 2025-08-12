using Microsoft.AspNetCore.Identity;
using Saga.Domain.Dtos.WebApi;
using Saga.Domain.Entities.Systems;
using Saga.Domain.Enums;
using Saga.DomainShared;
using Saga.DomainShared.Constants;
using Saga.DomainShared.Helpers;
using Saga.Persistence.Context;
using Saga.Persistence.Models;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.Common.Models;
using System.ComponentModel.DataAnnotations;

public interface IAuthService
{
    Task<Result<UserProfile>> LoginAsync(LoginDto dto, CancellationToken cancellationToken);
    Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken);
    Task<Result> ChangePasswordAsync(ChangePasswordDto dto, string userId, CancellationToken cancellationToken);
    Task<Result> ForgotPasswordAsync(string email, CancellationToken cancellationToken);
}

public class AuthService(
    IConfiguration _configuration,
    IDataContext _context,
    UserManager<ApplicationUser> _userManager,
    SignInManager<ApplicationUser> _signInManager,
    ITokenService _tokenService,
    IHttpContextAccessor _httpContext
) : IAuthService
{
    
    public async Task<Result<UserProfile>> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var password = Crypt.Encrypt(dto.Yy);
            //var pass = Crypt.Encrypt("Zxcxz@123");
            var findUserProfile = _context.UserProfile
                                    .Where(x => x.Email == dto.Xx && x.IdentityPass == password)
                                    .Where(x => x.IsConfirmed && x.IsActive)
                                    .Where(x => x.UserCategory == Saga.Domain.Enums.UserCategory.EmployeeSelfService)
                                    .FirstOrDefault()
                ?? throw new Exception(AppMessageError.UserNotFound);

            var user = await _userManager.FindByEmailAsync(findUserProfile.Email)
                ?? throw new Exception(AppMessageError.UserNotFound);

            findUserProfile.Employee = _context.Employees.FirstOrDefault(x => x.Key == findUserProfile.EmployeeKey);

            var token = await _tokenService.BuildToken(new UserInformation
            {
                UserId = findUserProfile.UserId.ToString(),
                EmployeeKey = findUserProfile.EmployeeKey
            });

            // ATTEMP
            findUserProfile.TokenApi= token;
            findUserProfile.LastLogin = DateTime.Now;

            _context.UserProfile.Update(findUserProfile);
            await _context.SaveChangesAsync(cancellationToken);
            await _signInManager.SignInAsync(user, true);

            return await Task.FromResult(Result<UserProfile>.Success(findUserProfile));
        }
        catch (Exception ex)
        {
            return await Task.FromResult(Result<UserProfile>.Failure([ex.Message]));
        }
    }

    public async Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var userProfile = _context.UserProfile.FirstOrDefault(f => f.UserId == userId);
            if (userProfile == null)
                throw new Exception(AppMessageError.TokenNotRecognized);

            userProfile.TokenApi = string.Empty;

            _context.UserProfile.Update(userProfile);

            await _context.SaveChangesAsync(cancellationToken);

            return await Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            return await Task.FromResult(Result.Failure([ex.Message]));
        }
    }
    public async Task<Result> ChangePasswordAsync(ChangePasswordDto dto, string userId, CancellationToken cancellationToken)
    {
        try
        {
            Guid userKey = Guid.Parse(userId);
            var findProfile = _context.UserProfile.FirstOrDefault(f => f.UserId == userKey && f.UserCategory == UserCategory.EmployeeSelfService);

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || findProfile == null)
                return await Task.FromResult(Result.Failure(["User's Not Found"]));

            var checkPass = await _userManager.CheckPasswordAsync(user, dto.X1);
            if (!checkPass)
                return await Task.FromResult(Result.Failure(["Old Password's Not Valid"]));

            var result = await _userManager.ChangePasswordAsync(user, dto.X1, dto.X2);
            if (!result.Succeeded)
                return await Task.FromResult(Result.Failure([result.Errors.Select(s => string.Format("{0}: {1}", s.Code, s.Description)).FirstOrDefault()]));

            findProfile.IdentityPass = Crypt.Encrypt(dto.X2);
            _context.UserProfile.Update(findProfile);

            await _context.SaveChangesAsync(cancellationToken);
            //await _auditTrail.WriteAsync(LogMode.Update, ContentOf.ChangePassword, new { Code = findProfile.Email });

            return await Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            return await Task.FromResult(Result.Failure([ex.Message]));
        }
    }

    public async Task<Result> ForgotPasswordAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
                throw new Exception(AppMessageError.EmailNotValid);

            var emailValidator = new EmailAddressAttribute();
            if (!emailValidator.IsValid(trimmedEmail))
                throw new Exception(AppMessageError.EmailNotValid);

            var findUser = _context.UserProfile.FirstOrDefault(f => f.Email == email && f.UserCategory == UserCategory.EmployeeSelfService)
                ?? throw new Exception(AppMessageError.UserNotFound);

            return await Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            return await Task.FromResult(Result.Failure([ex.Message]));
        }
    }
    private void RevokeToken(string token)
    {
        //RevokedTokens.Add(token);
    }

    private bool IsTokenRevoked(string token)
    {
        return false;
        //return RevokedTokens.Contains(token);
    }
}
