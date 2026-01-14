using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicroserviceControllerSongV5.Data;
using MicroserviceControllerSongV5.Models;

namespace MicroserviceControllerSongV5.Controllers;

/// <summary>
/// Controlador RESTful para operaciones CRUD sobre la entidad Song.
/// Implementa endpoints bajo la ruta /api/songs.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class SongsController : ControllerBase
{
    private readonly SongDbContext _db;

    /// <summary>
    /// El DbContext se inyecta por constructor gracias a AddDbContext en Program.cs.
    /// </summary>
    public SongsController(SongDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// GET /api/songs - devuelve todas las canciones.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetAll(CancellationToken ct)
    {
        var songs = await _db.Songs.AsNoTracking().ToListAsync(ct);
        return Ok(songs); // 200 OK
    }

    /// <summary>
    /// GET /api/songs/{id} - devuelve una canción por id.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken ct)
    {
        var song = await _db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);
        if (song is null)
            return NotFound(); // 404
        return Ok(song); // 200
    }

    /// <summary>
    /// POST /api/songs - crea una nueva canción.
    /// Valida el modelo con Data Annotations y ModelState.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Song>> Create([FromBody] Song song, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState); // 400

        // Normalización de entradas básicas
        song.Name = song.Name.Trim();
        song.Path = song.Path.Trim();

        _db.Songs.Add(song);
        await _db.SaveChangesAsync(ct);

        // 201 Created con ubicación del nuevo recurso
        return CreatedAtAction(nameof(GetById), new { id = song.Id }, song);
    }

    /// <summary>
    /// PUT /api/songs/{id} - actualiza una canción existente.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Song update, CancellationToken ct)
    {
        if (id <= 0)
            return BadRequest("Id inválido.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = await _db.Songs.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (existing is null)
            return NotFound();

        existing.Name = update.Name.Trim();
        existing.Path = update.Path.Trim();
        existing.Plays = update.Plays;

        await _db.SaveChangesAsync(ct);
        return NoContent(); // 204
    }

    /// <summary>
    /// DELETE /api/songs/{id} - elimina una canción.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var song = await _db.Songs.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (song is null)
            return NotFound();

        _db.Songs.Remove(song);
        await _db.SaveChangesAsync(ct);
        return NoContent(); // 204
    }
}
