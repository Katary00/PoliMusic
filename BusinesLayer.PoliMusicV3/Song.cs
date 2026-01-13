using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinesLayer.PoliMusicV3
{
    public class Song
    {
        private readonly string strConnectionString;
        public Song(string strConnString)
        {
            strConnectionString = strConnString;
        }

        public DataTable Read()
        {
            return new DataAccess.PoliMusicV3.Song(strConnectionString).Read();
        }

        public DataTable GetById(int id)
        {
            return new DataAccess.PoliMusicV3.Song(strConnectionString).GetById(id);
        }

        public int Save(EntityLayer.PoliMusicV3.Song song)
        {
            return new DataAccess.PoliMusicV3.Song(strConnectionString).Save(song);
        }

        public int Delete(int id)
        {
            return new DataAccess.PoliMusicV3.Song(strConnectionString).Delete(id);
        }

        public int IncrementPlays(int id)
        {
            return new DataAccess.PoliMusicV3.Song(strConnectionString).IncrementPlays(id);
        }
    }
}
