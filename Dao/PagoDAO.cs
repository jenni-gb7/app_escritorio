using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class PagoDAO
    {
        private readonly Conexion cn = new Conexion();

        // Registrar un nuevo pago
        public void RegistrarPago(int idCiudadano, int idConcepto, double total, string contribuyenteExterno = null)
        {
            string sql = @"INSERT INTO pago (id_ciudadano, id_concepto, total, contribuyente_externo, fecha_hora) 
                           VALUES (@id_ciudadano, @id_concepto, @total, @contribuyente_externo, @fecha_hora)";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id_ciudadano", idCiudadano);
                    cmd.Parameters.AddWithValue("@id_concepto", idConcepto);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@contribuyente_externo", string.IsNullOrEmpty(contribuyenteExterno) ? DBNull.Value : contribuyenteExterno);
                    cmd.Parameters.AddWithValue("@fecha_hora", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en PagoDAO.RegistrarPago: " + e.Message);
            }
        }

        // Listar todos los pagos
        public List<Pago> ListarPagos()
        {
            List<Pago> lista = new List<Pago>();
            string sql = "SELECT * FROM pago ORDER BY fecha_hora DESC";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Pago
                        {
                            Id_pago = dr.GetInt32("id_pago"),
                            Id_ciudadano = dr.GetInt32("id_ciudadano"),
                            Id_concepto = dr.GetInt32("id_concepto"),
                            Total = dr.GetDouble("total"),
                            Contribuyente_externo = dr.IsDBNull(dr.GetOrdinal("contribuyente_externo")) ? null : dr.GetString("contribuyente_externo"),
                            Fecha_hora = dr.GetDateTime("fecha_hora")
                        });
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en PagoDAO.ListarPagos: " + e.Message);
            }

            return lista;
        }

        public List<PagoHistorial> ObtenerHistorialPagos()
        {
            List<PagoHistorial> lista = new List<PagoHistorial>();


            string sql = @"
            SELECT
                CASE
                    WHEN p.contribuyente_externo IS NOT NULL
                         AND p.contribuyente_externo <> ''
                    THEN p.contribuyente_externo
                    ELSE c.nombre
                END AS Nombre,

                co.nombre_concepto AS Concepto,
                p.total,
                p.fecha_hora

            FROM pago p
            INNER JOIN ciudadano c
                ON p.id_ciudadano = c.id_ciudadano
            INNER JOIN concepto co
                ON p.id_concepto = co.id_concepto

            ORDER BY p.fecha_hora DESC";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new PagoHistorial
                        {
                            Nombre = dr["Nombre"].ToString(),
                            Concepto = dr["Concepto"].ToString(),
                            Total = Convert.ToDouble(dr["total"]),
                            FechaHora = Convert.ToDateTime(dr["fecha_hora"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return lista;
        }
    }
}
