using Auth.Api.Contracts;
using Auth.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auth.Api.Controllers;

[ApiController, Route("api/admin"), Authorize(Roles = "Administrador")]
public sealed class AdministracionController(UserManager<ApplicationUser> users, RoleManager<IdentityRole<Guid>> roles) : ControllerBase
{
    [HttpGet("usuarios")]
    public async Task<ActionResult<IEnumerable<UsuarioAdminResponse>>> Listar(CancellationToken ct)
    {
        var list = await users.Users.OrderBy(x => x.Email).ToListAsync(ct);
        var result = new List<UsuarioAdminResponse>();
        foreach (var user in list) result.Add(new(user.Id, user.Nombre, user.Email!, user.Activa, (await users.GetRolesAsync(user)).ToArray()));
        return result;
    }

    [HttpPut("usuarios/{id:guid}/rol")]
    public async Task<IActionResult> CambiarRol(Guid id, CambiarRolRequest request)
    {
        if (request.Rol is not ("Cliente" or "Administrador")) return BadRequest(new { message = "Rol no permitido." });
        var user = await users.FindByIdAsync(id.ToString()); if (user is null) return NotFound();
        if (!await roles.RoleExistsAsync(request.Rol)) await roles.CreateAsync(new IdentityRole<Guid>(request.Rol));
        var actuales = await users.GetRolesAsync(user);
        if (actuales.Contains("Administrador") && request.Rol == "Cliente" && await AdministradoresActivos() <= 1) return Conflict(new { message = "No se puede quitar el último administrador activo." });
        await users.RemoveFromRolesAsync(user, actuales); var result = await users.AddToRoleAsync(user, request.Rol);
        return result.Succeeded ? NoContent() : BadRequest(new { errors = result.Errors.Select(x => x.Description) });
    }

    [HttpPut("usuarios/{id:guid}/estado")]
    public async Task<IActionResult> CambiarEstado(Guid id, CambiarEstadoRequest request)
    {
        var user = await users.FindByIdAsync(id.ToString()); if (user is null) return NotFound();
        if (!request.Activa && await users.IsInRoleAsync(user, "Administrador") && await AdministradoresActivos() <= 1) return Conflict(new { message = "No se puede deshabilitar el último administrador activo." });
        user.Activa = request.Activa; var result = await users.UpdateAsync(user);
        return result.Succeeded ? NoContent() : BadRequest(new { errors = result.Errors.Select(x => x.Description) });
    }

    private async Task<int> AdministradoresActivos()
    {
        var admins = await users.GetUsersInRoleAsync("Administrador");
        return admins.Count(x => x.Activa);
    }
}
