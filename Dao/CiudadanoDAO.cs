using System;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.DAO
{
    internal class CiudadanoDAO
    {
        private Conexion cn = new Conexion();

        // 🔍 Buscar por ID (ESTE ES EL QUE TE FALTA)
        public Ciudadano BuscarPorId(int id)
        {
            string sql = "SELECT * FROM ciudadano WHERE id_ciudadano = @id";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    var dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        return new Ciudadano
                        {
                            Id = dr.GetInt32("id_ciudadano"),
                            Nombre = dr.GetString("nombre")
                        };
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en BuscarPorId: " + e.Message);
            }

            return null;
        }

        // 🔍 Buscar por nombre (por si no lo tienes completo)
        public Ciudadano BuscarPorNombre(string nombre)
        {
            string sql = "SELECT * FROM ciudadano WHERE nombre = @nombre";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    var dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        return new Ciudadano
                        {
                            Id = dr.GetInt32("id_ciudadano"),
                            Nombre = dr.GetString("nombre")
                        };
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en BuscarPorNombre: " + e.Message);
            }

            return null;
        }
    }
}