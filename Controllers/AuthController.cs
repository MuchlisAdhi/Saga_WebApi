using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Saga.Domain.Dtos.WebApi;
using Saga.WebApi.Infrastructures.Services;
using Saga.DomainShared.Constants;
using System.ComponentModel.DataAnnotations;
using Saga.WebApi.Infrastructures.Attributes;
using SidoAgung.WebApi.Common.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net;

[Route("wongnormal/[controller]/[action]")]
[ApiController]
public class AuthController(IAuthService _authService, ITokenService _tokenService) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    { 
        try
        {
            var loginResult = await _authService.LoginAsync(dto, HttpContext.RequestAborted);
            if (!loginResult.Succeeded)
                return BadRequest(loginResult.Errors);

            return Ok(new
            {
                userid = loginResult.Value.UserId,
                employeeKey = loginResult.Value.EmployeeKey,
                token = loginResult.Value.TokenApi
            });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest("Data yang dikirim tidak valid.");

        try
        {
            var token = Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "");
            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token tidak ditemukan!");

            var (Valid, UserId) = await _tokenService.ValidateToken(token);
            if (!Valid)
                return Unauthorized("Token tidak valid!");

            var changeResult = await _authService.ChangePasswordAsync(dto, UserId, HttpContext.RequestAborted);
            if (!changeResult.Succeeded)
            {
                var errors = string.Join(", ", changeResult.Errors); 
                return BadRequest(new ApiResponse<string>
                {
                    Message = $"Gagal mengubah password: {errors}",
                    StatusCode = HttpStatusCode.BadRequest
                });
            }

            return Ok(new ApiResponse<string>
            {
                Data = "OK",
                Message = "Password berhasil diubah.",
                StatusCode = HttpStatusCode.OK
            }); 

        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<string>
            {
                Data = null,
                Message = ex.Message,
                StatusCode = HttpStatusCode.InternalServerError
            });

        }
    }



    [ApiLoggedIn]
    [HttpPost]
    public IActionResult Logout()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

        if (string.IsNullOrEmpty(token))
            return BadRequest("Token tidak ditemukan!");

       // _authService.RevokeToken(token);
        return Ok("Logout berhasil, token dibatalkan.");
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPass()
    {
        try
        {
            //var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            //if (string.IsNullOrEmpty(token))
            //    return BadRequest("Token tidak ditemukan!");

            var email = Request.Form["email"].ToString();
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
                throw new Exception(AppMessageError.EmailNotValid);

            var emailValidator = new EmailAddressAttribute();
            if (!emailValidator.IsValid(trimmedEmail))
                throw new Exception(AppMessageError.EmailNotValid);

            var result = await _authService.ForgotPasswordAsync(trimmedEmail, HttpContext.RequestAborted);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Link Pemulihan telah dikirim ke Email anda, Mohon Periksa.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

    } 

    [ApiLoggedIn]
    [HttpGet("check-token")]
    public async Task<IActionResult> CheckToken()
    {
        try
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token))
                throw new Exception("Token tidak ditemukan!");

            (bool Valid, string UserId) result = await _tokenService.ValidateToken(token); 
            if (!result.Valid)
                return Unauthorized(new ApiResponse<string>
                {
                    Data = null,
                    Message = "Token tidak valid!",
                    StatusCode = HttpStatusCode.Unauthorized
                });

            return Ok(new ApiResponse<string>
            {
                Data = "OK",
                Message = "Token masih valid.",
                StatusCode = HttpStatusCode.OK
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>
            {
                Message = $"Gagal Informasi : {ex.Message}",
                StatusCode = HttpStatusCode.BadRequest
            });
        }
    }
}


