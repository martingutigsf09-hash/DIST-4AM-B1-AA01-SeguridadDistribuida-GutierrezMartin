using Microsoft.EntityFrameworkCore;
using Usuarios.Api.Models;

namespace Usuarios.Api.Data;

public sealed class UsuariosDbContext(DbContextOptions<UsuariosDbContext> options) : DbContext(options)
{
    public DbSet<Perfil> Perfiles => Set<Perfil>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Perfil>().HasKey(x => x.UsuarioId);
        model.Entity<Perfil>().Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        model.Entity<Perfil>().Property(x => x.Correo).HasMaxLength(256).IsRequired();
        model.Entity<Perfil>().HasIndex(x => x.Correo).IsUnique();
    }
}
