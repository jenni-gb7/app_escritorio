using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class PagoControlador
    {
        private readonly PagoDAO dao = new PagoDAO();

        // Registrar un pago
        public void RegistrarPago(int idCiudadano, int idConcepto, double total, string contribuyenteExterno = null)
        {
            dao.RegistrarPago(idCiudadano, idConcepto, total, contribuyenteExterno);
        }

        // Obtener lista de pagos
        public List<PagoHistorial> ObtenerHistorialPagos()
        {
            return dao.ObtenerHistorialPagos();
        }


    }
}
