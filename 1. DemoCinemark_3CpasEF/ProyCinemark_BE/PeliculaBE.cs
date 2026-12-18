using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class PeliculaBE
    {
        public int CodigoPelicula { get; set; }
        public int CodigoGenero { get; set; }
        public string NomPelicula { get; set; } = string.Empty;
        public byte Clasificacion { get; set; }
        public string NombreGenero { get; set; } = string.Empty;
        public string NombreClasificacion { get; set; } = string.Empty;
        public DateTime? FechaEstreno { get; set; }
        public string? Resumen { get; set; }
        public short DuracionPeliMin { get; set; }
        public bool Estado { get; set; }
    }
}
