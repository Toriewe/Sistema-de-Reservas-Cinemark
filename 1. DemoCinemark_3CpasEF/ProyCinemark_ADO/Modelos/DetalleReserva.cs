using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class DetalleReserva
{
    public int CodigoReserva { get; set; }

    public int CodigoAsiento { get; set; }

    public decimal PrecioAsiento { get; set; }

    public byte CodigoTipoReserva { get; set; }

    public virtual Asiento CodigoAsientoNavigation { get; set; } = null!;

    public virtual Reserva CodigoReservaNavigation { get; set; } = null!;

    public virtual TipoReserva CodigoTipoReservaNavigation { get; set; } = null!;
}
