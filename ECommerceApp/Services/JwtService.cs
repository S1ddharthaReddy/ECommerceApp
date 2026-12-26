using ECommerceApp.Configurations;
using ECommerceApp.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ECommerceApp.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateToken(
            int customerId, string email,
            IEnumerable<string> roles 
            )
        {
            var claims = new List<Claim>
            {
                new Claim(
                        ClaimTypes.NameIdentifier, customerId.ToString()
                    ),
                new Claim(
                        ClaimTypes.Email, email
                    )
            };

            foreach (var role in roles)
            {
                claims.Add(
                        new Claim(ClaimTypes.Role, role)
                   );
            }

            var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwtSettings.Key)
                );

            var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

            var token = new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(
                        _jwtSettings.ExpiryInMinutes
                    ),
                    signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);

        }
    }
}
