using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Modelo;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class BalanceDAO
    {
        private Conexion cn = new Conexion();

        public List<Concepto> ObtenerBalanceCompleto()
        {
            List<Concepto> lista = new List<Concepto>();

            string sql = @"SELECT c.nombre_concepto, 
                                  COUNT(p.id_pago) AS num_cobros, 
                                  IFNULL(SUM(p.total), 0) AS monto_total
                           FROM concepto c
                           LEFT JOIN pago p ON c.id_concepto = p.id_concepto
                           GROUP BY c.id_concepto, c.nombre_concepto";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                Concepto c = new Concepto
                                {
                                    NombreConcepto = dr.GetString("nombre_concepto"),
                                    Pagaron = dr.GetInt32("num_cobros"),
                                    TotalRecaudado = dr.GetDouble("monto_total")
                                };
                                lista.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en BalanceDAO: " + e.Message);
            }

            return lista;
        }
    }
}
