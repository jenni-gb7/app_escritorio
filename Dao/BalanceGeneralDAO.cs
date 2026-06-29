using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    public class BalanceGeneralDAO
    {
        private readonly Conexion conexionBD = new Conexion();

        public double ObtenerTotalDisponible()
        {
            double total = 0;

            string sql = @"SELECT COALESCE(SUM(total),0) FROM pago";

            using (MySqlConnection conexion = conexionBD.AbrirConexion())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != DBNull.Value)
                    {
                        total = Convert.ToDouble(resultado);
                    }
                }
            }

            return total;
        }

        public List<Concepto> ObtenerBalanceCompleto()
        {
            List<Concepto> lista = new List<Concepto>();

            string sql = @"
                SELECT
                    c.id_concepto,
                    c.nombre_concepto,
                    COUNT(p.id_pago) AS pagaron,
                    COALESCE(SUM(p.total),0) AS total_recaudado
                FROM concepto c
                LEFT JOIN pago p
                    ON c.id_concepto = p.id_concepto
                GROUP BY c.id_concepto, c.nombre_concepto
                ORDER BY c.nombre_concepto";

            using (MySqlConnection conexion = conexionBD.AbrirConexion())
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Concepto concepto = new Concepto();

                            concepto.Id_concepto = Convert.ToInt32(dr["id_concepto"]);
                            concepto.Nombre_concepto = dr["nombre_concepto"].ToString();
                            concepto.Pagaron = Convert.ToInt32(dr["pagaron"]);
                            concepto.TotalRecaudado = Convert.ToDouble(dr["total_recaudado"]);

                            lista.Add(concepto);
                        }
                    }
                }
            }

            return lista;
        }
    }
}