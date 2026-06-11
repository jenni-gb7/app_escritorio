using System;

namespace AppSCC.modelo
{
    public class HistorialPago
    {
        public int IdPago { get; set; }
        public string Concepto { get; set; }
        public string Nombre { get; set; } 
        public double Cantidad { get; set; }
        public DateTime Fecha { get; set; }
    }
}
