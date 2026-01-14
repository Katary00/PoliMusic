using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad del dominio que representa una canción.
/// Se valida con Data Annotations para garantizar entradas correctas.
/// </summary>
public sealed class Song
{
    /// <summary>
    /// Clave primaria de la tabla TBL_SONG (columna ID_SONG).
    /// Generada por la BD (IDENTITY).
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la canción (SONG_NAME).
    /// </summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Ruta/URL del recurso de la canción (SONG_PATH).
    /// </summary>
    [Required(ErrorMessage = "La ruta de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta no puede exceder 255 caracteres.")]
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// Número de reproducciones, puede ser nulo.
    /// </summary>
    public int? Plays { get; set; }
}
