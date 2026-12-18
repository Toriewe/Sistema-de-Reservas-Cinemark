using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_BE
{
    public class FuncionBE
    {
        public int CodigoFuncion { get; set; }

        public string CodigoTipoProyeccion { get; set; } = string.Empty;

        public int CodigoSede { get; set; }

        public int CodigoSala { get; set; }

        public int CodigoPelicula { get; set; }

        public DateOnly FechaFuncion { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly HoraFin { get; set; }

        public bool Estado { get; set; } = true;

        public string NombrePelicula { get; set; } = string.Empty;

        public string NombreSede { get; set; } = string.Empty;

        public string NombreTipoProyeccion { get; set; } = string.Empty;
    }
}
