using AppSCC.Dao;
using AppSCC.modelo;
using System;

namespace AppSCC.controlador
{
    public class PagoControlador
    {
        // Para impuestos: se permite registrar aunque el ciudadano no exista
        public void ConfirmarPagoImpuesto(string nombreVendedor, string nombreCiudadano, int idConcepto)
        {
            CiudadanoDao ciudadanoDao = new CiudadanoDao();
            Ciudadano ciudadano = ciudadanoDao.BuscarPorNombre(nombreCiudadano);

            int idCiudadano = ciudadano != null ? ciudadano.IdCiudadano : 0; // si no existe, se guarda 0

            ConceptoDao conceptoDao = new ConceptoDao();
            Concepto concepto = conceptoDao.ObtenerConceptoPorId(idConcepto);

            double monto = concepto.FechaLimite.HasValue && DateTime.Now.Date > concepto.FechaLimite.Value.Date
                ? concepto.MontoRetardo
                : concepto.MontoNormal;

            Pago pago = new Pago
            {
                ContribuyenteExterno = nombreVendedor,
                Total = monto,
                IdCiudadano = idCiudadano,
                IdConcepto = concepto.IdConcepto,
                FechaHora = DateTime.Now
            };

            new PagoDao().RegistrarPago(pago);
        }

        // Para cooperaciones y servicios: solo si el ciudadano existe
        public void ConfirmarPagoCiudadano(string nombreCiudadano, int idConcepto)
        {
            CiudadanoDao ciudadanoDao = new CiudadanoDao();
            Ciudadano ciudadano = ciudadanoDao.BuscarPorNombre(nombreCiudadano);
            if (ciudadano == null)
                throw new Exception("El ciudadano no existe en la base de datos.");

            ConceptoDao conceptoDao = new ConceptoDao();
            Concepto concepto = conceptoDao.ObtenerConceptoPorId(idConcepto);

            double monto = concepto.FechaLimite.HasValue && DateTime.Now.Date > concepto.FechaLimite.Value.Date
                ? concepto.MontoRetardo
                : concepto.MontoNormal;

            Pago pago = new Pago
            {
                ContribuyenteExterno = "", // no aplica vendedor externo
                Total = monto,
                IdCiudadano = ciudadano.IdCiudadano,
                IdConcepto = concepto.IdConcepto,
                FechaHora = DateTime.Now
            };

            new PagoDao().RegistrarPago(pago);
        }
    }
}
