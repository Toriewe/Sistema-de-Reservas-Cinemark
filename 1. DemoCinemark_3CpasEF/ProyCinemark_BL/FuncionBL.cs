using System;
using System.Collections.Generic;
using System.Text;
using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class FuncionBL
    {
        private readonly FuncionADO _funcionADO = new FuncionADO();

        public List<FuncionBE> ListarFunciones()
        {
            return _funcionADO.ListarFunciones();
        }

        public FuncionBE? ConsultarFuncion(int codigoFuncion)
        {
            if (codigoFuncion <= 0)
                throw new ArgumentException(
                    "El código de la función debe ser mayor que cero.");

            return _funcionADO.ConsultarFuncion(codigoFuncion);
        }

        public bool InsertarFuncion(FuncionBE funcion)
        {
            ValidarFuncion(funcion);
            return _funcionADO.InsertarFuncion(funcion);
        }

        public bool ActualizarFuncion(FuncionBE funcion)
        {
            ValidarFuncion(funcion);

            if (funcion.CodigoFuncion <= 0)
                throw new ArgumentException(
                    "El código de la función debe ser mayor que cero.");

            return _funcionADO.ActualizarFuncion(funcion);
        }

        public bool EliminarFuncion(int codigoFuncion)
        {
            if (codigoFuncion <= 0)
                throw new ArgumentException(
                    "El código de la función debe ser mayor que cero.");

            return _funcionADO.EliminarFuncion(codigoFuncion);
        }

        private static void ValidarFuncion(FuncionBE funcion)
        {
            ArgumentNullException.ThrowIfNull(funcion);

            DateOnly fechaActual = DateOnly.FromDateTime(DateTime.Today);

            if (funcion.FechaFuncion < fechaActual)
            {
                throw new ArgumentException(
                    "La fecha de la función no puede ser anterior a hoy.");
            }

            if (string.IsNullOrWhiteSpace(funcion.CodigoTipoProyeccion))
                throw new ArgumentException(
                    "Selecciona un tipo de proyección.");

            if (funcion.CodigoSede <= 0)
                throw new ArgumentException("Selecciona una sede.");

            if (funcion.CodigoSala <= 0)
                throw new ArgumentException("Selecciona una sala.");

            if (funcion.CodigoPelicula <= 0)
                throw new ArgumentException("Selecciona una película.");

            if (funcion.HoraFin <= funcion.HoraInicio)
                throw new ArgumentException(
                    "La hora de fin debe ser posterior a la hora de inicio.");
        }
    }
}
