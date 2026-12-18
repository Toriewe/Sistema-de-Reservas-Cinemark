using System;
using System.Collections.Generic;

namespace WebCinemark.Models;

public partial class MedioPago
{
    public string CodigoMedioPago { get; set; } = null!;

    public string NombrePago { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
