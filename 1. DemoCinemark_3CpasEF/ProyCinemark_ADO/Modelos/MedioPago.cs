using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class MedioPago
{
    public string CodigoMedioPago { get; set; } = null!;

    public string NombrePago { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
