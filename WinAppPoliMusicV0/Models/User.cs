using System;

namespace WinAppPoliMusicV0.Models
{
    /// <summary>
    /// Modelo de usuario
    /// </summary>
    public class User
    {
        public int IdUser { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime? Birthday { get; set; }
        public string UserPhoto { get; set; }
        public int UserType { get; set; }

        public bool IsAdmin => UserType == 1;

        public User()
        {
            Username = string.Empty;
            Password = string.Empty;
            Email = string.Empty;
            UserPhoto = string.Empty;
            UserType = 0;
        }
    }
}