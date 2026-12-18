using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class PagoClienteConsultaBE
    {
        public int CodigoReserva { get; set; }
        public int CodigoCliente { get; set; }
        public string NomCliente { get; set; } = string.Empty;
        public string ApellCliente { get; set; } = string.Empty;
        public string NombrePago { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
        public byte EstadoPago { get; set; }

        public string EstadoPagoTexto => EstadoPago switch
        {
            1 => "Pendiente",
            2 => "Pagado",
            3 => "Anulado",
            _ => "Desconocido"
        };
    }
}
