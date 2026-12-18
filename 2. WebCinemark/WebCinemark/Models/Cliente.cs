using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebCinemark.Models;

public partial class Cliente
{
    [Display(Name = "ID")]
    [Required(ErrorMessage = "Obligatorio")]
    public int CodigoCliente { get; set; }

    [Required(ErrorMessage = "Selecciona un Ubigeo de la lista.")]
    public string CodigoUbigeo { get; set; } = null!;

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "Obligatorio")]
    public string NomCliente { get; set; } = null!;

    [Display(Name = "Apellido")]
    [Required(ErrorMessage = "Obligatorio")]
    public string ApellCliente { get; set; } = null!;

    [Display(Name = "DNI")]
    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [StringLength(8, MinimumLength = 8,
        ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
    [RegularExpression(@"^\d{8}$",
        ErrorMessage = "El DNI solo puede contener 8 números.")]
    public string Dni { get; set; } = null!;

    [Display(Name = "Correo")]
    [Required(ErrorMessage = "Obligatorio")]
    public string? CorreoCliente { get; set; }

    [Display(Name = "Teléfono")]
    [Required(ErrorMessage = "Obligatorio")]
    public string? TelCliente { get; set; }

    [Display(Name = "Nacimiento")]
    [Required(ErrorMessage = "Obligatorio")]
    public DateOnly? FechaNaciCliente { get; set; }


    [Display(Name = "Sexo")]
    [Required(ErrorMessage = "Selecciona el sexo.")]
    [RegularExpression("^(F|M|O)$",
        ErrorMessage = "Selecciona F, M u O.")]
    public string? Sexo { get; set; }

    [Required(ErrorMessage = "Obligatorio")]
    public bool Estado { get; set; }

    [Display(Name = "Ubigeo")]
    public virtual Ubigeo? CodigoUbigeoNavigation { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    [NotMapped]
    [Display(Name = "Estado")]
    public string EstadoCliente
    {
        get
        {
            return Estado ? "Activo" : "Inactivo";
        }
    }

    [NotMapped]
    public bool EstadoActivo
    {
        get => Estado;
        set => Estado = value;
    }
}
