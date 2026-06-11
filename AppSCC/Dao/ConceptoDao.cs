using AppSCC.modelo;
using AppSCC.configuracion;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace AppSCC.Dao
{
    public class ConceptoDao
    {
        public List<Concepto> ObtenerConceptosPorTipo(string tipo)
        {
            List<Concepto> lista = new List<Concepto>();
            Conexion cn = new Conexion();
            using (var con = cn.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT * FROM concepto WHERE tipo_concepto=@tipo";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Concepto c = new Concepto
                            {
                                IdConcepto = reader.GetInt32("id_concepto"),
                                NombreConcepto = reader.GetString("nombre_concepto"),
                                MontoNormal = reader.GetDouble("monto_normal"),
                                MontoRetardo = reader.GetDouble("monto_retardo"),
                                TipoConcepto = reader.GetString("tipo_concepto")
                            };
                            if (!reader.IsDBNull(reader.GetOrdinal("fecha_limite")))
                                c.FechaLimite = reader.GetDateTime("fecha_limite");
                            lista.Add(c);
                        }
                    }
                }
            }
            return lista;
        }

        public Concepto ObtenerConceptoPorId(int id)
        {
            Concepto concepto = null;
            Conexion cn = new Conexion();
            using (var con = cn.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT * FROM concepto WHERE id_concepto=@id";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            concepto = new Concepto
                            {
                                IdConcepto = reader.GetInt32("id_concepto"),
                                NombreConcepto = reader.GetString("nombre_concepto"),
                                MontoNormal = reader.GetDouble("monto_normal"),
                                MontoRetardo = reader.GetDouble("monto_retardo"),
                                TipoConcepto = reader.GetString("tipo_concepto")
                            };
                            if (!reader.IsDBNull(reader.GetOrdinal("fecha_limite")))
                                concepto.FechaLimite = reader.GetDateTime("fecha_limite");
                        }
                    }
                }
            }
            return concepto;
        }
    }
}
