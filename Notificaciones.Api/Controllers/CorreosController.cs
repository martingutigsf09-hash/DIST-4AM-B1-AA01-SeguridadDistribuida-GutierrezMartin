using Microsoft.AspNetCore.Mvc;
using Notificaciones.Api.Contracts;
using Notificaciones.Api.Data;
using Notificaciones.Api.Models;
using Notificaciones.Api.Services;
using Notificaciones.Api.Security;
namespace Notificaciones.Api.Controllers;
[ApiController, Route("api/interno/correos"), InternalApiKey]
public sealed class CorreosController(NotificacionesDbContext db, IEmailSender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Enviar(CorreoRequest request, CancellationToken ct)
    {
        var envio = new EnvioCorreo { Destinatario = request.Destinatario, Asunto = request.Asunto }; db.EnviosCorreo.Add(envio); await db.SaveChangesAsync(ct);
        try { await sender.SendAsync(request.Destinatario, request.Asunto, request.Html, ct); envio.Estado = "Enviado"; envio.EnviadoEnUtc = DateTime.UtcNow; }
        catch (Exception ex) { envio.Estado = "Fallido"; envio.Error = ex.Message[..Math.Min(400, ex.Message.Length)]; await db.SaveChangesAsync(ct); return StatusCode(503, new { message = "No fue posible enviar el correo." }); }
        await db.SaveChangesAsync(ct); return Accepted(new { envio.Id, envio.Estado });
    }
}
