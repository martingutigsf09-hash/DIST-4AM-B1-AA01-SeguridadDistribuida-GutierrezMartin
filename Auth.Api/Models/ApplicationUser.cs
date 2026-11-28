using Microsoft.AspNetCore.Identity;
namespace Auth.Api.Models;
public sealed class ApplicationUser : IdentityUser<Guid> { public bool Activa { get; set; } = false; public string Nombre { get; set; } = string.Empty; }
