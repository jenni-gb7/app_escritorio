using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class ServicioControlador
    {
        private readonly ServicioDAO dao = new ServicioDAO();

        // Devuelve la lista de servicios para el formulario
        public List<Concepto> ObtenerServicios()
        {
            return dao.ListarServicios();
        }

        // Registra un nuevo pago de servicio
        public void RegistrarPagoServicio(int idCiudadano, int idConcepto, double monto, double total)
        {
            dao.RegistrarServicio(idCiudadano, idConcepto, monto, total);
        }
    }
}
