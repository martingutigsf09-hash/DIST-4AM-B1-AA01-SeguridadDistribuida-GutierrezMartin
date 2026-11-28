using Microsoft.EntityFrameworkCore;
using Notificaciones.Api.Models;
namespace Notificaciones.Api.Data;
public sealed class NotificacionesDbContext(DbContextOptions<NotificacionesDbContext> options) : DbContext(options)
{
    public DbSet<EnvioCorreo> EnviosCorreo => Set<EnvioCorreo>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<EnvioCorreo>().HasKey(x => x.Id);
        model.Entity<EnvioCorreo>().Property(x => x.Destinatario).HasMaxLength(256).IsRequired();
        model.Entity<EnvioCorreo>().Property(x => x.Asunto).HasMaxLength(200).IsRequired();
        model.Entity<EnvioCorreo>().Property(x => x.Estado).HasMaxLength(30).IsRequired();
    }
}
