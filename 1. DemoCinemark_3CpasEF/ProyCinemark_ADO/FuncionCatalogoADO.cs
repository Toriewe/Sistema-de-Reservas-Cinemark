using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;

namespace ProyCinemark_ADO
{
    public class FuncionCatalogoADO
    {
        public List<TipoProyeccionBE> ListarTiposProyeccion()
        {
            try
            {
                using var db = new IsilContext();

                return db.TipoProyeccions
                    .AsNoTracking()
                    .Where(t => t.Estado)
                    .OrderBy(t => t.NombreTipo)
                    .Select(t => new TipoProyeccionBE
                    {
                        CodigoTipoProyeccion = t.CodigoTipoProyeccion,
                        NombreTipo = t.NombreTipo
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar los tipos de proyección.",
                    ex);
            }
        }

        public List<SedeBE> ListarSedes()
        {
            try
            {
                using var db = new IsilContext();

                return db.Sedes
                    .AsNoTracking()
                    .Where(s => s.Estado)
                    .OrderBy(s => s.NomSede)
                    .Select(s => new SedeBE
                    {
                        CodigoSede = s.CodigoSede,
                        NomSede = s.NomSede
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar las sedes.",
                    ex);
            }
        }

        public List<PeliculaBE> ListarPeliculas()
        {
            try
            {
                using var db = new IsilContext();

                return db.Peliculas
                    .AsNoTracking()
                    .Where(p => p.Estado)
                    .OrderBy(p => p.NomPelicula)
                    .Select(p => new PeliculaBE
                    {
                        CodigoPelicula = p.CodigoPelicula,
                        NomPelicula = p.NomPelicula,
                        Clasificacion = p.Clasificacion
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar las películas.",
                    ex);
            }
        }

        public List<SalaBE> ListarSalas(int codigoSede)
        {
            if (codigoSede <= 0)
                return new List<SalaBE>();

            try
            {
                using var db = new IsilContext();

                return db.Salas
                    .AsNoTracking()
                    .Where(s =>
                        s.CodigoSede == codigoSede &&
                        s.CodigoEstadoSala == "A")
                    .OrderBy(s => s.CodigoSala)
                    .Select(s => new SalaBE
                    {
                        CodigoSede = s.CodigoSede,
                        CodigoSala = s.CodigoSala,
                        Categoria = s.Categoria,
                        CapacidadTotal = s.CapacidadTotal,
                        CodigoEstadoSala = s.CodigoEstadoSala
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al listar las salas activas de la sede {codigoSede}.",
                    ex);
            }
        }
    }
}
