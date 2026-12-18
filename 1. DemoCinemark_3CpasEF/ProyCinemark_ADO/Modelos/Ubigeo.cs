using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Ubigeo
{
    public string CodigoUbigeo { get; set; } = null!;

    public string Departamento { get; set; } = null!;

    public string Provincia { get; set; } = null!;

    public string Distrito { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

    public virtual ICollection<Sede> Sedes { get; set; } = new List<Sede>();
}
