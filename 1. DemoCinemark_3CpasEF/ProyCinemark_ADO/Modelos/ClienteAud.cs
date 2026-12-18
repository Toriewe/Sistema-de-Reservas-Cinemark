using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class ClienteAud
{
    public int IdOperacion { get; set; }

    public int? CodigoCliente { get; set; }

    public string? CodigoUbigeo { get; set; }

    public string? NomCliente { get; set; }

    public string? ApellCliente { get; set; }

    public string? Dni { get; set; }

    public string? CorreoCliente { get; set; }

    public string? TelCliente { get; set; }

    public DateOnly? FechaNaciCliente { get; set; }

    public string? Sexo { get; set; }

    public string Accion { get; set; } = null!;

    public DateTime FechaAccion { get; set; }
}
