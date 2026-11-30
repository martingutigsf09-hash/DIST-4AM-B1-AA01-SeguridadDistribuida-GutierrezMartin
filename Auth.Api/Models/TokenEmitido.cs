namespace Auth.Api.Models;

public sealed class TokenEmitido
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Identificador { get; set; } = string.Empty;
    public string HashToken { get; set; } = string.Empty;
    public DateTime EmitidoEnUtc { get; set; }
    public DateTime ExpiraEnUtc { get; set; }
    public ApplicationUser Usuario { get; set; } = null!;
}
