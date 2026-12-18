using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwFuncione
{
    public int CodigoFuncion { get; set; }

    public string NomPelicula { get; set; } = null!;

    public string NomSede { get; set; } = null!;

    public int CodigoSala { get; set; }

    public string TipoProyeccion { get; set; } = null!;

    public DateOnly FechaFuncion { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }
}
