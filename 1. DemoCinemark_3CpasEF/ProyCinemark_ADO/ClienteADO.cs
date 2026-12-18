using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;
using System.Data;

namespace ProyCinemark_ADO
{
    public class ClienteADO
    {
        public List<ClienteBE> ListarClientes()
        {
            try
            {
                using var db = new IsilContext();

                var clientes = db.Clientes
                    .AsNoTracking()
                    .ToList();

                return clientes.Select(c => new ClienteBE
                {
                    CodigoCliente = c.CodigoCliente,
                    CodigoUbigeo = c.CodigoUbigeo,
                    NomCliente = c.NomCliente,
                    ApellCliente = c.ApellCliente,
                    Dni = c.Dni,
                    CorreoCliente = c.CorreoCliente,
                    TelCliente = c.TelCliente,
                    FechaNaciCliente = c.FechaNaciCliente.HasValue
                        ? c.FechaNaciCliente.Value.ToDateTime(TimeOnly.MinValue)
                        : null,
                    Sexo = c.Sexo,
                    Estado = c.Estado
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al listar los clientes de GESTION_RESERVAS_CINEMARK.",
                    ex);
            }
        }

        public ClienteBE? ConsultarCliente(int codigoCliente)
        {
            try
            {
                using var db = new IsilContext();

                var c = db.Clientes
                    .AsNoTracking()
                    .FirstOrDefault(x => x.CodigoCliente == codigoCliente);

                if (c == null)
                    return null;

                return new ClienteBE
                {
                    CodigoCliente = c.CodigoCliente,
                    CodigoUbigeo = c.CodigoUbigeo,
                    NomCliente = c.NomCliente,
                    ApellCliente = c.ApellCliente,
                    Dni = c.Dni,
                    CorreoCliente = c.CorreoCliente,
                    TelCliente = c.TelCliente,
                    FechaNaciCliente = c.FechaNaciCliente.HasValue
                        ? c.FechaNaciCliente.Value.ToDateTime(TimeOnly.MinValue)
                        : null,
                    Sexo = c.Sexo,
                    Estado = c.Estado
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al consultar el cliente {codigoCliente}.",
                    ex);
            }
        }

        public bool InsertarCliente(ClienteBE cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            try
            {
                using var db = new IsilContext();

                var parametros = CrearParametrosCliente(cliente);

                db.Database.ExecuteSqlRaw(
                """
    EXEC dbo.usp_InsertarCliente
        @codigo_ubigeo,
        @nombre,
        @apellido,
        @dni,
        @correo,
        @telefono,
        @nacimiento,
        @sexo,
        @estado
    """,
    parametros);
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Error al registrar el cliente.",
                    ex);
            }
        }

        public bool ActualizarCliente(ClienteBE cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            try
            {
                using var db = new IsilContext();

                bool existe = db.Clientes
                    .AsNoTracking()
                    .Any(c => c.CodigoCliente == cliente.CodigoCliente);

                if (!existe)
                    return false;

                var parametros = new List<SqlParameter>
        {
            new("@codigo_cliente", SqlDbType.Int)
            {
                Value = cliente.CodigoCliente
            }
        };

                parametros.AddRange(CrearParametrosCliente(cliente));

                db.Database.ExecuteSqlRaw(
                """
                EXEC dbo.usp_ActualizarCliente
                    @codigo_cliente,
                    @codigo_ubigeo,
                    @nombre,
                    @apellido,
                    @dni,
                    @correo,
                    @telefono,
                    @nacimiento,
                    @sexo,
                    @estado
                """,
                parametros.ToArray());

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al actualizar el cliente {cliente.CodigoCliente}.",
                    ex);
            }
        }

        public bool EliminarCliente(int codigoCliente)
        {
            try
            {
                using var db = new IsilContext();

                bool existe = db.Clientes
                    .AsNoTracking()
                    .Any(c => c.CodigoCliente == codigoCliente);

                if (!existe)
                    return false;

                var parametro = new SqlParameter("@codigo_cliente", SqlDbType.Int)
                {
                    Value = codigoCliente
                };

                db.Database.ExecuteSqlRaw(
                    "EXEC dbo.usp_EliminarCliente @codigo_cliente",
                    parametro);

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al eliminar el cliente {codigoCliente}.",
                    ex);
            }
        }

        private static SqlParameter[] CrearParametrosCliente(ClienteBE cliente)
        {
            return
            [
                new SqlParameter("@codigo_ubigeo", SqlDbType.Char, 6)
                {
                    Value = cliente.CodigoUbigeo
                },
                new SqlParameter("@nombre", SqlDbType.VarChar, 50)
                {
                    Value = cliente.NomCliente
                },
                new SqlParameter("@apellido", SqlDbType.VarChar, 60)
                {
                    Value = cliente.ApellCliente
                },
                new SqlParameter("@dni", SqlDbType.Char, 8)
                {
                    Value = cliente.Dni
                },
                new SqlParameter("@correo", SqlDbType.VarChar, 150)
                {
                    Value = (object?)cliente.CorreoCliente ?? DBNull.Value
                },
                new SqlParameter("@telefono", SqlDbType.VarChar, 15)
                {
                    Value = (object?)cliente.TelCliente ?? DBNull.Value
                },
                new SqlParameter("@nacimiento", SqlDbType.Date)
                {
                    Value = cliente.FechaNaciCliente.HasValue
                        ? cliente.FechaNaciCliente.Value.Date
                        : DBNull.Value
                },
                new SqlParameter("@sexo", SqlDbType.Char, 1)
                {
                    Value = string.IsNullOrWhiteSpace(cliente.Sexo)
                        ? DBNull.Value
                        : cliente.Sexo
                },
                new SqlParameter("@estado", SqlDbType.Bit)
                {
                    Value = cliente.Estado
                }
            ];
        }
    }
}