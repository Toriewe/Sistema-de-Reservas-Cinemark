using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwClientesUbigeo
{
    public int CodigoCliente { get; set; }

    public string NomCliente { get; set; } = null!;

    public string ApellCliente { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string? Sexo { get; set; }

    public string? TelCliente { get; set; }

    public string? CorreoCliente { get; set; }

    public DateOnly? FechaNaciCliente { get; set; }

    public string CodigoUbigeo { get; set; } = null!;

    public string Departamento { get; set; } = null!;

    public string Provincia { get; set; } = null!;

    public string Distrito { get; set; } = null!;
}
