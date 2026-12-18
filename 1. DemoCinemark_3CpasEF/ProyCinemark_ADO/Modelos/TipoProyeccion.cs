using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class TipoProyeccion
{
    public string CodigoTipoProyeccion { get; set; } = null!;

    public string NombreTipo { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Funcion> Funcions { get; set; } = new List<Funcion>();
}
