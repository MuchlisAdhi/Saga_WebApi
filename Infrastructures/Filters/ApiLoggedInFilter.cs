using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Saga.DomainShared.Constants;
using Saga.Persistence.Context;
using Saga.WebApi.Infrastructures.Services;
using SidoAgung.WebApi.Common.Model;
using System.Net;

namespace Saga.WebApi.Infrastructures.Filters;

public class ApiLoggedInFilter(
    ITokenService _tokenService,
    IDataContext _dbContext
) : IAsyncAuthorizationFilter
{

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context != null)
        {
            try
            {
                var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                if(string.IsNullOrEmpty(token))
                    throw new Exception($"{AppMessageError.TokenNotValid}:10");

                var (valid, userId) = await _tokenService.ValidateToken(token ?? string.Empty);

                if (!valid)
                    throw new Exception($"{AppMessageError.TokenNotValid}:11");

                // find user login log
                var findProfile = _dbContext.UserProfile.FirstOrDefault(x => x.TokenApi == token)
                    ?? throw new Exception($"User's Not Found:12");

                var findEmployee = _dbContext.Employees.FirstOrDefault(x => x.Key == findProfile.EmployeeKey)
                    ?? throw new Exception($"Employee's Not Registered:13");

                context.HttpContext.Session.SetString(SessionLogin.UserId, userId);
                context.HttpContext.Session.SetString(SessionLogin.Email, findEmployee.CorporateEmail);
                context.HttpContext.Session.SetString(SessionLogin.Language, findProfile.Language.ToString());

                //if (findLog.LogoutAt.ToNetral() > DateTime.MinValue.ToNetral() || findLog.NormalLogoutAt < DateTime.Now)
                //    throw new Exception($"{AppMessageError.SessionExpired}:12");
            }
            catch (Exception e)
            {
                var details = new ApiResponse<string>
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    Message = e.Message,//AppConstant.Unauthorized,
                    Data = string.Empty
                };

                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.HttpContext.Response.WriteAsync(JsonConvert.SerializeObject(details));
                await context.HttpContext.Response.CompleteAsync();
            }
        }
    }
}
