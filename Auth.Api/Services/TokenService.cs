using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Auth.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
namespace Auth.Api.Services;
public sealed class TokenService(IConfiguration configuration, UserManager<ApplicationUser> users)
{
    public async Task<(string token, DateTime expires, string[] roles)> CreateAsync(ApplicationUser user)
    {
        var roles = (await users.GetRolesAsync(user)).ToArray(); var jwt = configuration.GetSection("Jwt"); var expires = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpirationMinutes", 30));
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Email, user.Email!), new(ClaimTypes.Name, user.Nombre) }; claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var creds = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwt["Key"]!)), SecurityAlgorithms.HmacSha256);
        return (new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: expires, signingCredentials: creds)), expires, roles);
    }
}
