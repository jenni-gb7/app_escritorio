using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class CooperacionControlador
    {
        private readonly CooperacionDAO dao = new CooperacionDAO();

        // Devuelve la lista de cooperaciones para el formulario
        public List<Concepto> ObtenerCooperaciones()
        {
            return dao.ListarCooperaciones();
        }

        // Registra un nuevo pago de cooperación
        public void RegistrarPagoCooperacion(int idCiudadano, int idConcepto, double monto, double total)
        {
            dao.RegistrarCooperacion(idCiudadano, idConcepto, monto, total);
        }
    }
}
