using MySql.Data.MySqlClient;

namespace AppSCC.configuracion
{
    public class Conexion
    {
        private string cadena = "server=localhost;database=sccsc;uid=root;pwd=1234;";

        // Método para obtener la conexión
        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}
