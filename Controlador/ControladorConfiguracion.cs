using System;
using System.Collections.Generic;
using WinFormsScc.Modelo;
using WinFormsScc.Dao;

namespace WinFormsScc.Controlador
{
    internal class ControladorConfiguracion
    {
        private readonly ConfiguracionDAO configDAO;

        public ControladorConfiguracion()
        {
            configDAO = new ConfiguracionDAO();
        }

        public List<Concepto> ListarFestividades()
        {
            return configDAO.ListarFestividades();
        }

        public bool ActualizarCuotas(int idConcepto, double montoNormal, double montoRetardo)
        {
            try
            {
                configDAO.ActualizarCuotas(idConcepto, montoNormal, montoRetardo);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public bool InsertarFestividad(string nombre, double montoNormal, double montoRetardo)
        {
            return configDAO.InsertarFestividad(nombre, montoNormal, montoRetardo) > 0;
        }

        public bool EliminarFestividad(int idFiesta)
        {
            return configDAO.EliminarFestividad(idFiesta) > 0;
        }
    }
}