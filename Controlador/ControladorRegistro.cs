using System;
using System.Collections.Generic;
using WinFormsScc.DAO;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class ControladorRegistro
    {
        private CiudadanoDAO cdao = new CiudadanoDAO();
        private EstadisticaDAO edao = new EstadisticaDAO();
        private PagoDAO pdao = new PagoDAO();

        public List<Concepto> ObtenerConceptosCooperacion()
        {
            return edao.ListarPorTipo("COOPERACION");
        }

        public (bool, string) RegistrarPago(int idConcepto, int idCiudadano, double monto)
        {
            var ciudadano = cdao.BuscarPorId(idCiudadano);

            if (ciudadano == null)
                return (false, "El ciudadano no existe.");

            if (pdao.ExistePago(idConcepto, idCiudadano))
                return (false, "Ya pagó este concepto.");

            int id = pdao.RegistrarPago(idConcepto, idCiudadano, monto, null);

            return id > 0
                ? (true, "Pago registrado correctamente")
                : (false, "Error al registrar pago");
        }
    }
}