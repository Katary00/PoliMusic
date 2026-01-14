using System.ComponentModel.DataAnnotations;

namespace MicroserviceControllerSongV5.Models;

/// <summary>
/// Entidad del dominio que representa una canción.
/// Se valida con Data Annotations para garantizar entradas correctas.
/// </summary>
public sealed class Song
{
    /// <summary>
    /// Clave primaria de la tabla TBL_SONG (columna ID_SONG).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la canción (SONG_NAME).
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Ruta/URL del recurso de la canción (SONG_PATH).
    /// </summary>
    [Required]
    [StringLength(255)]
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// Número de reproducciones, puede ser nulo.
    /// </summary>
    public int? Plays { get; set; }
}
