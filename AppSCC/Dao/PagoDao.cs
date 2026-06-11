using AppSCC.modelo;
using AppSCC.configuracion;
using MySql.Data.MySqlClient;
using System;

namespace AppSCC.Dao
{
    public class PagoDao
    {
        public void RegistrarPago(Pago pago)
        {
            Conexion cn = new Conexion();
            using (var con = cn.ObtenerConexion())
            {
                con.Open();
                string sql = "INSERT INTO pago (contribuyente_externo, total, id_ciudadano, id_concepto, fecha_hora) VALUES (@ext, @total, @ciudadano, @concepto, @fecha)";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ext", pago.ContribuyenteExterno);
                    cmd.Parameters.AddWithValue("@total", pago.Total);
                    cmd.Parameters.AddWithValue("@ciudadano", pago.IdCiudadano);
                    cmd.Parameters.AddWithValue("@concepto", pago.IdConcepto);
                    cmd.Parameters.AddWithValue("@fecha", pago.FechaHora);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
