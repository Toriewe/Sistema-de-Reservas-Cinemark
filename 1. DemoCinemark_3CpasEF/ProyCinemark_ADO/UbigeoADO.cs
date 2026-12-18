using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;

namespace ProyCinemark_ADO
{
    public class UbigeoADO
    {
        public List<UbigeoBE> ListarUbigeos()
        {
            try
            {
                using var db = new IsilContext();

                return db.Ubigeos
                    .AsNoTracking()
                    .Where(u => u.Estado)
                    .OrderBy(u => u.Distrito)
                    .ThenBy(u => u.Provincia)
                    .ThenBy(u => u.Departamento)
                    .Select(u => new UbigeoBE
                    {
                        CodigoUbigeo = u.CodigoUbigeo,
                        Departamento = u.Departamento,
                        Provincia = u.Provincia,
                        Distrito = u.Distrito,
                        Estado = u.Estado
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar los ubigeos.",
                    ex);
            }
        }
    }
}