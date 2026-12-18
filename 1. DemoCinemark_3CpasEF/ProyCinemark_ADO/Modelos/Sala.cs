using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Sala
{
    public int CodigoSede { get; set; }

    public int CodigoSala { get; set; }

    public string CodigoEstadoSala { get; set; } = null!;

    public string? Categoria { get; set; }

    public int CapacidadTotal { get; set; }

    public virtual ICollection<Asiento> Asientos { get; set; } = new List<Asiento>();

    public virtual EstadoSala CodigoEstadoSalaNavigation { get; set; } = null!;

    public virtual Sede CodigoSedeNavigation { get; set; } = null!;

    public virtual ICollection<Funcion> Funcions { get; set; } = new List<Funcion>();
}
