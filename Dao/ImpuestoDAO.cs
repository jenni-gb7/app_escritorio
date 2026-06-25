using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    internal class ImpuestoDAO
    {
        private readonly Conexion cn = new Conexion();

        // Método genérico: recibe el tipo de concepto y devuelve la lista
        private List<Concepto> ListarPorTipo(string tipo)
        {
            List<Concepto> lista = new List<Concepto>();
            string sql = "SELECT * FROM concepto WHERE tipo_concepto = @tipo";

            try
            {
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
                                Tipo_concepto = dr.GetString("tipo_concepto"),
                                Monto_normal = dr.GetDouble("monto_normal"),
                                Monto_retardo = dr.GetDouble("monto_retardo"),
                                Fecha_limite = dr.IsDBNull(dr.GetOrdinal("fecha_limite"))
                                               ? (DateTime?)null
                                               : dr.GetDateTime("fecha_limite")
                            });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en ImpuestoDAO.ListarPorTipo: " + e.Message);
            }

            return lista;
        }

        // Método específico para impuestos
        public List<Concepto> ListarImpuestos() => ListarPorTipo("IMPUESTO");

        // Inserta un nuevo pago con ciudadano fijo "VENDEDOR AMBULANTE / FORÁNEO"

        public void RegistrarAmbulante(string nombreVendedor, int idConcepto, double monto, double total)
        {
            string sql = @"
        INSERT INTO pago
        (
            id_ciudadano,
            id_concepto,
            total,
            contribuyente_externo,
            fecha_hora
        )
        VALUES
        (
            @id_ciudadano,
            @id_concepto,
            @total,
            @contribuyente_externo,
            @fecha_hora
        )";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    // Id del ciudadano "VENDEDOR AMBULANTE / FORÁNEO"
                    cmd.Parameters.AddWithValue("@id_ciudadano", 13);

                    cmd.Parameters.AddWithValue("@id_concepto", idConcepto);
                    cmd.Parameters.AddWithValue("@total", total);

                    cmd.Parameters.AddWithValue(
                        "@contribuyente_externo",
                        nombreVendedor
                    );

                    cmd.Parameters.AddWithValue(
                        "@fecha_hora",
                        DateTime.Now
                    );

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}
