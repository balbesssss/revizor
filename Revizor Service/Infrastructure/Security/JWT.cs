using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Security;

public class JWT(IConfiguration cfg) : IJwtProvider
{
    public string GenToken(User us)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, us.Id.ToString()),
            new Claim(ClaimTypes.Name, us.GetFullName()),
            new Claim(ClaimTypes.Role, us.Role!.Name),
            new Claim("isActive",us.IsActive.ToString().ToLower(), ClaimValueTypes.Boolean)
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["JWT:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var tokem = new JwtSecurityToken(
            issuer: cfg["JWT:Issuer"],
            audience: cfg["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(tokem);
    }
}
