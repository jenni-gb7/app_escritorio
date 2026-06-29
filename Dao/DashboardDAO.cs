using MySql.Data.MySqlClient;
using System.Collections.Generic;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.DAO
{
    public class DashboardDAO
    {
        private Conexion conexion;

        public DashboardDAO()
        {
            conexion = new Conexion();
        }

        public List<Dashboard> ObtenerDashboard()
        {
            List<Dashboard> lista =
                new List<Dashboard>();

            string sql = @"
            SELECT
                c.nombre_concepto,
                c.tipo_concepto,
                c.monto_normal,
                c.monto_retardo,
                COALESCE(SUM(p.total),0) AS total_recaudado,
                COUNT(p.id_pago) AS transacciones,
                COUNT(DISTINCT p.id_ciudadano) AS pagaron,
                (
                    SELECT COUNT(*)
                    FROM ciudadano
                ) - COUNT(DISTINCT p.id_ciudadano) AS pendientes
            FROM concepto c
            LEFT JOIN pago p
                ON c.id_concepto = p.id_concepto
            GROUP BY
                c.id_concepto,
                c.nombre_concepto,
                c.tipo_concepto,
                c.monto_normal,
                c.monto_retardo
            ORDER BY
                c.tipo_concepto,
            c.nombre_concepto";

            MySqlConnection cn =
                conexion.AbrirConexion();

            MySqlCommand cmd =
                new MySqlCommand(sql, cn);

            MySqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                Dashboard item =
                    new Dashboard();

                item.Concepto =
                    dr["nombre_concepto"].ToString();

                item.Categoria =
                    dr["tipo_concepto"]
                    .ToString()
                    .ToUpper();

                item.TotalRecaudado =
                    decimal.Parse(
                        dr["total_recaudado"]
                        .ToString());

                item.Transacciones =
                    int.Parse(
                        dr["transacciones"]
                        .ToString());

                item.Pagaron =
                    int.Parse(
                        dr["pagaron"]
                        .ToString());

                item.Pendientes =
                    int.Parse(
                        dr["pendientes"]
                        .ToString());

                item.EsImpuesto =
                    item.Categoria == "IMPUESTO";

                item.MontoNormal =
                decimal.Parse(
                    dr["monto_normal"].ToString());

                item.MontoRetardo =
                    decimal.Parse(
                        dr["monto_retardo"].ToString());
                lista.Add(item);
            }

            dr.Close();
            cn.Close();
       
            return lista;
        }
    }
}