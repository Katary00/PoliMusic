using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongV5.Models;

/// <summary>
/// Entidad de dominio que representa una canción.
/// Se mapea a la tabla TBL_SONG en SQL Server mediante EntityFramework Core.
/// </summary>
public sealed class Song
{
    /// <summary>
    /// Identificador único (clave primaria).
    /// Corresponde a la columna ID_SONG con IDENTITY(1,1).
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la canción.
    /// Corresponde a la columna SONG_NAME (VARCHAR(50), NOT NULL).
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Ruta o URL del archivo de la canción.
    /// Corresponde a la columna SONG_PATH (VARCHAR(255), NOT NULL).
    /// </summary>
    public required string Path { get; set; }

    /// <summary>
    /// Número de reproducciones de la canción.
    /// Corresponde a la columna PLAYS (INT, NULL).
    /// Es un valor opcional (nullable).
    /// </summary>
    public int? Plays { get; set; }
}