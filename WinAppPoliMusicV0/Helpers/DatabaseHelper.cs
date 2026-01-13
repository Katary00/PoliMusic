using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinAppPoliMusicV0.Helpers
{
    public class DatabaseHelper
    {
        // Cadena de conexión basada en tu configuración
        private static string connectionString =
            "Data Source=localhost;" +
            "Initial Catalog=BDD_PoliMusic;" +
            "User ID=usr_polimusic;" +
            "Password=Politecnica1;" +
            "TrustServerCertificate=True;";

        /// <summary>
        /// Obtiene una conexión a la base de datos
        /// </summary>
        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection conn = new SqlConnection(connectionString);
                return conn;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al conectar con la base de datos:\n{ex.Message}",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return null;
            }
        }

        /// <summary>
        /// Valida las credenciales del usuario
        /// </summary>
        public static bool ValidateUser(string username, string password, out int userId, out string userType)
        {
            userId = -1;
            userType = "USER";

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return false;

                    conn.Open();

                    string query = @"SELECT ID_USER, USER_TYPE 
                                   FROM TBL_USER 
                                   WHERE USERNAME = @username 
                                   AND PASSWORD = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = Convert.ToInt32(reader["ID_USER"]);
                                int userTypeId = Convert.ToInt32(reader["USER_TYPE"]);
                                userType = userTypeId == 1 ? "ADMIN" : "USER";
                                return true;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Error de base de datos:\n{ex.Message}",
                    "Error SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error inesperado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return false;
        }

        /// <summary>
        /// Obtiene información completa del usuario
        /// </summary>
        public static DataRow GetUserInfo(int userId)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return null;

                    conn.Open();

                    string query = "SELECT * FROM TBL_USER WHERE ID_USER = @userId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                                return dt.Rows[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al obtener información del usuario:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return null;
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return false;
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene todas las canciones de la base de datos
        /// </summary>
        public static DataTable GetSongs()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return dt;

                    conn.Open();

                    string query = @"SELECT 
                                        ID_SONG,
                                        SONG_NAME,
                                        SONG_PATH,
                                        PLAYS
                                     FROM TBL_SONG
                                     ORDER BY SONG_NAME";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar canciones:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return dt;
        }

        /// <summary>
        /// Incrementa el contador de reproducciones de una canción
        /// </summary>
        public static void IncrementPlayCount(int songId)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return;

                    conn.Open();

                    string query = @"UPDATE TBL_SONG 
                                   SET PLAYS = PLAYS + 1 
                                   WHERE ID_SONG = @songId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@songId", songId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar reproducciones: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene las playlists del usuario
        /// </summary>
        public static DataTable GetUserPlaylists(int userId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    if (conn == null) return dt;

                    conn.Open();

                    string query = @"SELECT 
                                        ID_PLAYLIST,
                                        TITLE,
                                        CREATION_DATE,
                                        TYPE,
                                        PHOTO
                                     FROM TBL_PLAYLIST
                                     WHERE ID_USER = @userId
                                     ORDER BY CREATION_DATE DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar playlists:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            return dt;
        }
    }
}