using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador RESTful para operaciones CRUD sobre la entidad Song.
/// Implementa endpoints bajo la ruta /api/songs siguiendo las mejores prácticas de REST.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class SongsController : ControllerBase
{
    private readonly SongDbContext _context;
    private readonly ILogger<SongsController> _logger;

    /// <summary>
    /// Constructor con inyección de dependencias.
    /// El DbContext y el Logger se inyectan automáticamente por el contenedor DI.
    /// </summary>
    public SongsController(SongDbContext context, ILogger<SongsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/songs
    /// Obtiene todas las canciones de la base de datos.
    /// </summary>
    /// <returns>200 OK con lista de canciones</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Song>>> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obteniendo todas las canciones");
        
        // AsNoTracking mejora el rendimiento en operaciones de solo lectura
        var songs = await _context.Songs
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        return Ok(songs);
    }

    /// <summary>
    /// GET /api/songs/{id}
    /// Obtiene una canción específica por su ID.
    /// </summary>
    /// <param name="id">ID de la canción</param>
    /// <returns>200 OK con la canción, o 404 Not Found si no existe</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Buscando canción con ID: {Id}", id);
        
        var song = await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (song is null)
        {
            _logger.LogWarning("Canción con ID {Id} no encontrada", id);
            return NotFound(new { message = $"Canción con ID {id} no encontrada" });
        }

        return Ok(song);
    }

    /// <summary>
    /// POST /api/songs
    /// Crea una nueva canción en la base de datos.
    /// Valida el modelo con Data Annotations antes de guardar.
    /// </summary>
    /// <param name="song">Datos de la nueva canción</param>
    /// <returns>201 Created con la canción creada y su ubicación</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create([FromBody] Song song, CancellationToken cancellationToken)
    {
        // ModelState valida automáticamente las Data Annotations
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Modelo inválido al crear canción");
            return BadRequest(ModelState);
        }

        // Forzar que el Id no se envíe (IDENTITY en BD). Si llega, se ignora.
        song.Id = 0;

        // Normalización de datos: eliminar espacios en blanco
        song.Name = song.Name.Trim();
        song.Path = song.Path.Trim();

        _logger.LogInformation("Creando nueva canción: {Name}", song.Name);

        // Agregar y guardar en la base de datos
        _context.Songs.Add(song);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Canción creada exitosamente con ID: {Id}", song.Id);

        // 201 Created con la ubicación del nuevo recurso en el header Location
        return CreatedAtAction(
            nameof(GetById), 
            new { id = song.Id }, 
            song
        );
    }

    /// <summary>
    /// PUT /api/songs/{id}
    /// Actualiza una canción existente.
    /// </summary>
    /// <param name="id">ID de la canción a actualizar</param>
    /// <param name="updateSong">Nuevos datos de la canción</param>
    /// <returns>204 No Content si se actualiza, 404 si no existe, 400 si el modelo es inválido</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] Song updateSong, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "ID inválido" });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _logger.LogInformation("Actualizando canción con ID: {Id}", id);

        // Buscar la canción existente
        var existingSong = await _context.Songs
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (existingSong is null)
        {
            _logger.LogWarning("Canción con ID {Id} no encontrada para actualizar", id);
            return NotFound(new { message = $"Canción con ID {id} no encontrada" });
        }

        // Actualizar propiedades
        existingSong.Name = updateSong.Name.Trim();
        existingSong.Path = updateSong.Path.Trim();
        existingSong.Plays = updateSong.Plays;

        // Guardar cambios
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Canción con ID {Id} actualizada exitosamente", id);

        // 204 No Content es la respuesta estándar para actualizaciones exitosas
        return NoContent();
    }

    /// <summary>
    /// DELETE /api/songs/{id}
    /// Elimina una canción de la base de datos.
    /// </summary>
    /// <param name="id">ID de la canción a eliminar</param>
    /// <returns>204 No Content si se elimina, 404 si no existe</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Eliminando canción con ID: {Id}", id);

        var song = await _context.Songs
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (song is null)
        {
            _logger.LogWarning("Canción con ID {Id} no encontrada para eliminar", id);
            return NotFound(new { message = $"Canción con ID {id} no encontrada" });
        }

        // Eliminar y guardar cambios
        _context.Songs.Remove(song);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Canción con ID {Id} eliminada exitosamente", id);

        return NoContent();
    }
}
