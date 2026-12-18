using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class ClienteBE
    {
        public int CodigoCliente { get; set; }

        public string CodigoUbigeo { get; set; } = string.Empty;

        public string NomCliente { get; set; } = string.Empty;

        public string ApellCliente { get; set; } = string.Empty;

        public string Dni { get; set; } = string.Empty;

        public string? CorreoCliente { get; set; }

        public string? TelCliente { get; set; }

        public DateTime? FechaNaciCliente { get; set; }

        public string? Sexo { get; set; }

        public bool Estado { get; set; } = true;
    }
}
