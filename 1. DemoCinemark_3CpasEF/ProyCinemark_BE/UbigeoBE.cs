using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class UbigeoBE
    {
        public string CodigoUbigeo { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public bool Estado { get; set; }

        public string Descripcion =>
        string.IsNullOrWhiteSpace(CodigoUbigeo)
        ? "--Seleccione--"
        : $"{Distrito} - {Provincia} - {Departamento} ({CodigoUbigeo})";
    }
}
