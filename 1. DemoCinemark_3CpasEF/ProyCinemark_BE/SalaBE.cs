using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class SalaBE
    {
        public int CodigoSede { get; set; }
        public int CodigoSala { get; set; }
        public string? Categoria { get; set; }
        public int CapacidadTotal { get; set; }
        public string CodigoEstadoSala { get; set; } = string.Empty;
    }
}
