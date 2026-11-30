using Auth.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Auth.Api.Data;
public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<TokenEmitido> TokensEmitidos => Set<TokenEmitido>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<ApplicationUser>().Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        model.Entity<TokenEmitido>(entity =>
        {
            entity.ToTable("TokensEmitidos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Correo).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Identificador).HasMaxLength(64).IsRequired();
            entity.Property(x => x.HashToken).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Correo);
            entity.HasIndex(x => x.Identificador).IsUnique();
            entity.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
