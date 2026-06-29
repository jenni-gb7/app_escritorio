using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    public class BalanceGeneralControlador
    {
        private readonly BalanceGeneralDAO dao = new BalanceGeneralDAO();

        public double ObtenerTotalDisponible()
        {
            return dao.ObtenerTotalDisponible();
        }

        public List<Concepto> ObtenerBalanceCompleto()
        {
            return dao.ObtenerBalanceCompleto();
        }
    }
}