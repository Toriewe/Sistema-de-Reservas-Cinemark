using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwSalasSede
{
    public int CodigoSede { get; set; }

    public string NomSede { get; set; } = null!;

    public int CodigoSala { get; set; }

    public string? Categoria { get; set; }

    public int CapacidadTotal { get; set; }

    public string NombreEstado { get; set; } = null!;

    public string CodigoUbigeo { get; set; } = null!;

    public string Departamento { get; set; } = null!;

    public string Provincia { get; set; } = null!;

    public string Distrito { get; set; } = null!;
}
