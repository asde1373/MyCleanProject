using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Maha.Soft.Infrastructure.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Maha.Soft.Infrastructure.Auth;

public static class JwtTokenGenerator
{
    public static string Generate(AppUser user, IConfiguration config)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["Jwt:Key"] ?? string.Empty)
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email??string.Empty)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        try
        {
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
       
    }
}