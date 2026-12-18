using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Cliente
{
    public int CodigoCliente { get; set; }

    public string CodigoUbigeo { get; set; } = null!;

    public string NomCliente { get; set; } = null!;

    public string ApellCliente { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string? CorreoCliente { get; set; }

    public string? TelCliente { get; set; }

    public DateOnly? FechaNaciCliente { get; set; }

    public string? Sexo { get; set; }

    public bool Estado { get; set; }

    public virtual Ubigeo CodigoUbigeoNavigation { get; set; } = null!;

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
