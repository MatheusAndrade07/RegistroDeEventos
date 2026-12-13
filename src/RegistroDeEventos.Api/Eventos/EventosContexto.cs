using Microsoft.EntityFrameworkCore;

namespace RegistroDeEventos.Api.Eventos;

public sealed class EventosContexto(DbContextOptions<EventosContexto> opcoes) : DbContext(opcoes)
{
    public DbSet<Evento> Eventos => Set<Evento>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var evento = modelo.Entity<Evento>();
        evento.HasKey(item => item.IdExterno);
        evento.Property(item => item.IdExterno)
            .HasMaxLength(Evento.LimiteId)
            .IsUnicode(false)
            .UseCollation("Latin1_General_100_BIN2");
        evento.Property(item => item.Tipo).HasMaxLength(Evento.LimiteTipo);
    }
}
