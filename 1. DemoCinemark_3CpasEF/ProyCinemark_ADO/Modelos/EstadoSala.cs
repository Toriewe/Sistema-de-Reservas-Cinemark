using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class EstadoSala
{
    public string CodigoEstadoSala { get; set; } = null!;

    public string NombreEstado { get; set; } = null!;

    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
