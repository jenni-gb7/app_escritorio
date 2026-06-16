using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Modelo;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class HistorialDAO
    {
        private Conexion cn = new Conexion();

        // Listar pagos filtrados por concepto y ciudadano
        public List<HistorialPago> Listar(string idConcepto, string busqueda)
        {
            List<HistorialPago> lista = new List<HistorialPago>();

            string sql = @"SELECT p.id_pago, c.nombre_concepto, 
                                  IFNULL(p.contribuyente_externo, ci.nombre) AS contribuyente, 
                                  p.total, p.fecha_hora
                           FROM pago p
                           INNER JOIN concepto c ON p.id_concepto = c.id_concepto
                           INNER JOIN ciudadano ci ON p.id_ciudadano = ci.id_ciudadano
                           WHERE 1=1";

            if (!string.IsNullOrEmpty(idConcepto))
                sql += " AND c.id_concepto = @idConcepto";

            if (!string.IsNullOrEmpty(busqueda))
                sql += " AND (ci.nombre LIKE @busqueda OR p.contribuyente_externo LIKE @busqueda)";

            sql += " ORDER BY p.fecha_hora DESC";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        if (!string.IsNullOrEmpty(idConcepto))
                            cmd.Parameters.AddWithValue("@idConcepto", int.Parse(idConcepto));

                        if (!string.IsNullOrEmpty(busqueda))
                            cmd.Parameters.AddWithValue("@busqueda", "%" + busqueda + "%");

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                HistorialPago h = new HistorialPago
                                {
                                    IdPago = dr.GetInt32("id_pago"),
                                    NombreFiesta = dr.GetString("nombre_concepto"),
                                    NombreCiudadano = dr.GetString("contribuyente"),
                                    Monto = dr.GetDouble("total"),
                                    Fecha = dr.GetDateTime("fecha_hora").ToString("dd/MM/yyyy HH:mm")
                                };
                                lista.Add(h);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error HistorialDAO al listar: " + e.Message);
            }

            return lista;
        }

        // Buscar pago por ID
        public HistorialPago BuscarPorId(int idPago)
        {
            HistorialPago h = null;

            string sql = @"SELECT c.nombre_concepto, 
                                  IFNULL(p.contribuyente_externo, ci.nombre) AS contribuyente, 
                                  p.total, 
                                  DATE_FORMAT(p.fecha_hora, '%d/%m/%Y') AS fecha, 
                                  DATE_FORMAT(p.fecha_hora, '%h:%i %p') AS hora
                           FROM pago p
                           INNER JOIN concepto c ON p.id_concepto = c.id_concepto
                           INNER JOIN ciudadano ci ON p.id_ciudadano = ci.id_ciudadano
                           WHERE p.id_pago = @idPago";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@idPago", idPago);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                h = new HistorialPago
                                {
                                    IdPago = idPago,
                                    NombreFiesta = dr.GetString("nombre_concepto"),
                                    NombreCiudadano = dr.GetString("contribuyente"),
                                    Monto = dr.GetDouble("total"),
                                    Fecha = dr.GetString("fecha") + ", " + dr.GetString("hora")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en HistorialDAO al buscar por ID: " + e.Message);
            }

            return h;
        }
    }
}
