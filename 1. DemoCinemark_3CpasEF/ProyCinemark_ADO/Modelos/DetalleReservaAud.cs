using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class DetalleReservaAud
{
    public long IdDetalleOperacion { get; set; }

    public int CodigoReserva { get; set; }

    public int CodigoAsiento { get; set; }

    public decimal PrecioAsiento { get; set; }

    public byte CodigoTipoReserva { get; set; }

    public string Accion { get; set; } = null!;

    public DateTime FechaAccion { get; set; }
}
