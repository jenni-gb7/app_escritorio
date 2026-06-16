using System;

namespace WinFormsScc.Modelo
{
    public class Usuario
    {
        // Propiedades
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }

        // Constructor vacío
        public Usuario() { }

        // Constructor con parámetros
        public Usuario(int id, string username, string password, string rol)
        {
            Id = id;
            Username = username;
            Password = password;
            Rol = rol;
        }
    }
}
