using MySql.Data.MySqlClient;

namespace WinFormsScc.Configuracion
{
    internal class Conexion
    {
        private readonly string cadenaConexion =
            "Server=localhost;Database=sccsc;User ID=root;Password=1234";

        public MySqlConnection AbrirConexion()
        {
            MySqlConnection conexion =
                new MySqlConnection(cadenaConexion);

            conexion.Open();

            return conexion;
        }
    }
}