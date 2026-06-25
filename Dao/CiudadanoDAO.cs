using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class CiudadanoDAO
    {
        private readonly Conexion cn = new Conexion();

        public Ciudadano BuscarPorId(int id)
        {
            string sql = @"SELECT id_ciudadano, nombre
                           FROM ciudadano
                           WHERE id_ciudadano = @id";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Ciudadano
                            {
                                Id_ciudadano = Convert.ToInt32(dr["id_ciudadano"]),
                                Nombre = dr["nombre"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error BuscarPorId:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return null;
        }

        public Ciudadano BuscarPorNombre(string nombre)
        {
            string sql = @"SELECT id_ciudadano, nombre
                           FROM ciudadano
                           WHERE nombre LIKE @nombre
                           LIMIT 1";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@nombre",
                        "%" + nombre.Trim() + "%");

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Ciudadano
                            {
                                Id_ciudadano = Convert.ToInt32(dr["id_ciudadano"]),
                                Nombre = dr["nombre"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error BuscarPorNombre:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return null;
        }

        public List<string> ListarPorInicial(string inicial)
        {
            List<string> nombres = new List<string>();

            string sql = @"SELECT nombre
                           FROM ciudadano
                           WHERE nombre LIKE @inicial
                           ORDER BY nombre";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@inicial",
                        inicial.Trim() + "%");

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            nombres.Add(dr["nombre"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error ListarPorInicial:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return nombres;
        }
    }
}