using AppSCC.Dao;
using AppSCC.modelo;
using System.Collections.Generic;

namespace AppSCC.controlador
{
    public class HistorialControlador
    {
        private HistorialDao historialDao = new HistorialDao();

        public List<HistorialPago> ObtenerHistorialCompleto()
        {
            return historialDao.ObtenerTodos();
        }

        public List<HistorialPago> FiltrarPorConcepto(string concepto)
        {
            return historialDao.FiltrarPorConcepto(concepto);
        }

        public List<HistorialPago> FiltrarPorNombre(string nombre)
        {
            return historialDao.FiltrarPorNombre(nombre);
        }
    }
}
