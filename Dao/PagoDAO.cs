using System;
using MySql.Data.MySqlClient;
using WinFormsScc.Configuracion;

namespace WinFormsScc.DAO
{
    internal class PagoDAO
    {
        private Conexion cn = new Conexion();

        public int RegistrarPago(int idConcepto, int idCiudadano, double monto, string nombreExterno)
        {
            string sql = @"INSERT INTO pago 
            (id_concepto, id_ciudadano, total, contribuyente_externo, fecha_hora) 
            VALUES (@idConcepto, @idCiudadano, @monto, @nombre, NOW())";

            try
            {
                using (MySqlConnection con = cn.AbrirConexion())
                {
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@idConcepto", idConcepto);
                        cmd.Parameters.AddWithValue("@idCiudadano", idCiudadano);
                        cmd.Parameters.AddWithValue("@monto", monto);

                        cmd.Parameters.AddWithValue("@nombre",
                            string.IsNullOrEmpty(nombreExterno) ? (object)DBNull.Value : nombreExterno);

                        cmd.ExecuteNonQuery();
                        return (int)cmd.LastInsertedId;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error en PagoDAO: " + e.Message);
                return 0;
            }
        }

        public bool ExistePago(int idConcepto, int idCiudadano)
        {
            string sql = "SELECT COUNT(*) FROM pago WHERE id_concepto=@c AND id_ciudadano=@u";

            using (MySqlConnection con = cn.AbrirConexion())
            {
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@c", idConcepto);
                cmd.Parameters.AddWithValue("@u", idCiudadano);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}