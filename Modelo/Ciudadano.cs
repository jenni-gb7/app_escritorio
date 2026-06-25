using System;

namespace WinFormsScc.Modelo
{
    public class Ciudadano
    {
        // Propiedades
        public int Id_ciudadano { get; set; }
        public string Nombre { get; set; }

        // Constructor vacío
        public Ciudadano() { }

        // Constructor con parámetros
        public Ciudadano(int id, string nombre)
        {
            Id_ciudadano = id;
            Nombre = nombre;
        }
    }
}
