using AppSCC.modelo;
using AppSCC.configuracion;
using MySql.Data.MySqlClient;

namespace AppSCC.Dao
{
    public class CiudadanoDao
    {
        public Ciudadano BuscarPorNombre(string nombre)
        {
            Ciudadano ciudadano = null;
            Conexion cn = new Conexion();
            using (var con = cn.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT * FROM ciudadano WHERE nombre=@nombre";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ciudadano = new Ciudadano
                            {
                                IdCiudadano = reader.GetInt32("id_ciudadano"),
                                Nombre = reader.GetString("nombre")
                            };
                        }
                    }
                }
            }
            return ciudadano;
        }
    }
}
