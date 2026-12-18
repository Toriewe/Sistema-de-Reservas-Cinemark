using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;

namespace ProyCinemark_ADO
{
    public class PeliculaADO
    {
        public List<PeliculaBE> ListarPeliculas()
        {
            using var db = new IsilContext();

            return db.VwPeliculasGeneros
                .AsNoTracking()
                .Join(
                    db.Peliculas.AsNoTracking(),
                    vista => vista.CodigoPelicula,
                    pelicula => pelicula.CodigoPelicula,
                    (vista, pelicula) => new PeliculaBE
                    {
                        CodigoPelicula = vista.CodigoPelicula,
                        CodigoGenero = pelicula.CodigoGenero,
                        NomPelicula = vista.NomPelicula,
                        Clasificacion = vista.Clasificacion,
                        NombreGenero = vista.TipoGenero,
                        NombreClasificacion =
                            vista.NombreClasificacion ?? string.Empty,
                        FechaEstreno = vista.FechaEstreno.HasValue
                            ? vista.FechaEstreno.Value.ToDateTime(TimeOnly.MinValue)
                            : null,
                        Resumen = vista.Resumen,
                        DuracionPeliMin = vista.DuracionPeliMin,
                        Estado = pelicula.Estado
                    })
                .ToList();
        }

        public PeliculaBE? ObtenerPelicula(int codigo)
        {
            using var db = new IsilContext();

            var p = db.Peliculas
                .AsNoTracking()
                .Include(x => x.CodigoGeneroNavigation)
                .FirstOrDefault(x => x.CodigoPelicula == codigo);

            if (p == null)
                return null;

            return new PeliculaBE
            {
                CodigoPelicula = p.CodigoPelicula,
                CodigoGenero = p.CodigoGenero,
                NomPelicula = p.NomPelicula,
                Clasificacion = p.Clasificacion,
                NombreGenero = p.CodigoGeneroNavigation.TipoGenero,
                FechaEstreno = p.FechaEstreno.HasValue
                    ? p.FechaEstreno.Value.ToDateTime(TimeOnly.MinValue)
                    : null,
                Resumen = p.Resumen,
                DuracionPeliMin = p.DuracionPeliMin,
                Estado = p.Estado
            };
        }

        public List<KeyValuePair<int, string>> ListarGeneros()
        {
            using var db = new IsilContext();

            return db.Generos
                .AsNoTracking()
                .Where(g => g.Estado)
                .OrderBy(g => g.TipoGenero)
                .Select(g => new KeyValuePair<int, string>(
                    g.CodigoGenero, g.TipoGenero))
                .ToList();
        }

        public bool InsertarPelicula(PeliculaBE p)
        {
            using var db = new IsilContext();

            db.Database.ExecuteSqlInterpolated(
                $"EXEC dbo.usp_InsertarPelicula @codigo_genero={p.CodigoGenero}, @nombre={p.NomPelicula}, @clasificacion={p.Clasificacion}, @estreno={p.FechaEstreno}, @resumen={p.Resumen}, @duracion={p.DuracionPeliMin}");

            return true;
        }

        public bool ActualizarPelicula(PeliculaBE p)
        {
            using var db = new IsilContext();

            db.Database.ExecuteSqlInterpolated(
                $"EXEC dbo.usp_ActualizarPelicula @codigo_pelicula={p.CodigoPelicula}, @codigo_genero={p.CodigoGenero}, @nombre={p.NomPelicula}, @clasificacion={p.Clasificacion}, @estreno={p.FechaEstreno}, @resumen={p.Resumen}, @duracion={p.DuracionPeliMin}");

            return true;
        }

        public bool EliminarPelicula(int codigo)
        {
            using var db = new IsilContext();

            bool existe = db.Peliculas
                .Any(p => p.CodigoPelicula == codigo);

            if (!existe)
                return false;

            db.Database.ExecuteSqlInterpolated(
                $"EXEC dbo.usp_EliminarPelicula @codigo_pelicula={codigo}");

            return true;
        }
    }
}
