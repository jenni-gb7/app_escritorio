using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using WinFormsScc.Modelo;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class ConfiguracionDAO
    {
        private Conexion cn = new Conexion();

        // Listar todas las festividades
        public List<Concepto> ListarFestividades()
        {
            List<Concepto> lista = new List<Concepto>();

            string sql = "SELECT id_fiesta, nombre_fiesta, monto_normal, monto_retardo FROM fiesta ORDER BY id_fiesta ASC";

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
                                    IdConcepto = dr.GetInt32("id_fiesta"),
                                    NombreConcepto = dr.GetString("nombre_fiesta"),
                                    MontoNormal = dr.GetDouble("monto_normal"),
                                    MontoRetardo = dr.GetDouble("monto_retardo")
                                };
                                lista.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error al listar festividades en ConfiguracionDAO: " + e.Message);
            }

            return lista;
        }

        // Actualizar cuotas de una festividad
        public int ActualizarCuotas(int idFiesta, double montoNormal, double montoRetardo)
        {
            string sql = "UPDATE fiesta SET monto_normal = @montoNormal, monto_retardo = @montoRetardo WHERE id_fiesta = @idFiesta";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@montoNormal", montoNormal);
                        cmd.Parameters.AddWithValue("@montoRetardo", montoRetardo);
                        cmd.Parameters.AddWithValue("@idFiesta", idFiesta);

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error al actualizar cuotas en ConfiguracionDAO: " + e.Message);
                return 0;
            }
        }
    }
}
