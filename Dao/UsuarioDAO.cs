using System;
using MySql.Data.MySqlClient;
using WinFormsScc.Modelo;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class UsuarioDAO
    {
        private readonly Conexion cn = new Conexion();

        // Registrar nuevo usuario con contraseña segura
        public int Registrar(string username, string password, string rol)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return 0;

            string hashedPassword = Contrasenia.HashPassword(password);

            string sql = "INSERT INTO usuario (username, pasword, rol) VALUES (@user, @pass, @rol)";
            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", hashedPassword);
                    cmd.Parameters.AddWithValue("@rol", rol);

                    cmd.ExecuteNonQuery();
                    return (int)cmd.LastInsertedId; // devuelve el ID generado
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en UsuarioDAO.Registrar: " + e.Message);
                return 0;
            }
        }

        // Validar login con PBKDF2
        public Usuario Validar(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                return null;

            Usuario u = null;
            string sql = "SELECT id_usuario, username, pasword, rol FROM usuario WHERE BINARY username = @user LIMIT 1";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@user", user);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string storedHash = dr.GetString("pasword");

                            if (Contrasenia.VerifyPassword(pass, storedHash))
                            {
                                u = new Usuario
                                {
                                    Id = dr.GetInt32("id_usuario"),
                                    Username = dr.GetString("username"),
                                    Password = storedHash,
                                    Rol = dr.GetString("rol")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en UsuarioDAO.Validar: " + e.Message);
            }

            return u;
        }
    }
}
