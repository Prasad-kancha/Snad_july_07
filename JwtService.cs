using EmployeeAuthSystem.API.DTOs;
using EmployeeAuthSystem.API.Helpers;
using EmployeeAuthSystem.API.Models;
using EmployeeAuthSystem.API.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeAuthSystem.API.Services
{
    public class JwtService: IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        //private readonly JwtSettings jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtOptions) {
            _jwtSettings = jwtOptions.Value;
        }

        public LoginResponseDto GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,user.Role)
            };

            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var credentials=new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: credentials);

            var tokenHandler = new JwtSecurityTokenHandler();

            return new LoginResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                Expiration = token.ValidTo
            };
            //throw new NotImplementedException();
        }
    }
}
