using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class PeliculaBL
    {
        private readonly PeliculaADO _peliculaADO = new PeliculaADO();

        public List<PeliculaBE> ListarPeliculas()
            => _peliculaADO.ListarPeliculas();

        public PeliculaBE? ObtenerPelicula(int codigo)
        {
            if (codigo <= 0)
                throw new ArgumentException("El código debe ser mayor que cero.");

            return _peliculaADO.ObtenerPelicula(codigo);
        }

        public List<KeyValuePair<int, string>> ListarGeneros()
            => _peliculaADO.ListarGeneros();

        public bool InsertarPelicula(PeliculaBE pelicula)
        {
            ValidarPelicula(pelicula);
            return _peliculaADO.InsertarPelicula(pelicula);
        }

        public bool ActualizarPelicula(PeliculaBE pelicula)
        {
            if (pelicula.CodigoPelicula <= 0)
                throw new ArgumentException("El código debe ser mayor que cero.");

            ValidarPelicula(pelicula);
            return _peliculaADO.ActualizarPelicula(pelicula);
        }

        public bool EliminarPelicula(int codigo)
        {
            if (codigo <= 0)
                throw new ArgumentException("El código debe ser mayor que cero.");

            return _peliculaADO.EliminarPelicula(codigo);
        }

        private static void ValidarPelicula(PeliculaBE pelicula)
        {
            if (pelicula == null)
                throw new ArgumentNullException(nameof(pelicula));

            if (string.IsNullOrWhiteSpace(pelicula.NomPelicula))
                throw new ArgumentException("Ingresa el título de la película.");

            if (pelicula.CodigoGenero <= 0)
                throw new ArgumentException("Selecciona un género.");

            if (pelicula.Clasificacion < 1 || pelicula.Clasificacion > 3)
                throw new ArgumentException("Selecciona una clasificación válida.");

            if (pelicula.DuracionPeliMin <= 0)
                throw new ArgumentException("La duración debe ser mayor que cero.");
        }
    }
}