using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccess.PoliMusicV3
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
            var dt = new DataTable();
            using (var con = new SqlConnection(strConnectionString))
            using (var cmd = new SqlCommand("SELECT [ID_SONG],[SONG_NAME],[SONG_PATH],[PLAYS] FROM [TBL_SONG] ORDER BY [ID_SONG] DESC", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetById(int idSong)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(strConnectionString))
            using (var cmd = new SqlCommand("SELECT [ID_SONG],[SONG_NAME],[SONG_PATH],[PLAYS] FROM [TBL_SONG] WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int Save(EntityLayer.PoliMusicV3.Song song)
        {
            using (var con = new SqlConnection(strConnectionString))
            using (var cmd = new SqlCommand("INSERT INTO [TBL_SONG]([SONG_NAME],[SONG_PATH],[PLAYS]) VALUES(@SONG_NAME,@SONG_PATH,@PLAYS)", con))
            {
                cmd.Parameters.AddWithValue("@SONG_NAME", song.Title ?? string.Empty);
                cmd.Parameters.AddWithValue("@SONG_PATH", song.FilePath ?? string.Empty);
                cmd.Parameters.AddWithValue("@PLAYS", song.Plays);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int idSong)
        {
            using (var con = new SqlConnection(strConnectionString))
            using (var cmd = new SqlCommand("DELETE FROM [TBL_SONG] WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int IncrementPlays(int idSong)
        {
            using (var con = new SqlConnection(strConnectionString))
            using (var cmd = new SqlCommand("UPDATE [TBL_SONG] SET [PLAYS] = ISNULL([PLAYS],0) + 1 WHERE [ID_SONG] = @ID_SONG", con))
            {
                cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
