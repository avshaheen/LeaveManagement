using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LeaveManagement.Web.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace LeaveManagement.Web.Application.Services;

public class JwtService
{
    private readonly string _key;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtService(IConfiguration config)
    {
        _key = config["Jwt:Key"];
        _issuer = config["Jwt:Issuer"];
        _audience = config["Jwt:Audience"];
    }

    public string GenerateToken(Employee emp)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, emp.Email),
            new Claim("role", emp.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_issuer, _audience, claims, expires: DateTime.UtcNow.AddHours(5), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
