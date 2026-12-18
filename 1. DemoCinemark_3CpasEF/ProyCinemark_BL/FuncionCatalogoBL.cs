using System;
using System.Collections.Generic;
using System.Text;
using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class FuncionCatalogoBL
    {
        private readonly FuncionCatalogoADO _catalogoADO =
            new FuncionCatalogoADO();

        public List<TipoProyeccionBE> ListarTiposProyeccion()
        {
            return _catalogoADO.ListarTiposProyeccion();
        }

        public List<SedeBE> ListarSedes()
        {
            return _catalogoADO.ListarSedes();
        }

        public List<PeliculaBE> ListarPeliculas()
        {
            return _catalogoADO.ListarPeliculas();
        }

        public List<SalaBE> ListarSalas(int codigoSede)
        {
            return _catalogoADO.ListarSalas(codigoSede);
        }
    }
}
