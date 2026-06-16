using System;
using System.Collections.Generic;
using WinFormsScc.Modelo;
using WinFormsScc.DAO;

namespace WinFormsScc.Controlador
{
    internal class ControladorConfiguracion
    {
        private readonly ConfiguracionDAO configDAO;

        public ControladorConfiguracion()
        {
            configDAO = new ConfiguracionDAO();
        }

        // Método para listar todas las festividades
        public List<Concepto> ListarFestividades()
        {
            return configDAO.ListarFestividades();
        }

        // Método para actualizar cuotas
        public bool ActualizarCuotas(int idConcepto, double montoNormal, double montoRetardo)
        {
            try
            {
                configDAO.ActualizarCuotas(idConcepto, montoNormal, montoRetardo);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar cuotas: " + ex.Message);
                return false;
            }
        }
    }
}
