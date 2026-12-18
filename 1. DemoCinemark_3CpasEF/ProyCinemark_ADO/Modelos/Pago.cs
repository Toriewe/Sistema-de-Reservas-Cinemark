using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Pago
{
    public int CodigoReserva { get; set; }

    public string CodigoMedioPago { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public decimal MontoPagado { get; set; }

    public byte EstadoPago { get; set; }

    public virtual MedioPago CodigoMedioPagoNavigation { get; set; } = null!;

    public virtual Reserva CodigoReservaNavigation { get; set; } = null!;
}
