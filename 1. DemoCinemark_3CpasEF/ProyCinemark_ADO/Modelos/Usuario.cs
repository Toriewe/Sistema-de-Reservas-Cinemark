using System;
using System.Collections.Generic;
using System.Text;

namespace ProyCinemark_ADO.Modelos;

public partial class Usuario
{
    public int CodigoUsuario { get; set; }

    public string UsuarioNombre { get; set; } = string.Empty;

    public byte[] ClaveHash { get; set; } = Array.Empty<byte>();

    public byte[] ClaveSal { get; set; } = Array.Empty<byte>();

    public int IteracionesHash { get; set; }

    public string Rol { get; set; } = "CLIENTE";

    public bool Estado { get; set; }

    public DateTime FechaRegistro { get; set; }
}