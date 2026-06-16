namespace WinFormsScc.Modelo
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Pasword { get; set; }
        public string Rol { get; set; }

        public Usuario() { }

        public Usuario(int id, string username, string password, string rol)
        {
            Id = id;
            Username = username;
            Pasword = password;
            Rol = rol;
        }
    }
}
