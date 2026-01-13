using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Data;

public sealed class SongDbContext : DbContext
{
    // DbContext configured in Program.cs to use SQL Server connection from configuration
    public SongDbContext(DbContextOptions<SongDbContext> options) : base(options)
    {
    }

    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Map Song entity to legacy TBL_SONG schema
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG");
            entity.HasKey(song => song.Id);

            entity.Property(song => song.Id)
                .HasColumnName("ID_SONG");

            entity.Property(song => song.Name)
                .HasColumnName("SONG_NAME")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(song => song.Path)
                .HasColumnName("SONG_PATH")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(song => song.Plays)
                .HasColumnName("PLAYS");
        });
    }
}