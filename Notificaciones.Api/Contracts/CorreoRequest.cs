using System.ComponentModel.DataAnnotations;
namespace Notificaciones.Api.Contracts;
public sealed record CorreoRequest([param: Required, EmailAddress] string Destinatario, [param: Required, StringLength(200)] string Asunto, [param: Required] string Html);
