using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class ReservaAud
{
    public int IdOperacion { get; set; }

    public int? CodigoReserva { get; set; }

    public string? CodigoCanalVenta { get; set; }

    public int? CodigoCliente { get; set; }

    public int? CodigoFuncion { get; set; }

    public DateTime? FechaReserva { get; set; }

    public byte? EstadoReserva { get; set; }

    public decimal? MontoTotal { get; set; }

    public string Accion { get; set; } = null!;

    public DateTime FechaAccion { get; set; }
}
