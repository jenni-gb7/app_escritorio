using System;

namespace AppSCC.modelo
{
    public class Pago
    {
        public int IdPago { get; set; }
        public string ContribuyenteExterno { get; set; }
        public double Total { get; set; }
        public int IdCiudadano { get; set; }
        public int IdConcepto { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
