using Microsoft.IdentityModel.Tokens;
using MoviesApp.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;


namespace MoviesApp.Services
{
    public interface ITokenService { string GenerateToken(User user); }
    

    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwt;
        public TokenService(IOptions<JwtSettings> options) => _jwt = options.Value ?? throw new InvalidOperationException("Jwt settings missing");

        public string GenerateToken(User user)
        {
            if (string.IsNullOrEmpty(_jwt.Key)) throw new InvalidOperationException("Jwt:Key is missing");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddHours(12),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}