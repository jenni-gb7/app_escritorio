using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace WinFormsScc.Configuracion
{
    internal class Conexion
    {
        private MySqlConnection conexion;

        public Conexion()
        {
            // Ajusta los valores según tu base de datos
            string cadenaConexion = "Server=localhost;Database=sccsc;User ID=root;Password=1234;SslMode=none;";
            conexion = new MySqlConnection(cadenaConexion);
        }

        // Abrir conexión
        public MySqlConnection AbrirConexion()
        {
            if (conexion.State == ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        // Cerrar conexión
        public void CerrarConexion()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
        }
    }
}
