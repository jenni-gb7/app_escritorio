using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class PagoControlador
    {
        private readonly PagoDAO dao = new PagoDAO();

        public bool RegistrarPago(
            int idCiudadano,
            int idConcepto,
            double total,
            string contribuyenteExterno = null)
        {
            return dao.RegistrarPago(
                idCiudadano,
                idConcepto,
                total,
                contribuyenteExterno);
        }

        public List<PagoHistorial> ObtenerHistorialPagos()
        {
            return dao.ObtenerHistorialPagos();
        }

        public List<PagoHistorial> FiltrarPagos(string concepto, string nombre)
        {
            return dao.FiltrarPagos(concepto, nombre);
        }
    }
}