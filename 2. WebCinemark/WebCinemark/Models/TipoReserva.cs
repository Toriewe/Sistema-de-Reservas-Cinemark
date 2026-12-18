using System;
using System.Collections.Generic;

namespace WebCinemark.Models;

public partial class TipoReserva
{
    public byte CodigoTipoReserva { get; set; }

    public string NombreTipo { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();
}
