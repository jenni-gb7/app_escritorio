using System.Collections.Generic;
using WinFormsScc.Modelo;
using WinFormsScc.DAO;

namespace WinFormsScc.Controlador
{
    internal class ControladorDashboard
    {
        private readonly EstadisticaDAO dao;

        public ControladorDashboard()
        {
            dao = new EstadisticaDAO();
        }

        public List<Concepto> ObtenerDatos()
        {
            return dao.Listar();
        }
    }
}
