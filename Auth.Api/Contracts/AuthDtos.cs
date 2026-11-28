using System.ComponentModel.DataAnnotations;
namespace Auth.Api.Contracts;
public sealed record RegistroRequest([param: Required, StringLength(120)] string Nombre, [param: Required, EmailAddress] string Correo, [param: Required, MinLength(8)] string Contrasena, string Confirmacion);
public sealed record LoginRequest([param: Required, EmailAddress] string Correo, [param: Required] string Contrasena);
public sealed record RecuperarRequest([param: Required, EmailAddress] string Correo);
public sealed record RestablecerRequest([param: Required, EmailAddress] string Correo, [param: Required] string Token, [param: Required, MinLength(8)] string NuevaContrasena);
public sealed record TokenResponse(string AccessToken, DateTime ExpiraEnUtc, string[] Roles);
