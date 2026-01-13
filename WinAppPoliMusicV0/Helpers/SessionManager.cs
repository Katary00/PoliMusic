using System;

namespace WinAppPoliMusicV0.Helpers
{
    /// <summary>
    /// Clase estática para gestionar la sesión del usuario
    /// </summary>
    public static class SessionManager
    {
        // Propiedades de sesión
        public static int UserId { get; private set; } = -1;
        public static string Username { get; private set; } = string.Empty;
        public static string UserType { get; private set; } = "USER";
        public static string Email { get; private set; } = string.Empty;
        public static DateTime? Birthday { get; private set; } = null;
        public static string UserPhoto { get; private set; } = string.Empty;
        public static bool IsLoggedIn { get; private set; } = false;
        public static bool IsAdmin => UserType == "ADMIN";
        public static string FullName { get; private set; } = string.Empty;

        /// <summary>
        /// Inicia la sesión del usuario
        /// </summary>
        public static void StartSession(int userId, string username, string userType)
        {
            UserId = userId;
            Username = username;
            UserType = userType;
            IsLoggedIn = true;

            // Cargar información adicional del usuario
            LoadUserDetails();
        }

        /// <summary>
        /// Carga detalles adicionales del usuario desde la base de datos
        /// </summary>
        private static void LoadUserDetails()
        {
            try
            {
                var userInfo = DatabaseHelper.GetUserInfo(UserId);
                if (userInfo != null)
                {
                    Email = userInfo["EMAIL"]?.ToString() ?? string.Empty;
                    UserPhoto = userInfo["USER_PHOTO"]?.ToString() ?? string.Empty;

                    // Si no hay nombre completo en la BD, usar el username
                    FullName = Username;

                    if (userInfo["BIRTHDAY"] != DBNull.Value)
                    {
                        Birthday = Convert.ToDateTime(userInfo["BIRTHDAY"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar detalles del usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Cierra la sesión actual
        /// </summary>
        public static void EndSession()
        {
            UserId = -1;
            Username = string.Empty;
            UserType = "USER";
            Email = string.Empty;
            Birthday = null;
            UserPhoto = string.Empty;
            FullName = string.Empty;
            IsLoggedIn = false;
        }

        /// <summary>
        /// Obtiene un mensaje de bienvenida personalizado
        /// </summary>
        public static string GetWelcomeMessage()
        {
            if (IsLoggedIn)
            {
                return $"¡Bienvenido, {Username}! 🎶";
            }
            return "No has iniciado sesión";
        }

        /// <summary>
        /// Obtiene el saludo según la hora del día
        /// </summary>
        public static string GetGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 6 && hour < 12)
                return "Buenos días";
            else if (hour >= 12 && hour < 19)
                return "Buenas tardes";
            else
                return "Buenas noches";
        }
    }
}