using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class CooperacionDAO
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

                                Monto_normal =
                                dr.IsDBNull(dr.GetOrdinal("monto_normal"))
                                ? 0
                                : dr.GetDouble("monto_normal"),

                                                        Monto_retardo =
                                dr.IsDBNull(dr.GetOrdinal("monto_retardo"))
                                ? 0
                                : dr.GetDouble("monto_retardo"),

                                                        Fecha_limite =
                                dr.IsDBNull(dr.GetOrdinal("fecha_limite"))
                                ? (DateTime?)null
                                : dr.GetDateTime("fecha_limite")
                            });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en CooperacionDAO.ListarPorTipo: " + e.Message);
            }

            return lista;
        }

        // Método específico para cooperaciones
        public List<Concepto> ListarCooperaciones() => ListarPorTipo("COOPERACION");

        // Inserta un nuevo pago de cooperación
        public void RegistrarCooperacion(int idCiudadano, int idConcepto, double monto, double total)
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
                Console.WriteLine("Error en CooperacionDAO.RegistrarCooperacion: " + e.Message);
            }
        }
    }
}
