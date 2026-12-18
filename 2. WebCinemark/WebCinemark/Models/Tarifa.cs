namespace WebCinemark.Models
{
    public class Tarifa
    {
        public byte CodigoTipoReserva { get; set; }

        public string CodigoTipoProyeccion { get; set; } = null!;

        public decimal Precio { get; set; }

        public bool Estado { get; set; }
    }
}