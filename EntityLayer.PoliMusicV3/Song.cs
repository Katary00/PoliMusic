using System;

namespace EntityLayer.PoliMusicV3
{
    public class Song
    {
        public Song() { }
        public Song(int id, string title, string filePath, int plays)
        {
            ID = id;
            Title = title;
            FilePath = filePath;
            Plays = plays;
        }

        public int ID { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public int Plays { get; set; }
    }
}
