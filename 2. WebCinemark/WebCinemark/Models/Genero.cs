using System;
using System.Collections.Generic;

namespace WebCinemark.Models;

public partial class Genero
{
    public int CodigoGenero { get; set; }

    public string TipoGenero { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
}
