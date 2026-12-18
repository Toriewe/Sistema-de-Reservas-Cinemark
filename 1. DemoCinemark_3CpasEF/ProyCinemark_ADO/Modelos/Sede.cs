using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Sede
{
    public int CodigoSede { get; set; }

    public string CodigoUbigeo { get; set; } = null!;

    public string NomSede { get; set; } = null!;

    public string DireccionSede { get; set; } = null!;

    public string? TelSede { get; set; }

    public bool Estado { get; set; }

    public virtual Ubigeo CodigoUbigeoNavigation { get; set; } = null!;

    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
