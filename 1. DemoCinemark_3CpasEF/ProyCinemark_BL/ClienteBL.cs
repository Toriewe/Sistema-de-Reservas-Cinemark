using Microsoft.Data.SqlClient;
using ProyCinemark_ADO;
using ProyCinemark_BE;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace ProyCinemark_BL
{
    public class ClienteBL
    {
        private readonly ClienteADO _clienteADO = new ClienteADO();
        private readonly UbigeoBL _ubigeoBL = new UbigeoBL();

        public List<ClienteBE> ListarClientes()
        {
            return _clienteADO.ListarClientes();
        }

        public ClienteBE? ConsultarCliente(int codigoCliente)
        {
            if (codigoCliente <= 0)
                throw new ArgumentException(
                    "El código del cliente debe ser mayor que cero.");

            return _clienteADO.ConsultarCliente(codigoCliente);
        }

        public bool InsertarCliente(ClienteBE cliente)
        {
            ValidarCliente(cliente);

            try
            {
                return _clienteADO.InsertarCliente(cliente);
            }
            catch (Exception ex) when (EsDniDuplicado(ex))
            {
                throw new InvalidOperationException(
                    "Ya existe un cliente registrado con ese DNI.", ex);
            }
        }

        public bool ActualizarCliente(ClienteBE cliente)
        {
            ValidarCliente(cliente);

            if (cliente.CodigoCliente <= 0)
                throw new ArgumentException(
                    "El código del cliente debe ser mayor que cero.");

            try
            {
                return _clienteADO.ActualizarCliente(cliente);
            }
            catch (Exception ex) when (EsDniDuplicado(ex))
            {
                throw new InvalidOperationException(
                    "Ese DNI ya está registrado por otro cliente.", ex);
            }
        }

        public bool EliminarCliente(int codigoCliente)
        {
            if (codigoCliente <= 0)
                throw new ArgumentException(
                    "El código del cliente debe ser mayor que cero.");

            return _clienteADO.EliminarCliente(codigoCliente);
        }

        private void ValidarCliente(ClienteBE cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            cliente.NomCliente = (cliente.NomCliente ?? string.Empty).Trim();
            cliente.ApellCliente = (cliente.ApellCliente ?? string.Empty).Trim();
            cliente.Dni = (cliente.Dni ?? string.Empty).Trim();
            cliente.CodigoUbigeo = (cliente.CodigoUbigeo ?? string.Empty).Trim();
            cliente.CorreoCliente = string.IsNullOrWhiteSpace(cliente.CorreoCliente)
                ? null
                : cliente.CorreoCliente.Trim();
            cliente.TelCliente = string.IsNullOrWhiteSpace(cliente.TelCliente)
                ? null
                : cliente.TelCliente.Trim();
            cliente.Sexo = string.IsNullOrWhiteSpace(cliente.Sexo)
                ? null
                : cliente.Sexo.Trim().ToUpperInvariant();

            if (cliente.NomCliente.Length == 0)
                throw new ArgumentException("El nombre del cliente es obligatorio.");

            if (cliente.NomCliente.Length > 50 || !EsNombreValido(cliente.NomCliente))
                throw new ArgumentException(
                    "El nombre admite hasta 50 caracteres: letras, espacios, apóstrofes o guiones.");

            if (cliente.ApellCliente.Length == 0)
                throw new ArgumentException("El apellido del cliente es obligatorio.");

            if (cliente.ApellCliente.Length > 60 || !EsNombreValido(cliente.ApellCliente))
                throw new ArgumentException(
                    "El apellido admite hasta 60 caracteres: letras, espacios, apóstrofes o guiones.");

            if (cliente.Dni.Length != 8 ||
                !cliente.Dni.All(c => c >= '0' && c <= '9'))
            {
                throw new ArgumentException(
                    "El DNI debe contener exactamente 8 dígitos.");
            }

            if (cliente.CorreoCliente is not null)
            {
                if (cliente.CorreoCliente.Length > 150 ||
                    !MailAddress.TryCreate(cliente.CorreoCliente, out MailAddress? correo) ||
                    !string.Equals(correo.Address, cliente.CorreoCliente,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Ingresa un correo válido de hasta 150 caracteres.");
                }
            }

            if (cliente.TelCliente is not null)
            {
                bool formatoValido = Regex.IsMatch(
                    cliente.TelCliente, @"^\+?[0-9\s()\-]+$");
                int cantidadDigitos = cliente.TelCliente.Count(
                    c => c >= '0' && c <= '9');

                if (cliente.TelCliente.Length > 15 ||
                    !formatoValido ||
                    cantidadDigitos < 7 ||
                    cantidadDigitos > 15)
                {
                    throw new ArgumentException(
                        "El teléfono debe tener entre 7 y 15 dígitos; puede incluir +, espacios, paréntesis o guiones.");
                }
            }

            if (cliente.FechaNaciCliente.HasValue &&
                cliente.FechaNaciCliente.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "La fecha de nacimiento no puede ser futura.");
            }

            if (cliente.Sexo is not null &&
                cliente.Sexo is not ("F" or "M" or "O"))
            {
                throw new ArgumentException(
                    "El sexo debe ser F, M u O, o quedar sin seleccionar.");
            }

            if (cliente.CodigoUbigeo.Length != 6 ||
                !_ubigeoBL.ListarUbigeos().Any(u =>
                    u.CodigoUbigeo == cliente.CodigoUbigeo))
            {
                throw new ArgumentException(
                    "Selecciona un UBIGEO válido y activo.");
            }
        }

        private static bool EsNombreValido(string valor)
        {
            return valor.All(c =>
                char.IsLetter(c) ||
                char.IsWhiteSpace(c) ||
                c is '\'' or '’' or '-');
        }

        private static bool EsDniDuplicado(Exception ex)
        {
            for (Exception? actual = ex; actual is not null; actual = actual.InnerException)
            {
                if (actual is SqlException sql &&
                    (sql.Number == 2601 || sql.Number == 2627))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

