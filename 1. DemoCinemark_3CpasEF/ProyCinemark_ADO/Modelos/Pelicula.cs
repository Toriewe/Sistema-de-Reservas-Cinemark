using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Pelicula
{
    public int CodigoPelicula { get; set; }

    public int CodigoGenero { get; set; }

    public string NomPelicula { get; set; } = null!;

    public byte Clasificacion { get; set; }

    public DateOnly? FechaEstreno { get; set; }

    public string? Resumen { get; set; }

    public short DuracionPeliMin { get; set; }

    public bool Estado { get; set; }

    public virtual Genero CodigoGeneroNavigation { get; set; } = null!;

    public virtual ICollection<Funcion> Funcions { get; set; } = new List<Funcion>();
}
