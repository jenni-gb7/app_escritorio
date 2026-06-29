using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    public class TicketPagoControlador
    {
        TicketPagoDAO dao = new TicketPagoDAO();

        public TicketPago ObtenerTicket(int idPago)
        {
            return dao.ObtenerTicket(idPago);
        }
    }
}