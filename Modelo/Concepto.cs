using System;

namespace WinFormsScc.Modelo
{
    public class Concepto
    {
        public int Id_concepto { get; set; }
        public string Nombre_concepto { get; set; }
        public double Monto_normal { get; set; }
        public double Monto_retardo { get; set; }
        public DateTime? Fecha_limite { get; set; }
        public string Tipo_concepto { get; set; }

        public int Pagaron { get; set; }
        public double TotalRecaudado { get; set; }

        public override string ToString()
        {
            return Nombre_concepto;
        }
    }
}
