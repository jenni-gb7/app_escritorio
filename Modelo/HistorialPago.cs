using System;

namespace WinFormsScc.Modelo
{
    public class HistorialPago
    {
        // Propiedades
        public int IdPago { get; set; }
        public string NombreFiesta { get; set; }
        public string NombreCiudadano { get; set; }
        public double Monto { get; set; }
        public string Fecha { get; set; }

        // Constructor vacío
        public HistorialPago() { }

        // Constructor con parámetros
        public HistorialPago(int idPago, string nombreFiesta, string nombreCiudadano, double monto, string fecha)
        {
            IdPago = idPago;
            NombreFiesta = nombreFiesta;
            NombreCiudadano = nombreCiudadano;
            Monto = monto;
            Fecha = fecha;
        }
    }
}
