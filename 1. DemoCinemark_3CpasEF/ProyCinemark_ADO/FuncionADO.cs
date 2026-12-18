using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;
using System.Data;

namespace ProyCinemark_ADO
{
    public class FuncionADO
    {
        // Lista las funciones registradas.
        public List<FuncionBE> ListarFunciones()
        {
            try
            {
                using var db = new IsilContext();

                return db.VwFunciones
                    .AsNoTracking()
                    .Select(v => new FuncionBE
                    {
                        CodigoFuncion = v.CodigoFuncion,
                        NombrePelicula = v.NomPelicula,
                        NombreSede = v.NomSede,
                        CodigoSala = v.CodigoSala,
                        NombreTipoProyeccion = v.TipoProyeccion,
                        FechaFuncion = v.FechaFuncion,
                        HoraInicio = v.HoraInicio,
                        HoraFin = v.HoraFin
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar las funciones desde la vista VW_FUNCIONES.",
                    ex);
            }
        }

        // Busca una función por su código.
        public FuncionBE? ConsultarFuncion(int codigoFuncion)
        {
            try
            {
                using var db = new IsilContext();

                var f = db.Funcions
                    .AsNoTracking()
                    .FirstOrDefault(x => x.CodigoFuncion == codigoFuncion);

                if (f == null)
                    return null;

                return new FuncionBE
                {
                    CodigoFuncion = f.CodigoFuncion,
                    CodigoTipoProyeccion = f.CodigoTipoProyeccion,
                    CodigoSede = f.CodigoSede,
                    CodigoSala = f.CodigoSala,
                    CodigoPelicula = f.CodigoPelicula,
                    FechaFuncion = f.FechaFuncion,
                    HoraInicio = f.HoraInicio,
                    HoraFin = f.HoraFin,
                    Estado = f.Estado
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al consultar la función {codigoFuncion}.",
                    ex);
            }
        }

        // Registra una función mediante el procedimiento almacenado.
        public bool InsertarFuncion(FuncionBE funcion)
        {
            ArgumentNullException.ThrowIfNull(funcion);

            try
            {
                using var db = new IsilContext();

                db.Database.ExecuteSqlRaw(
                    """
                    EXEC dbo.usp_InsertarFuncion
                        @tipo,
                        @sede,
                        @sala,
                        @pelicula,
                        @fecha,
                        @inicio,
                        @fin
                    """,
                    CrearParametrosFuncion(funcion));

                // El procedimiento usa SET NOCOUNT ON; si no hubo excepción, se ejecutó.
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al registrar la función.",
                    ex);
            }
        }

        // Actualiza una función mediante el procedimiento almacenado.
        public bool ActualizarFuncion(FuncionBE funcion)
        {
            ArgumentNullException.ThrowIfNull(funcion);

            try
            {
                using var db = new IsilContext();

                bool existe = db.Funcions
                    .AsNoTracking()
                    .Any(f => f.CodigoFuncion == funcion.CodigoFuncion);

                if (!existe)
                    return false;

                var parametros = new List<SqlParameter>
                {
                    new("@codigo_funcion", SqlDbType.Int)
                    {
                        Value = funcion.CodigoFuncion
                    }
                };

                parametros.AddRange(CrearParametrosFuncion(funcion));

                db.Database.ExecuteSqlRaw(
                    """
                    EXEC dbo.usp_ActualizarFuncion
                        @codigo_funcion,
                        @tipo,
                        @sede,
                        @sala,
                        @pelicula,
                        @fecha,
                        @inicio,
                        @fin
                    """,
                    parametros.ToArray());

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al actualizar la función {funcion.CodigoFuncion}.",
                    ex);
            }
        }

        // Elimina una función. SQL impedirá eliminarla si tiene reservas relacionadas.
        public bool EliminarFuncion(int codigoFuncion)
        {
            try
            {
                using var db = new IsilContext();

                bool existe = db.Funcions
                    .AsNoTracking()
                    .Any(f => f.CodigoFuncion == codigoFuncion);

                if (!existe)
                    return false;

                var parametro = new SqlParameter(
                    "@codigo_funcion",
                    SqlDbType.Int)
                {
                    Value = codigoFuncion
                };

                db.Database.ExecuteSqlRaw(
                    "EXEC dbo.usp_EliminarFuncion @codigo_funcion",
                    parametro);

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al eliminar la función {codigoFuncion}.",
                    ex);
            }
        }

        private static SqlParameter[] CrearParametrosFuncion(FuncionBE funcion)
        {
            return
            [
                new SqlParameter("@tipo", SqlDbType.Char, 1)
                {
                    Value = funcion.CodigoTipoProyeccion
                },
                new SqlParameter("@sede", SqlDbType.Int)
                {
                    Value = funcion.CodigoSede
                },
                new SqlParameter("@sala", SqlDbType.Int)
                {
                    Value = funcion.CodigoSala
                },
                new SqlParameter("@pelicula", SqlDbType.Int)
                {
                    Value = funcion.CodigoPelicula
                },
                new SqlParameter("@fecha", SqlDbType.Date)
                {
                    Value = funcion.FechaFuncion.ToDateTime(TimeOnly.MinValue)
                },
                new SqlParameter("@inicio", SqlDbType.Time)
                {
                    Value = funcion.HoraInicio.ToTimeSpan()
                },
                new SqlParameter("@fin", SqlDbType.Time)
                {
                    Value = funcion.HoraFin.ToTimeSpan()
                }
            ];
        }
    }
}