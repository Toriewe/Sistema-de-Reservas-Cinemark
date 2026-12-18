using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebCinemark.ViewModels
{
    public class CrearReservaViewModel
    {
        public List<TarifaReservaOpcion> TarifasReserva { get; set; } = new();

        [Required(ErrorMessage = "Selecciona un cliente.")]
        public int? CodigoCliente { get; set; }

        [Required(ErrorMessage = "Selecciona una función.")]
        public int? CodigoFuncion { get; set; }

        [Required(ErrorMessage = "Selecciona un canal de venta.")]
        public string? CodigoCanalVenta { get; set; }

        [Required(ErrorMessage = "Selecciona un medio de pago.")]
        public string? CodigoMedioPago { get; set; }

        [Required(ErrorMessage = "Selecciona un tipo de reserva.")]
        public byte? CodigoTipoReserva { get; set; }

        [Required(ErrorMessage = "Selecciona al menos un asiento.")]
        public List<int> CodigosAsiento { get; set; } = new();

        public List<SelectListItem> Clientes { get; set; } = new();
        public List<SelectListItem> Funciones { get; set; } = new();
        public List<SelectListItem> Canales { get; set; } = new();
        public List<SelectListItem> MediosPago { get; set; } = new();
        public List<SelectListItem> TiposReserva { get; set; } = new();
        public List<AsientoReservaOpcion> Asientos { get; set; } = new();
    }

    public class TarifaReservaOpcion
    {
        public byte CodigoTipoReserva { get; set; }
        public string NombreTipo { get; set; } = "";
        public decimal Precio { get; set; }
    }

    public class AsientoReservaOpcion
    {
        public int CodigoAsiento { get; set; }
        public int NumeroFila { get; set; }
        public int NumeroColumna { get; set; }
    }
}
