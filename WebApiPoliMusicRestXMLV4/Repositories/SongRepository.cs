using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        public IEnumerable<SongModel> GetAll()
        {
            var list = new List<SongModel>();
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new SongModel
                        {
                            Id = rdr.GetInt32(0),
                            Name = rdr.GetString(1),
                            Path = rdr.GetString(2),
                            Plays = rdr.IsDBNull(3) ? (int?)null : rdr.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public SongModel GetById(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG WHERE ID_SONG = @ID", con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new SongModel
                        {
                            Id = rdr.GetInt32(0),
                            Name = rdr.GetString(1),
                            Path = rdr.GetString(2),
                            Plays = rdr.IsDBNull(3) ? (int?)null : rdr.GetInt32(3)
                        };
                    }
                }
            }
            return null;
        }

        public int Create(SongModel song)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES(@NAME,@PATH,@PLAYS)", con))
            {
                cmd.Parameters.AddWithValue("@NAME", (object)song.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@PATH", (object)song.Path ?? string.Empty);
                cmd.Parameters.AddWithValue("@PLAYS", song.Plays.HasValue ? (object)song.Plays.Value : DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Update(SongModel song)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("UPDATE TBL_SONG SET SONG_NAME=@NAME, SONG_PATH=@PATH, PLAYS=@PLAYS WHERE ID_SONG=@ID", con))
            {
                cmd.Parameters.AddWithValue("@NAME", (object)song.Name ?? string.Empty);
                cmd.Parameters.AddWithValue("@PATH", (object)song.Path ?? string.Empty);
                cmd.Parameters.AddWithValue("@PLAYS", song.Plays.HasValue ? (object)song.Plays.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ID", song.Id);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int id)
        {
            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("DELETE FROM TBL_SONG WHERE ID_SONG=@ID", con))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
