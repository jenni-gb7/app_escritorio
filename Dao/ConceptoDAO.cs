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

        public List<Concepto> ListarConceptos()
        {
            List<Concepto> lista = new List<Concepto>();

            string sql = "SELECT * FROM concepto ORDER BY nombre_concepto";

            using (MySqlConnection con = cn.AbrirConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    lista.Add(new Concepto
                    {
                        Id_concepto = Convert.ToInt32(dr["id_concepto"]),
                        Nombre_concepto = dr["nombre_concepto"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}