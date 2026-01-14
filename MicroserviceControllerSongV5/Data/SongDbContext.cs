using Microsoft.EntityFrameworkCore;
using MicroserviceControllerSongV5.Models;

namespace MicroserviceControllerSongV5.Data;

/// <summary>
/// DbContext de EF Core configurado para mapear la entidad Song a la tabla TBL_SONG.
/// Se registra vía AddDbContext en Program.cs y se inyecta en los controladores.
/// </summary>
public sealed class SongDbContext : DbContext
{
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Conjunto de canciones. EF Core generará consultas contra TBL_SONG.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configuración de mapeo a la tabla TBL_SONG y sus columnas.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Song>(entity =>
        {
            // Tabla y clave primaria
            entity.ToTable("TBL_SONG");
            entity.HasKey(e => e.Id);

            // Columnas: respetar nombres del esquema legado
            entity.Property(e => e.Id)
                  .HasColumnName("ID_SONG");

            entity.Property(e => e.Name)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.Path)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsRequired();

            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS");
        });
    }
}
