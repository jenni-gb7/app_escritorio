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

        public List<HistorialPago> Listar(string idFiesta, string nombreCiudadano)
        {
            List<HistorialPago> lista = new List<HistorialPago>();

            string sql = @"SELECT p.id_pago, f.nombre_fiesta, c.nombre AS nombre_ciudadano, 
                                  p.total AS monto, p.fecha
                           FROM pago p
                           INNER JOIN fiesta f ON p.id_fiesta = f.id_fiesta
                           INNER JOIN ciudadano c ON p.id_ciudadano = c.id_ciudadano
                           WHERE (@idFiesta IS NULL OR f.id_fiesta = @idFiesta)
                             AND (@nombreCiudadano IS NULL OR c.nombre LIKE CONCAT('%', @nombreCiudadano, '%'))";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@idFiesta", string.IsNullOrEmpty(idFiesta) ? (object)DBNull.Value : idFiesta);
                    cmd.Parameters.AddWithValue("@nombreCiudadano", string.IsNullOrEmpty(nombreCiudadano) ? (object)DBNull.Value : nombreCiudadano);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new HistorialPago
                            {
                                IdPago = dr.GetInt32("id_pago"),
                                NombreFiesta = dr.GetString("nombre_fiesta"),
                                NombreCiudadano = dr.GetString("nombre_ciudadano"),
                                Monto = dr.GetDouble("monto"),
                                Fecha = dr.GetString("fecha")
                            });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en HistorialDAO: " + e.Message);
            }

            return lista;
        }
    }
}
