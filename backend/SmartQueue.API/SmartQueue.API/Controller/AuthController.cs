using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.DTO.Auth;
using SmartQueue.API.Service;
using SmartQueue.API.Service.Interfaces;

namespace SmartQueue.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authservice) : ControllerBase
    {

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var (AccessToken, RefreshToken, RefreshExpiresAtUtc) = await authservice.Login(request);

            Response.Cookies.Append(
                "refreshToken",
                RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = new DateTimeOffset(RefreshExpiresAtUtc),
                    Path = "/api/Auth"
                }
            );

            Response.Headers.CacheControl = "no-store";

            return Ok(new { token = AccessToken });
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromHeader(Name = "X-CSRF")] string? csrf)
        {
            if (csrf != "1")
            {
                return BadRequest("Missing required request header");
            }

            var refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized("Refresh token missing");
            }

            var (AccessToken, RefreshToken, RefreshExpiresAtUtc) = await authservice.Refresh(refreshToken);

            Response.Cookies.Append(
                "refreshToken",
                RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = new DateTimeOffset(
                        RefreshExpiresAtUtc),
                    Path = "/api/auth"
                }
            );

            Response.Headers.CacheControl = "no-store";

            return Ok(new { token = AccessToken });
        }
    }
}
