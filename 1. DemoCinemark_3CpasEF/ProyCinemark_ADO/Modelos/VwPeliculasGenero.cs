using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwPeliculasGenero
{
    public int CodigoPelicula { get; set; }

    public string NomPelicula { get; set; } = null!;

    public string TipoGenero { get; set; } = null!;

    public byte Clasificacion { get; set; }

    public string? NombreClasificacion { get; set; }

    public DateOnly? FechaEstreno { get; set; }

    public short DuracionPeliMin { get; set; }

    public string? Resumen { get; set; }
}
