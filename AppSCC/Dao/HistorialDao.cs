using AppSCC.modelo;
using AppSCC.configuracion;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace AppSCC.Dao
{
    public class HistorialDao
    {
        // Obtener todos los pagos
        public List<HistorialPago> ObtenerTodos()
        {
            return EjecutarConsulta("SELECT p.id_pago, co.nombre_concepto, " +
                                    "IFNULL(c.nombre, p.contribuyente_externo) AS nombre, " +
                                    "p.total, p.fecha_hora " +
                                    "FROM pago p " +
                                    "LEFT JOIN ciudadano c ON p.id_ciudadano = c.id_ciudadano " +
                                    "INNER JOIN concepto co ON p.id_concepto = co.id_concepto");
        }

        // Filtrar por concepto
        public List<HistorialPago> FiltrarPorConcepto(string concepto)
        {
            return EjecutarConsulta("SELECT p.id_pago, co.nombre_concepto, " +
                                    "IFNULL(c.nombre, p.contribuyente_externo) AS nombre, " +
                                    "p.total, p.fecha_hora " +
                                    "FROM pago p " +
                                    "LEFT JOIN ciudadano c ON p.id_ciudadano = c.id_ciudadano " +
                                    "INNER JOIN concepto co ON p.id_concepto = co.id_concepto " +
                                    "WHERE co.nombre_concepto LIKE @concepto",
                                    ("@concepto", "%" + concepto + "%"));
        }

        // Filtrar por nombre de ciudadano o vendedor externo
        public List<HistorialPago> FiltrarPorNombre(string nombre)
        {
            return EjecutarConsulta("SELECT p.id_pago, co.nombre_concepto, " +
                                    "IFNULL(c.nombre, p.contribuyente_externo) AS nombre, " +
                                    "p.total, p.fecha_hora " +
                                    "FROM pago p " +
                                    "LEFT JOIN ciudadano c ON p.id_ciudadano = c.id_ciudadano " +
                                    "INNER JOIN concepto co ON p.id_concepto = co.id_concepto " +
                                    "WHERE c.nombre LIKE @nombre OR p.contribuyente_externo LIKE @nombre",
                                    ("@nombre", "%" + nombre + "%"));
        }

        // Método auxiliar
        private List<HistorialPago> EjecutarConsulta(string sql, params (string, object)[] parametros)
        {
            List<HistorialPago> lista = new List<HistorialPago>();
            Conexion cn = new Conexion();
            using (var con = cn.ObtenerConexion())
            {
                con.Open();
                using (var cmd = new MySqlCommand(sql, con))
                {
                    foreach (var p in parametros)
                        cmd.Parameters.AddWithValue(p.Item1, p.Item2);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new HistorialPago
                            {
                                IdPago = reader.GetInt32("id_pago"),
                                Concepto = reader.GetString("nombre_concepto"),
                                Nombre = reader.GetString("nombre"),
                                Cantidad = reader.GetDouble("total"),
                                Fecha = reader.GetDateTime("fecha_hora")
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
