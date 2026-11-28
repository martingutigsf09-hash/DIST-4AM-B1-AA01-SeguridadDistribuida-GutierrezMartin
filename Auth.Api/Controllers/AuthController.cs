using System.Net.Http.Json;
using System.Text;
using System.Security.Claims;
using Auth.Api.Contracts;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
namespace Auth.Api.Controllers;
[ApiController, Route("api/auth")]
public sealed class AuthController(UserManager<ApplicationUser> users, RoleManager<IdentityRole<Guid>> roles, TokenService tokens, IHttpClientFactory clients, ILogger<AuthController> log) : ControllerBase
{
    [HttpGet("google")]
    public IActionResult Google() => Challenge(new AuthenticationProperties { RedirectUri = Url.ActionLink(nameof(CompletarGoogle)) }, "Google");

    [HttpGet("google/completar")]
    public async Task<ActionResult<TokenResponse>> CompletarGoogle(CancellationToken ct)
    {
        var external = await HttpContext.AuthenticateAsync("External");
        if (!external.Succeeded || external.Principal is null) return Unauthorized(new { message = "No se pudo validar la identidad de Google." });
        var email = external.Principal.FindFirstValue(ClaimTypes.Email);
        var subject = external.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var name = external.Principal.FindFirstValue(ClaimTypes.Name) ?? "Usuario Google";
        var emailVerified = external.Principal.FindFirstValue("email_verified");
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject) || string.Equals(emailVerified, "false", StringComparison.OrdinalIgnoreCase)) return BadRequest(new { message = "Google no proporcionó una identidad verificable." });
        var user = await users.FindByLoginAsync("Google", subject);
        if (user is null)
        {
            user = new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true, Nombre = name, Activa = false };
            var create = await users.CreateAsync(user); if (!create.Succeeded) return BadRequest(new { errors = create.Errors.Select(e => e.Description) });
            await users.AddLoginAsync(user, new UserLoginInfo("Google", subject, "Google"));
            if (!await roles.RoleExistsAsync("Cliente")) await roles.CreateAsync(new IdentityRole<Guid>("Cliente")); await users.AddToRoleAsync(user, "Cliente");
            try { var message = new HttpRequestMessage(HttpMethod.Post, "api/perfiles/interno") { Content = JsonContent.Create(new { usuarioId = user.Id, nombre = user.Nombre, correo = user.Email }) }; message.Headers.Add("X-Internal-Key", HttpContext.RequestServices.GetRequiredService<IConfiguration>()["InternalApi:Key"]); var response = await clients.CreateClient("usuarios").SendAsync(message, ct); if (!response.IsSuccessStatusCode) throw new HttpRequestException(); user.Activa = true; await users.UpdateAsync(user); }
            catch (Exception ex) { log.LogWarning(ex, "Perfil Google no creado para {UserId}; la cuenta queda inactiva", user.Id); return StatusCode(503, new { message = "No fue posible completar el registro externo." }); }
        }
        await HttpContext.SignOutAsync("External");
        if (!user.Activa) return Unauthorized(new { message = "La cuenta está deshabilitada." });
        var token = await tokens.CreateAsync(user); return new TokenResponse(token.token, token.expires, token.roles);
    }
    [HttpPost("registro")]
    public async Task<ActionResult> Registro(RegistroRequest request, CancellationToken ct)
    {
        if (request.Contrasena != request.Confirmacion) return BadRequest(new { message = "La confirmación de contraseña no coincide." });
        var user = new ApplicationUser { Id = Guid.NewGuid(), UserName = request.Correo, Email = request.Correo, Nombre = request.Nombre, LockoutEnabled = true };
        var result = await users.CreateAsync(user, request.Contrasena); if (!result.Succeeded) return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        if (!await roles.RoleExistsAsync("Cliente")) await roles.CreateAsync(new IdentityRole<Guid>("Cliente")); await users.AddToRoleAsync(user, "Cliente");
        try { var message = new HttpRequestMessage(HttpMethod.Post, "api/perfiles/interno") { Content = JsonContent.Create(new { usuarioId = user.Id, nombre = user.Nombre, correo = user.Email }) }; message.Headers.Add("X-Internal-Key", HttpContext.RequestServices.GetRequiredService<IConfiguration>()["InternalApi:Key"]); var response = await clients.CreateClient("usuarios").SendAsync(message, ct); if (!response.IsSuccessStatusCode) throw new HttpRequestException(); user.Activa = true; await users.UpdateAsync(user); await EnviarCorreo(user.Email!, "Bienvenido al sistema", $"<p>Bienvenido, {System.Net.WebUtility.HtmlEncode(user.Nombre)}.</p>", ct); }
        catch (Exception ex) { log.LogWarning(ex, "Perfil no creado para {UserId}; la cuenta queda inactiva", user.Id); return StatusCode(503, new { message = "No fue posible completar el registro; inténtalo nuevamente." }); }
        return StatusCode(201, new { message = "Registro completado." });
    }
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    { var user = await users.FindByEmailAsync(request.Correo); if (user is null || !user.Activa || await users.IsLockedOutAsync(user)) return Unauthorized(new { message = "Credenciales inválidas." }); if (!await users.CheckPasswordAsync(user, request.Contrasena)) { await users.AccessFailedAsync(user); return Unauthorized(new { message = "Credenciales inválidas." }); } await users.ResetAccessFailedCountAsync(user); var t = await tokens.CreateAsync(user); return new TokenResponse(t.token, t.expires, t.roles); }
    [HttpPost("recuperar")]
    public async Task<IActionResult> Recuperar(RecuperarRequest request, CancellationToken ct)
    { var user = await users.FindByEmailAsync(request.Correo); if (user is not null) { var rawToken = await users.GeneratePasswordResetTokenAsync(user); var token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken)); var link = $"https://localhost:7072/restablecer.html?correo={Uri.EscapeDataString(user.Email!)}&token={token}"; var html = $"<p>Solicitaste restablecer tu contraseña.</p><p><a href=\"{link}\">Restablecer contraseña</a></p><p>Si no realizaste esta solicitud, ignora este mensaje.</p>"; await EnviarCorreo(user.Email!, "Recuperación de contraseña", html, ct); } return Accepted(new { message = "Si el correo existe, recibirás instrucciones." }); }
    [HttpPost("restablecer")]
    public async Task<IActionResult> Restablecer(RestablecerRequest request)
    { var user = await users.FindByEmailAsync(request.Correo); if (user is null) return BadRequest(new { message = "Solicitud inválida." }); string token; try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token)); } catch (FormatException) { return BadRequest(new { message = "Solicitud inválida o enlace vencido." }); } var result = await users.ResetPasswordAsync(user, token, request.NuevaContrasena); if (result.Succeeded) return NoContent(); var passwordError = result.Errors.FirstOrDefault(x => x.Code.StartsWith("Password", StringComparison.Ordinal)); return BadRequest(new { message = passwordError is null ? "Solicitud inválida o enlace vencido." : passwordError.Description }); }

    private async Task EnviarCorreo(string destinatario, string asunto, string html, CancellationToken ct)
    {
        try { var message = new HttpRequestMessage(HttpMethod.Post, "api/interno/correos") { Content = JsonContent.Create(new { destinatario, asunto, html }) }; message.Headers.Add("X-Internal-Key", HttpContext.RequestServices.GetRequiredService<IConfiguration>()["InternalApi:Key"]); await clients.CreateClient("notificaciones").SendAsync(message, ct); }
        catch (Exception ex) { log.LogWarning(ex, "No se pudo solicitar correo a Notificaciones.Api"); }
    }
}
