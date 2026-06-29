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

        public bool EliminarConcepto(int id)
        {
            return dao.EliminarConcepto(id) > 0;
        }

        public bool InsertarConcepto(Concepto concepto)
        {
            return dao.InsertarConcepto(concepto) > 0;
        }

        public bool ActualizarConcepto(Concepto concepto)
        {
            return dao.ActualizarConcepto(concepto) > 0;
        }
    }
}