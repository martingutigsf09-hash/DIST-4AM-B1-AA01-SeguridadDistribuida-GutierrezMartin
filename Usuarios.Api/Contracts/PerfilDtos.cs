using System.ComponentModel.DataAnnotations;
namespace Usuarios.Api.Contracts;
public sealed record CrearPerfilRequest(Guid UsuarioId, [param: Required, StringLength(120)] string Nombre, [param: Required, EmailAddress] string Correo);
public sealed record ActualizarPerfilRequest([param: Required, StringLength(120)] string Nombre);
public sealed record PerfilResponse(Guid UsuarioId, string Nombre, string Correo, DateTime CreadoEnUtc, DateTime ActualizadoEnUtc);
