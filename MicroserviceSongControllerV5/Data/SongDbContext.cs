using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// DbContext de EF Core configurado para mapear la entidad Song a la tabla TBL_SONG.
/// Se registra vía AddDbContext en Program.cs y se inyecta en los controladores.
/// </summary>
public sealed class SongDbContext : DbContext
{
    /// <summary>
    /// Constructor que recibe las opciones de configuración del DbContext.
    /// </summary>
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Conjunto de canciones. EF Core generará consultas contra TBL_SONG.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configuración de mapeo a la tabla TBL_SONG y sus columnas.
    /// Este método se ejecuta cuando EF Core construye el modelo de datos.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurar la entidad Song
        modelBuilder.Entity<Song>(entity =>
        {
            // Mapear a la tabla existente TBL_SONG
            entity.ToTable("TBL_SONG");
            
            // Definir clave primaria
            entity.HasKey(e => e.Id);

            // Mapear propiedad Id a columna ID_SONG (IDENTITY)
            entity.Property(e => e.Id)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd(); // SQL Server genera el valor automáticamente

            // Mapear propiedad Name a columna SONG_NAME
            entity.Property(e => e.Name)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsRequired();

            // Mapear propiedad Path a columna SONG_PATH
            entity.Property(e => e.Path)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsRequired();

            // Mapear propiedad Plays a columna PLAYS (nullable)
            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS");
        });
    }
}
