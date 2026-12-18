using System;
using System.Collections.Generic;

namespace WebCinemark.Models;

public partial class Funcion
{
    public int CodigoFuncion { get; set; }

    public string CodigoTipoProyeccion { get; set; } = null!;

    public int CodigoSede { get; set; }

    public int CodigoSala { get; set; }

    public int CodigoPelicula { get; set; }

    public DateOnly FechaFuncion { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public bool Estado { get; set; }

    public virtual Pelicula? CodigoPeliculaNavigation { get; set; }

    public virtual TipoProyeccion? CodigoTipoProyeccionNavigation { get; set; }

    public virtual Sala? Sala { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

}
