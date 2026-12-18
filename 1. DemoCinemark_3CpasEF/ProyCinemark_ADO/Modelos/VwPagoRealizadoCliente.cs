using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwPagoRealizadoCliente
{
    public int CodigoReserva { get; set; }

    public int CodigoCliente { get; set; }

    public string NomCliente { get; set; } = null!;

    public string ApellCliente { get; set; } = null!;

    public string NombrePago { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public decimal MontoPagado { get; set; }

    public byte EstadoPago { get; set; }
}
