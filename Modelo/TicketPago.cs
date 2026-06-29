namespace WinFormsScc.Modelo
{
    public class TicketPago
    {
        public int Folio { get; set; }

        public string Fecha { get; set; }

        public string Hora { get; set; }

        public string Contribuyente { get; set; }

        public string Concepto { get; set; }

        public double Total { get; set; }

        public string Usuario { get; set; }
    }
}