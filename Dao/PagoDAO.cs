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
        public bool RegistrarPago(
        int idCiudadano,
        int idConcepto,
        double total,
        string contribuyenteExterno = null)
            {
            if (YaPagoConcepto(idCiudadano, idConcepto))
            {
                return false;
            }

            string sql = @"INSERT INTO pago
                   (id_ciudadano, id_concepto, total,
                    contribuyente_externo, fecha_hora)
                   VALUES
                   (@id_ciudadano, @id_concepto,
                    @total, @contribuyente_externo,
                    @fecha_hora)";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id_ciudadano", idCiudadano);
                    cmd.Parameters.AddWithValue("@id_concepto", idConcepto);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@contribuyente_externo",
                        string.IsNullOrEmpty(contribuyenteExterno)
                        ? DBNull.Value
                        : contribuyenteExterno);

                    cmd.Parameters.AddWithValue("@fecha_hora", DateTime.Now);

                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool YaPagoConcepto(int idCiudadano, int idConcepto)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM pago p
        INNER JOIN concepto c
            ON p.id_concepto = c.id_concepto
        WHERE p.id_ciudadano = @idCiudadano
        AND p.id_concepto = @idConcepto
        AND c.tipo_concepto IN ('SERVICIO','COOPERACION')";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@idCiudadano", idCiudadano);
                cmd.Parameters.AddWithValue("@idConcepto", idConcepto);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad > 0;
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

        public List<PagoHistorial> FiltrarPagos(string concepto, string nombre)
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

        WHERE (@concepto = 'Todos los Conceptos' OR co.nombre_concepto = @concepto)
        AND (@nombre = '' OR
            (p.contribuyente_externo LIKE CONCAT('%', @nombre, '%')
             OR c.nombre LIKE CONCAT('%', @nombre, '%')))

        ORDER BY p.fecha_hora DESC";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@concepto", concepto);
                    cmd.Parameters.AddWithValue("@nombre", nombre);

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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return lista;
        }
    }
}
