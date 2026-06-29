using MySql.Data.MySqlClient;
using System;
using WinFormsScc.Configuracion;
using WinFormsScc.Modelo;

namespace WinFormsScc.Dao
{
    public class TicketPagoDAO
    {
        Conexion conexion = new Conexion();

        public TicketPago ObtenerTicket(int idPago)
        {
            TicketPago ticket = new TicketPago();

            string sql = @"
            SELECT
                p.id_pago,
                DATE_FORMAT(p.fecha,'%d/%m/%Y') fecha,
                DATE_FORMAT(p.fecha,'%h:%i %p') hora,
                c.nombre_ciudadano,
                co.nombre_concepto,
                p.total,
                u.usuario
            FROM pago p
            INNER JOIN ciudadano c
                ON c.id_ciudadano=p.id_ciudadano
            INNER JOIN concepto co
                ON co.id_concepto=p.id_concepto
            INNER JOIN usuario u
                ON u.id_usuario=p.id_usuario
            WHERE p.id_pago=@id";

            using (MySqlConnection cn = conexion.AbrirConexion())
            {
                MySqlCommand cmd = new MySqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@id", idPago);

                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    ticket.Folio = Convert.ToInt32(dr["id_pago"]);
                    ticket.Fecha = dr["fecha"].ToString();
                    ticket.Hora = dr["hora"].ToString();
                    ticket.Contribuyente = dr["nombre_ciudadano"].ToString();
                    ticket.Concepto = dr["nombre_concepto"].ToString();
                    ticket.Total = Convert.ToDouble(dr["total"]);
                    ticket.Usuario = dr["usuario"].ToString();
                }
            }

            return ticket;
        }
    }
}