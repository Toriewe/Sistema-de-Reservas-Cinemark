using System;
using System.Collections.Generic;

namespace ProyCinemark_ADO.Modelos;

public partial class Reserva
{
    public int CodigoReserva { get; set; }

    public string CodigoCanalVenta { get; set; } = null!;

    public int CodigoCliente { get; set; }

    public int CodigoFuncion { get; set; }

    public DateTime FechaReserva { get; set; }

    public byte EstadoReserva { get; set; }

    public decimal MontoTotal { get; set; }

    public virtual CanalVentum CodigoCanalVentaNavigation { get; set; } = null!;

    public virtual Cliente CodigoClienteNavigation { get; set; } = null!;

    public virtual Funcion CodigoFuncionNavigation { get; set; } = null!;

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual Pago? Pago { get; set; }
}
