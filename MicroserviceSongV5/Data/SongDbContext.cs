using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Data;

/// <summary>
/// DbContext para la aplicación MicroserviceSongV5.
/// Encapsula la configuración de Entity Framework Core y mapea la entidad Song
/// a la tabla TBL_SONG existente en SQL Server.
/// </summary>
public sealed class SongDbContext : DbContext
{
    /// <summary>
    /// Constructor que recibe las opciones de configuración del contexto.
    /// Las opciones se proporcionan a través de inyección de dependencias en Program.cs.
    /// </summary>
    /// <param name="options">Opciones de configuración del DbContext (incluye la cadena de conexión).</param>
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet que representa la tabla de canciones en la base de datos.
    /// Se utiliza para realizar operaciones CRUD sobre las canciones.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configuración del modelo de entidades.
    /// Define el mapeo entre las propiedades de la clase Song
    /// y las columnas de la tabla TBL_SONG en SQL Server.
    /// Este método se llama automáticamente cuando EF Core construye el modelo.
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo de EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar la entidad Song
        modelBuilder.Entity<Song>(entity =>
        {
            // ═══════════════════════════════════════════════════════════
            // MAPEO A TABLA
            // ═══════════════════════════════════════════════════════════
            
            // Mapear la clase Song a la tabla TBL_SONG que ya existe en la BD
            entity.ToTable("TBL_SONG");

            // ═══════════════════════════════════════════════════════════
            // CONFIGURACIÓN DE CLAVE PRIMARIA
            // ═══════════════════════════════════════════════════════════
            
            // Definir Id como clave primaria
            entity.HasKey(e => e.Id);

            // ═══════════════════════════════════════════════════════════
            // MAPEO DE PROPIEDADES A COLUMNAS
            // ═══════════════════════════════════════════════════════════
            
            // Propiedad Id mapea a columna ID_SONG
            // El valor se genera automáticamente por la BD (IDENTITY)
            entity.Property(e => e.Id)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd();

            // Propiedad Name mapea a columna SONG_NAME
            // VARCHAR(50), requerido (NOT NULL)
            entity.Property(e => e.Name)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsRequired();

            // Propiedad Path mapea a columna SONG_PATH
            // VARCHAR(255), requerido (NOT NULL)
            entity.Property(e => e.Path)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsRequired();

            // Propiedad Plays mapea a columna PLAYS
            // INT, nullable (NULL permitido)
            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS");
        });
    }
}