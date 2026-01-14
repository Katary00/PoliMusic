using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════════════════════════
// CONFIGURACIÓN DE SERVICIOS
// ═══════════════════════════════════════════════════════════════════════════════

// Registrar el DbContext para Entity Framework Core con SQL Server.
// El DbContext se inyectará en los endpoints como parámetro.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// Habilitar exploración de endpoints y generación de Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ═══════════════════════════════════════════════════════════════════════════════
// PIPELINE HTTP
// ═══════════════════════════════════════════════════════════════════════════════

// En ambiente de desarrollo, habilitar Swagger UI para pruebas interactivas.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ═══════════════════════════════════════════════════════════════════════════════
// ENDPOINTS MINIMAL API - CRUD DE CANCIONES
// ═══════════════════════════════════════════════════════════════════════════════

// Agrupar endpoints bajo la ruta base /songs
var songs = app.MapGroup("/songs")
    .WithName("Songs")
    .WithOpenApi();

// GET /songs - Obtener todas las canciones
songs.MapGet("/", GetAllSongs)
    .WithName("GetAllSongs")
    .WithSummary("Obtener todas las canciones")
    .WithDescription("Retorna una lista de todas las canciones en la base de datos.")
    .Produces<IEnumerable<Song>>(StatusCodes.Status200OK);

// GET /songs/{id} - Obtener canción por ID
songs.MapGet("/{id:int}", GetSongById)
    .WithName("GetSongById")
    .WithSummary("Obtener canción por ID")
    .WithDescription("Retorna una canción específica según su ID.")
    .Produces<Song>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

// POST /songs - Crear nueva canción
songs.MapPost("/", CreateSong)
    .WithName("CreateSong")
    .WithSummary("Crear nueva canción")
    .WithDescription("Crea una nueva canción en la base de datos.")
    .Accepts<SongRequest>("application/json")
    .Produces<Song>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest);

// PUT /songs/{id} - Actualizar canción existente
songs.MapPut("/{id:int}", UpdateSong)
    .WithName("UpdateSong")
    .WithSummary("Actualizar canción")
    .WithDescription("Actualiza los datos de una canción existente.")
    .Accepts<SongRequest>("application/json")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

// DELETE /songs/{id} - Eliminar canción
songs.MapDelete("/{id:int}", DeleteSong)
    .WithName("DeleteSong")
    .WithSummary("Eliminar canción")
    .WithDescription("Elimina una canción de la base de datos.")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

app.Run();

// ═══════════════════════════════════════════════════════════════════════════════
// FUNCIONES DE ENDPOINTS (Handlers)
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// GET /songs - Obtiene todas las canciones de la base de datos.
/// Usa AsNoTracking para optimizar consultas de solo lectura.
/// </summary>
async Task<IResult> GetAllSongs(SongDbContext db, CancellationToken ct)
{
    var songs = await db.Songs.AsNoTracking().ToListAsync(ct);
    return Results.Ok(songs);
}

/// <summary>
/// GET /songs/{id} - Obtiene una canción por su ID.
/// Retorna 404 si la canción no existe.
/// </summary>
async Task<IResult> GetSongById(int id, SongDbContext db, CancellationToken ct)
{
    var song = await db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);
    return song is null
        ? Results.NotFound(new { message = $"Canción con ID {id} no encontrada." })
        : Results.Ok(song);
}

/// <summary>
/// POST /songs - Crea una nueva canción en la base de datos.
/// Valida que Name y Path no estén vacíos.
/// Retorna 201 Created con la ubicación del nuevo recurso.
/// </summary>
async Task<IResult> CreateSong(SongRequest request, SongDbContext db, CancellationToken ct)
{
    // Validar campos requeridos
    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Path))
    {
        return Results.BadRequest(new { errors = "Name y Path son requeridos." });
    }

    var song = new Song
    {
        Name = request.Name.Trim(),
        Path = request.Path.Trim(),
        Plays = request.Plays ?? 0
    };

    db.Songs.Add(song);
    await db.SaveChangesAsync(ct);

    // 201 Created con header Location y el objeto creado
    return Results.Created($"/songs/{song.Id}", song);
}

/// <summary>
/// PUT /songs/{id} - Actualiza una canción existente.
/// Retorna 404 si la canción no existe.
/// Retorna 204 No Content si la actualización es exitosa.
/// </summary>
async Task<IResult> UpdateSong(int id, SongRequest request, SongDbContext db, CancellationToken ct)
{
    // Validar que el ID sea válido
    if (id <= 0)
        return Results.BadRequest(new { errors = "ID debe ser mayor a 0." });

    // Validar que los campos requeridos no estén vacíos
    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Path))
        return Results.BadRequest(new { errors = "Name y Path son requeridos." });

    // Buscar la canción existente
    var song = await db.Songs.FirstOrDefaultAsync(s => s.Id == id, ct);
    if (song is null)
        return Results.NotFound(new { message = $"Canción con ID {id} no encontrada." });

    // Actualizar propiedades
    song.Name = request.Name.Trim();
    song.Path = request.Path.Trim();
    song.Plays = request.Plays ?? song.Plays; // Mantener valor anterior si no se proporciona

    await db.SaveChangesAsync(ct);

    // 204 No Content es la respuesta estándar para actualizaciones exitosas
    return Results.NoContent();
}

/// <summary>
/// DELETE /songs/{id} - Elimina una canción de la base de datos.
/// Retorna 404 si la canción no existe.
/// Retorna 204 No Content si la eliminación es exitosa.
/// </summary>
async Task<IResult> DeleteSong(int id, SongDbContext db, CancellationToken ct)
{
    // Buscar la canción a eliminar
    var song = await db.Songs.FirstOrDefaultAsync(s => s.Id == id, ct);
    if (song is null)
        return Results.NotFound(new { message = $"Canción con ID {id} no encontrada." });

    // Eliminar y guardar cambios
    db.Songs.Remove(song);
    await db.SaveChangesAsync(ct);

    return Results.NoContent();
}

// ═══════════════════════════════════════════════════════════════════════════════
// MODELOS DE SOLICITUD
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// DTO para crear/actualizar canciones.
/// Se utiliza en los endpoints POST y PUT.
/// </summary>
internal sealed record SongRequest(string Name, string Path, int? Plays);
