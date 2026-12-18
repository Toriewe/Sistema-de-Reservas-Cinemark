using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class CanalVentum
{
    public string CodigoCanalVenta { get; set; } = null!;

    public string NombreCanal { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
