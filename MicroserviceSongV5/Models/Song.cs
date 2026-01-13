namespace MicroserviceSongV5.Models;

public sealed class Song
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public int? Plays { get; set; }
}