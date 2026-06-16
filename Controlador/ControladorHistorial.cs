using System;
using System.Collections.Generic;
using WinFormsScc.Modelo;
using WinFormsScc.DAO;

namespace WinFormsScc.Controlador
{
    internal class ControladorHistorial
    {
        private readonly HistorialDAO hdao;
        private readonly EstadisticaDAO edao;

        public ControladorHistorial()
        {
            hdao = new HistorialDAO();
            edao = new EstadisticaDAO();
        }

        // Método para obtener pagos filtrados por fiesta y ciudadano
        public List<HistorialPago> ObtenerPagos(string idFiesta, string nombreCiudadano)
        {
            return hdao.Listar(idFiesta, nombreCiudadano);
        }

        // Método para obtener todas las festividades
        public List<Concepto> ObtenerFestividades()
        {
            return edao.Listar();
        }
    }
}
