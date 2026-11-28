namespace Usuarios.Api.Models;
public sealed class Perfil
{
    public Guid UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime CreadoEnUtc { get; set; } = DateTime.UtcNow;
    public DateTime ActualizadoEnUtc { get; set; } = DateTime.UtcNow;
}
