using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Modelo;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class EstadisticaDAO
    {
        private Conexion cn = new Conexion();

        public List<Concepto> Listar()
        {
            List<Concepto> lista = new List<Concepto>();
            string sql = "SELECT * FROM concepto";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new Concepto
                    {
                        Id_concepto = dr.GetInt32("id_concepto"),
                        Nombre_concepto = dr.GetString("nombre_concepto"),
                        Monto_normal = dr.GetDouble("monto_normal"),
                        Monto_retardo = dr.GetDouble("monto_retardo"),
                        Fecha_limite = dr["fecha_limite"] == DBNull.Value ? null : (DateTime?)dr["fecha_limite"],
                        Tipo_concepto = dr.GetString("tipo_concepto")
                    });
                }
            }
            return lista;
        }

        public List<Concepto> ListarPorTipo(string tipo)
        {
            List<Concepto> lista = new List<Concepto>();
            string sql = "SELECT * FROM concepto WHERE tipo_concepto = @tipo";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@tipo", tipo);
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Concepto
                        {
                            Id_concepto = dr.GetInt32("id_concepto"),
                            Nombre_concepto = dr.GetString("nombre_concepto"),
                            Monto_normal = dr.GetDouble("monto_normal"),
                            Monto_retardo = dr.GetDouble("monto_retardo"),
                            Fecha_limite = dr["fecha_limite"] == DBNull.Value ? null : (DateTime?)dr["fecha_limite"],
                            Tipo_concepto = dr.GetString("tipo_concepto")
                        });
                    }
                }
            }
            return lista;
        }
    }
}
