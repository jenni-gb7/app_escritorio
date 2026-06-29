using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class ConceptoDAO
    {
        private readonly Conexion cn = new Conexion();

        // LISTAR
        public List<Concepto> ListarConceptos()
        {
            List<Concepto> lista = new List<Concepto>();

            string sql = @"SELECT
                            id_concepto,
                            nombre_concepto,
                            monto_normal,
                            monto_retardo,
                            fecha_limite,
                            tipo_concepto
                           FROM concepto
                           ORDER BY nombre_concepto";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new Concepto
                    {
                        Id_concepto = Convert.ToInt32(dr["id_concepto"]),
                        Nombre_concepto = dr["nombre_concepto"].ToString(),
                        Monto_normal = Convert.ToDouble(dr["monto_normal"]),
                        Monto_retardo = Convert.ToDouble(dr["monto_retardo"]),
                        Fecha_limite = dr["fecha_limite"] == DBNull.Value
                                        ? (DateTime?)null
                                        : Convert.ToDateTime(dr["fecha_limite"]),
                        Tipo_concepto = dr["tipo_concepto"].ToString()
                    });
                }
            }

            return lista;
        }

        // INSERTAR
        public int InsertarConcepto(Concepto c)
        {
            string sql = @"INSERT INTO concepto
                          (nombre_concepto,monto_normal,monto_retardo,fecha_limite,tipo_concepto)
                          VALUES
                          (@nombre,@normal,@retardo,@fecha,@tipo)";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nombre", c.Nombre_concepto);
                cmd.Parameters.AddWithValue("@normal", c.Monto_normal);
                cmd.Parameters.AddWithValue("@retardo", c.Monto_retardo);

                if (c.Fecha_limite.HasValue)
                    cmd.Parameters.AddWithValue("@fecha", c.Fecha_limite.Value);
                else
                    cmd.Parameters.AddWithValue("@fecha", DBNull.Value);

                cmd.Parameters.AddWithValue("@tipo", c.Tipo_concepto);

                return cmd.ExecuteNonQuery();
            }
        }

        // ACTUALIZAR
        public int ActualizarConcepto(Concepto c)
        {
            string sql = @"UPDATE concepto
                          SET nombre_concepto=@nombre,
                              monto_normal=@normal,
                              monto_retardo=@retardo,
                              fecha_limite=@fecha,
                              tipo_concepto=@tipo
                          WHERE id_concepto=@id";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", c.Id_concepto);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre_concepto);
                cmd.Parameters.AddWithValue("@normal", c.Monto_normal);
                cmd.Parameters.AddWithValue("@retardo", c.Monto_retardo);

                if (c.Fecha_limite.HasValue)
                    cmd.Parameters.AddWithValue("@fecha", c.Fecha_limite.Value);
                else
                    cmd.Parameters.AddWithValue("@fecha", DBNull.Value);

                cmd.Parameters.AddWithValue("@tipo", c.Tipo_concepto);

                return cmd.ExecuteNonQuery();
            }
        }

        // ELIMINAR
        public int EliminarConcepto(int id)
        {
            string sql = "DELETE FROM concepto WHERE id_concepto=@id";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}