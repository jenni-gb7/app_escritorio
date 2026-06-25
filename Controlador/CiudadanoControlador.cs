using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class CiudadanoControlador
    {
        private readonly CiudadanoDAO dao = new CiudadanoDAO();

        // Obtener ciudadano por ID
        public Ciudadano ObtenerPorId(int id)
        {
            return dao.BuscarPorId(id);
        }

        // Obtener ciudadano por nombre
        public Ciudadano ObtenerPorNombre(string nombre)
        {
            return dao.BuscarPorNombre(nombre);
        }

        // Listar ciudadanos por inicial (para autocompletado en TextBox)
        public List<string> ListarPorInicial(string inicial)
        {
            return dao.ListarPorInicial(inicial);
        }
    }
}
