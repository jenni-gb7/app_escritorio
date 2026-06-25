using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class ImpuestoControlador
    {
        private readonly ImpuestoDAO dao = new ImpuestoDAO();

        // Devuelve la lista de impuestos para el formulario
        public List<Concepto> ObtenerImpuestos()
        {
            return dao.ListarImpuestos();
        }

        // Registra un nuevo pago ambulante
        public void RegistrarPagoAmbulante(string nombreVendedor, int idConcepto, double monto, double total)
        {
            dao.RegistrarAmbulante(nombreVendedor, idConcepto, monto, total);
        }
    }
}
