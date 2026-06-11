using MySql.Data.MySqlClient;
using System;
using AppSCC.configuracion;
using AppSCC.modelo;

namespace AppSCC.Dao
{
    public class UsuarioDAO
    {
        private readonly Conexion conexion = new Conexion();

        // Validar login contra la base de datos
        public Usuario ValidarLogin(string usuario, string contraseña)
        {
            Usuario u = null;

            try
            {
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "SELECT id_usuario, username, pasword, rol FROM usuario WHERE username = @usuario AND pasword = @contraseña LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@contraseña", contraseña);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                u = new Usuario
                                {
                                    IdUsuario = reader.GetInt32("id_usuario"),
                                    Username = reader.GetString("username"),
                                    Pasword = reader.GetString("pasword"),
                                    Rol = reader.GetString("rol")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en ValidarLogin: " + ex.Message);
            }

            return u;
        }
    }
}
