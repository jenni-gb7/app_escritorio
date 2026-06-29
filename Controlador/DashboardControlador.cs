using System.Collections.Generic;
using WinFormsScc.DAO;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    public class DashboardControlador
    {
        private DashboardDAO dashboardDAO;

        public DashboardControlador()
        {
            dashboardDAO = new DashboardDAO();
        }

        public List<Dashboard> ObtenerDashboard()
        {
            return dashboardDAO.ObtenerDashboard();
        }
    }
}