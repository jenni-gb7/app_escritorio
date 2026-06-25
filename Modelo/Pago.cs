namespace WinFormsScc.Modelo
{
    internal class Pago
    {
        public int Id_pago { get; set; }
        public int Id_ciudadano { get; set; }
        public int Id_concepto { get; set; }
        public double Total { get; set; }
        public string Contribuyente_externo { get; set; }
        public System.DateTime Fecha_hora { get; set; }
    }
}
