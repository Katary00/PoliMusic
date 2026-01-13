using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext with SQL Server provider using connection string from configuration
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var songs = app.MapGroup("/songs");

songs.MapGet("/", async (SongDbContext db) =>
{
    // Retrieve all songs without tracking for read-only access
    var allSongs = await db.Songs.AsNoTracking().ToListAsync();
    return Results.Ok(allSongs);
})
.WithName("GetSongs")
.WithOpenApi();

songs.MapGet("/{id:int}", async (int id, SongDbContext db) =>
{
    // Fetch a single song by primary key
    var song = await db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    return song is null ? Results.NotFound() : Results.Ok(song);
})
.WithName("GetSongById")
.WithOpenApi();

songs.MapPost("/", async (SongRequest request, SongDbContext db) =>
{
    // Validate required fields for insert
    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Path))
    {
        return Results.BadRequest("Name and path are required.");
    }

    var song = new Song
    {
        Name = request.Name.Trim(),
        Path = request.Path.Trim(),
        Plays = request.Plays
    };

    db.Songs.Add(song);
    await db.SaveChangesAsync();

    return Results.Created($"/songs/{song.Id}", song);
})
.WithName("CreateSong")
.WithOpenApi();

songs.MapPut("/{id:int}", async (int id, SongRequest request, SongDbContext db) =>
{
    // Enforce presence of the target song before update
    var existing = await db.Songs.FirstOrDefaultAsync(s => s.Id == id);
    if (existing is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Path))
    {
        return Results.BadRequest("Name and path are required.");
    }

    existing.Name = request.Name.Trim();
    existing.Path = request.Path.Trim();
    existing.Plays = request.Plays;

    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("UpdateSong")
.WithOpenApi();

songs.MapDelete("/{id:int}", async (int id, SongDbContext db) =>
{
    // Remove song if it exists
    var song = await db.Songs.FirstOrDefaultAsync(s => s.Id == id);
    if (song is null)
    {
        return Results.NotFound();
    }

    db.Songs.Remove(song);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteSong")
.WithOpenApi();

app.Run();

// Simple request record used for create/update operations
internal sealed record SongRequest(string Name, string Path, int? Plays);
