using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;

namespace ProyCinemark_ADO
{
    public class PagoClienteConsultaADO
    {
        public List<PagoClienteConsultaBE> ConsultarPagosCliente(
            int codigoCliente,
            DateTime fechaDesde,
            DateTime fechaHasta)
        {
            using var db = new IsilContext();

            DateTime inicio = fechaDesde.Date;
            DateTime finExclusivo = fechaHasta.Date.AddDays(1);

            return db.VwPagoRealizadoClientes
                .AsNoTracking()
                .Where(p =>
                    p.CodigoCliente == codigoCliente &&
                    p.FechaPago >= inicio &&
                    p.FechaPago < finExclusivo)
                .OrderBy(p => p.FechaPago)
                .Select(p => new PagoClienteConsultaBE
                {
                    CodigoReserva = p.CodigoReserva,
                    CodigoCliente = p.CodigoCliente,
                    NomCliente = p.NomCliente,
                    ApellCliente = p.ApellCliente,
                    NombrePago = p.NombrePago,
                    FechaPago = p.FechaPago,
                    MontoPagado = p.MontoPagado,
                    EstadoPago = p.EstadoPago
                })
                .ToList();
        }
    }
}
