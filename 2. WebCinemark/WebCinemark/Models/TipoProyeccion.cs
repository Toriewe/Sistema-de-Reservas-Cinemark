using System;
using System.Collections.Generic;

namespace WebCinemark.Models;

public partial class TipoProyeccion
{
    public string CodigoTipoProyeccion { get; set; } = null!;

    public string NombreTipo { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Funcion> Funcions { get; set; } = new List<Funcion>();
}
