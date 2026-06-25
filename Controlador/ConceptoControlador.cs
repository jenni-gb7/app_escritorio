using System.Collections.Generic;
using WinFormsScc.Dao;
using WinFormsScc.Modelo;

namespace WinFormsScc.Controlador
{
    internal class ConceptoControlador
    {
        private readonly ConceptoDAO dao = new ConceptoDAO();

        public List<Concepto> ListarConceptos()
        {
            return dao.ListarConceptos();
        }
    }
}