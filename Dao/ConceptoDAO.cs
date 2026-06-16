using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.DAO
{
    internal class ConceptoDAO
    {
        private readonly Conexion cn = new Conexion();

        // Filtra solo conceptos de tipo Cooperación
        public List<Concepto> ListarCooperaciones()
        {
            List<Concepto> lista = new List<Concepto>();
            string sql = "SELECT * FROM concepto WHERE tipo_concepto = 'Cooperacion'";

            try
            {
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
                            Tipo_concepto = dr.GetString("tipo_concepto"),
                            Monto_normal = dr.GetDouble("monto_normal")
                        });
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en ConceptoDAO.ListarCooperaciones: " + e.Message);
            }

            return lista;
        }
    }
}
