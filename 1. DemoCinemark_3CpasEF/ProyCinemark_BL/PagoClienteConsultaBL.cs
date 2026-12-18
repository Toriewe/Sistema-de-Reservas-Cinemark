using System;
using System.Collections.Generic;
using System.Text;
using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class PagoClienteConsultaBL
    {
        private readonly PagoClienteConsultaADO _pagoADO =
            new PagoClienteConsultaADO();

        public List<PagoClienteConsultaBE> ConsultarPagosCliente(
            int codigoCliente,
            DateTime fechaDesde,
            DateTime fechaHasta)
        {
            if (codigoCliente <= 0)
                throw new ArgumentException(
                    "Ingresa un código de cliente válido.");

            if (fechaDesde.Date > fechaHasta.Date)
                throw new ArgumentException(
                    "La fecha inicial no puede ser posterior a la fecha final.");

            return _pagoADO.ConsultarPagosCliente(
                codigoCliente,
                fechaDesde,
                fechaHasta);
        }
    }
}
