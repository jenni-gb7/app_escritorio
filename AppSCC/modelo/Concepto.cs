using System;

namespace AppSCC.modelo
{
    public class Concepto
    {
        public int IdConcepto { get; set; }
        public string NombreConcepto { get; set; }
        public double MontoNormal { get; set; }
        public double MontoRetardo { get; set; }
        public DateTime? FechaLimite { get; set; }
        public string TipoConcepto { get; set; }
    }
}
