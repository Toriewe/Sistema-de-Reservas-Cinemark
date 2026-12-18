using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;

namespace ProyCinemark_ADO
{
    public class UsuarioADO
    {
        public UsuarioBE? ConsultarPorNombre(string usuarioNombre)
        {
            using var db = new IsilContext();

            var usuario = db.Usuarios
                .AsNoTracking()
                .FirstOrDefault(u => u.UsuarioNombre == usuarioNombre);

            if (usuario == null)
                return null;

            return new UsuarioBE
            {
                CodigoUsuario = usuario.CodigoUsuario,
                UsuarioNombre = usuario.UsuarioNombre,
                ClaveHash = usuario.ClaveHash,
                ClaveSal = usuario.ClaveSal,
                IteracionesHash = usuario.IteracionesHash,
                Rol = usuario.Rol,
                Estado = usuario.Estado
            };
        }

        public bool RegistrarUsuario(UsuarioBE usuarioBE)
        {
            ArgumentNullException.ThrowIfNull(usuarioBE);

            using var db = new IsilContext();

            var usuario = new Usuario
            {
                UsuarioNombre = usuarioBE.UsuarioNombre,
                ClaveHash = usuarioBE.ClaveHash,
                ClaveSal = usuarioBE.ClaveSal,
                IteracionesHash = usuarioBE.IteracionesHash,
                Rol = usuarioBE.Rol,
                Estado = usuarioBE.Estado
            };

            db.Usuarios.Add(usuario);
            return db.SaveChanges() > 0;
        }
    }
}