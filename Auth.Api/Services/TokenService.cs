using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Auth.Api.Data;
using Auth.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
namespace Auth.Api.Services;
public sealed class TokenService(IConfiguration configuration, UserManager<ApplicationUser> users, AuthDbContext db)
{
    public async Task<(string token, DateTime expires, string[] roles)> CreateAsync(ApplicationUser user)
    {
        var roles = (await users.GetRolesAsync(user)).ToArray(); var jwt = configuration.GetSection("Jwt"); var seconds = jwt.GetValue<int?>("ExpirationSeconds"); var expires = seconds.HasValue ? DateTime.UtcNow.AddSeconds(seconds.Value) : DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpirationMinutes", 30)); var tokenId = Guid.NewGuid().ToString("N");
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Jti, tokenId), new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Email, user.Email!), new(ClaimTypes.Name, user.Nombre) }; claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var creds = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwt["Key"]!)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: expires, signingCredentials: creds));
        db.TokensEmitidos.Add(new TokenEmitido { Id = Guid.NewGuid(), UsuarioId = user.Id, Correo = user.Email!, Identificador = tokenId, HashToken = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))), EmitidoEnUtc = DateTime.UtcNow, ExpiraEnUtc = expires });
        await db.SaveChangesAsync();
        return (token, expires, roles);
    }
}
