using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class ServicioDAO
    {
        private readonly Conexion cn = new Conexion();

        // Método genérico: recibe el tipo de concepto y devuelve la lista
        private List<Concepto> ListarPorTipo(string tipo)
        {
            List<Concepto> lista = new List<Concepto>();
            string sql = "SELECT * FROM concepto WHERE tipo_concepto = @tipo";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Concepto
                            {
                                Id_concepto = dr.GetInt32("id_concepto"),
                                Nombre_concepto = dr.GetString("nombre_concepto"),
                                Tipo_concepto = dr.GetString("tipo_concepto"),
                                Monto_normal = dr.GetDouble("monto_normal"),
                                Monto_retardo = dr.GetDouble("monto_retardo"),
                                Fecha_limite = dr.IsDBNull(dr.GetOrdinal("fecha_limite"))
                                               ? (DateTime?)null
                                               : dr.GetDateTime("fecha_limite")
                            });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en ServicioDAO.ListarPorTipo: " + e.Message);
            }

            return lista;
        }

        // Método específico para servicios
        public List<Concepto> ListarServicios() => ListarPorTipo("SERVICIO");

        // Inserta un nuevo pago de servicio
        public void RegistrarServicio(int idCiudadano, int idConcepto, double monto, double total)
        {
            string sql = @"INSERT INTO pagos (ciudadano, concepto, monto, total, fecha) 
                           VALUES (@ciudadano, @concepto, @monto, @total, @fecha)";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ciudadano", idCiudadano);
                    cmd.Parameters.AddWithValue("@concepto", idConcepto);
                    cmd.Parameters.AddWithValue("@monto", monto);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en ServicioDAO.RegistrarServicio: " + e.Message);
            }
        }
    }
}
