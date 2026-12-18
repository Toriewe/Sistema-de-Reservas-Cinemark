using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class VwReservasRealizadum
{
    public int CodigoReserva { get; set; }

    public string NombreCliente { get; set; } = null!;

    public string ApellidoCliente { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string? TelefonoCliente { get; set; }

    public string Pelicula { get; set; } = null!;

    public string? ClasificacionPelicula { get; set; }

    public string GeneroPelicula { get; set; } = null!;

    public DateOnly FechaFuncion { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public string NombreSede { get; set; } = null!;

    public decimal MontoReserva { get; set; }

    public decimal? MontoPago { get; set; }

    public string? EstadoReserva { get; set; }
}
