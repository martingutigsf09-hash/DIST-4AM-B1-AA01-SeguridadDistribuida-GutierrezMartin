using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Usuarios.Api.Contracts;
using Usuarios.Api.Data;
using Usuarios.Api.Models;
using Usuarios.Api.Security;

namespace Usuarios.Api.Controllers;

[ApiController, Route("api/perfiles")]
public sealed class PerfilesController(UsuariosDbContext db) : ControllerBase
{
    [HttpPost("interno"), AllowAnonymous, InternalApiKey]
    public async Task<ActionResult<PerfilResponse>> Crear(CrearPerfilRequest request, CancellationToken ct)
    {
        if (await db.Perfiles.AnyAsync(x => x.UsuarioId == request.UsuarioId || x.Correo == request.Correo, ct))
            return Conflict(new { message = "El perfil ya existe." });
        var perfil = new Perfil { UsuarioId = request.UsuarioId, Nombre = request.Nombre.Trim(), Correo = request.Correo.Trim().ToLowerInvariant() };
        db.Perfiles.Add(perfil); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Mio), new PerfilResponse(perfil.UsuarioId, perfil.Nombre, perfil.Correo, perfil.CreadoEnUtc, perfil.ActualizadoEnUtc));
    }

    [HttpGet("mio"), Authorize]
    public async Task<IActionResult> Mio(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return Unauthorized();
        var p = await db.Perfiles.FindAsync([id], ct); if (p is null) return NotFound();
        return Ok(new { message = "Token válido y no expirado.", perfil = new PerfilResponse(p.UsuarioId, p.Nombre, p.Correo, p.CreadoEnUtc, p.ActualizadoEnUtc) });
    }

    [HttpPut("mio"), Authorize]
    public async Task<IActionResult> Actualizar(ActualizarPerfilRequest request, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return Unauthorized();
        var p = await db.Perfiles.FindAsync([id], ct); if (p is null) return NotFound();
        p.Nombre = request.Nombre.Trim(); p.ActualizadoEnUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); return NoContent();
    }
}
