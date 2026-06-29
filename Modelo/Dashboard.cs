namespace WinFormsScc.Modelo
{
    public class Dashboard
    {
        public string Categoria { get; set; }

        public string Concepto { get; set; }

        public decimal TotalRecaudado { get; set; }

        public int Transacciones { get; set; }

        public int Pagaron { get; set; }

        public int Pendientes { get; set; }

        public bool EsImpuesto { get; set; }

        public decimal MontoNormal { get; set; }

        public decimal MontoRetardo { get; set; }
    }
}