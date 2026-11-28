using System.ComponentModel.DataAnnotations;
namespace Auth.Api.Contracts;
public sealed record CambiarRolRequest([param: Required] string Rol);
public sealed record CambiarEstadoRequest(bool Activa);
public sealed record UsuarioAdminResponse(Guid Id, string Nombre, string Correo, bool Activa, string[] Roles);
