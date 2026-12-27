namespace SmartQueue.API.Service
{
    using global::SmartQueue.API.Model.Auth;
    using global::SmartQueue.API.Service.Interfaces;
    using Microsoft.IdentityModel.Tokens;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Security.Cryptography;
    using System.Text;

    namespace SmartQueue.API.Service
    {
        public class TokenService(IConfiguration config) : ITokenService
        {
            public string CreateToken(AppUser user, DateTime? sessionExpiry = null)
            {

                var expires = DateTime.UtcNow.AddMinutes(
    config.GetValue<int>("Jwt:ExpireMinutes", 15));

                if (sessionExpiry.HasValue && expires > sessionExpiry.Value)
                {
                    expires = sessionExpiry.Value;
                }

                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub,
                    user.Id.ToString()),

                new Claim(JwtRegisteredClaimNames.Email,
                    user.Email),

                new Claim("role", user.Role.ToString()),

                new Claim(JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

                var key = new SymmetricSecurityKey(
                    Convert.FromBase64String(config["Jwt:Key"]!)
                );

                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                var token = new JwtSecurityToken(
                    issuer: config["Jwt:Issuer"],
                    audience: config["Jwt:Audience"],
                    claims: claims,
                    expires: expires,
                    signingCredentials: credentials
                    );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }

            public string GenerateRefreshToken()
            {
                byte[] randomBytes = RandomNumberGenerator.GetBytes(32);

                return Convert.ToBase64String(randomBytes);
            }

            public string HashRefreshToken(string refreshToken)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(refreshToken);

                byte[] hash = SHA256.HashData(bytes);

                return Convert.ToHexString(hash);
            }
        }
    }
}
