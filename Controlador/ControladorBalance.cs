using System;
using System.Collections.Generic;
using WinFormsScc.Modelo;
using WinFormsScc.DAO;

namespace WinFormsScc.Controlador
{
    internal class ControladorBalance
    {
        private BalanceDAO dao;

        public ControladorBalance()
        {
            dao = new BalanceDAO();
        }

        // Método para obtener el balance completo
        public List<Concepto> ObtenerBalance()
        {
            return dao.ObtenerBalanceCompleto();
        }

        // Método para calcular el gran total
        public double CalcularGranTotal()
        {
            double sumaCajaTotal = 0;
            List<Concepto> listaBalance = dao.ObtenerBalanceCompleto();

            foreach (Concepto c in listaBalance)
            {
                sumaCajaTotal += c.TotalRecaudado;
            }

            return sumaCajaTotal;
        }
    }
}
