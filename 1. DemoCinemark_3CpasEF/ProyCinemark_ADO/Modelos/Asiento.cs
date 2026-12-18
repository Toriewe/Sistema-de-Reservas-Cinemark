using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Asiento
{
    public int CodigoAsiento { get; set; }

    public int CodigoSede { get; set; }

    public int CodigoSala { get; set; }

    public int NumeroFila { get; set; }

    public int NumeroColumna { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual Sala Sala { get; set; } = null!;
}
