using System;
using System.Collections.Generic;
using System.Text;
using ProyCinemark_ADO;
using ProyCinemark_BE;

namespace ProyCinemark_BL
{
    public class UsuarioBL
    {
        private readonly UsuarioADO _usuarioADO = new UsuarioADO();

        public bool RegistrarUsuario(string nombreUsuario, string contrasena)
        {
            nombreUsuario = (nombreUsuario ?? string.Empty).Trim();

            if (nombreUsuario.Length < 3 || nombreUsuario.Length > 50)
                throw new ArgumentException(
                    "El usuario debe tener entre 3 y 50 caracteres.");

            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8)
                throw new ArgumentException(
                    "La contraseña debe tener al menos 8 caracteres.");

            if (_usuarioADO.ConsultarPorNombre(nombreUsuario) != null)
                throw new InvalidOperationException(
                    "Ese nombre de usuario ya está registrado.");

            var credenciales = PasswordHasher.Crear(contrasena);

            var nuevoUsuario = new UsuarioBE
            {
                UsuarioNombre = nombreUsuario,
                ClaveHash = credenciales.Hash,
                ClaveSal = credenciales.Sal,
                IteracionesHash = credenciales.Iteraciones,
                Rol = "CLIENTE",
                Estado = true
            };

            return _usuarioADO.RegistrarUsuario(nuevoUsuario);
        }

        public UsuarioBE? IniciarSesion(
            string nombreUsuario,
            string contrasena)
        {
            nombreUsuario = (nombreUsuario ?? string.Empty).Trim();

            if (nombreUsuario.Length == 0 ||
                string.IsNullOrEmpty(contrasena))
            {
                return null;
            }

            UsuarioBE? usuario =
                _usuarioADO.ConsultarPorNombre(nombreUsuario);

            if (usuario == null || !usuario.Estado)
                return null;

            bool contrasenaValida = PasswordHasher.Verificar(
                contrasena,
                usuario.ClaveHash,
                usuario.ClaveSal,
                usuario.IteracionesHash);

            return contrasenaValida ? usuario : null;
        }
    }
}