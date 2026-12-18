using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProyCinemark_BE;
using ProyCinemark_BL;
using System.Linq;
using System.Windows.Forms;

namespace ProyCinemark_GUI
{
    public partial class ConsultaPagosCliente : Form
    {
        private readonly ClienteBL _clienteBL = new ClienteBL();
        private readonly PagoClienteConsultaBL _pagoBL =
            new PagoClienteConsultaBL();

        public ConsultaPagosCliente()
        {
            InitializeComponent();
        }

        private void ConsultaPagosCliente_Load(object? sender, EventArgs e)
        {
            dtpFechaDesde.Format = DateTimePickerFormat.Short;
            dtpFechaHasta.Format = DateTimePickerFormat.Short;

            // Deja como rango inicial el mes completo anterior.
            DateTime finMesAnterior =
                new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                    .AddDays(-1);

            dtpFechaDesde.Value =
                new DateTime(finMesAnterior.Year, finMesAnterior.Month, 1);
            dtpFechaHasta.Value = finMesAnterior;

            dtgPagos.ReadOnly = true;
            dtgPagos.AllowUserToAddRows = false;
            dtgPagos.AllowUserToDeleteRows = false;
            dtgPagos.AutoGenerateColumns = true;
            dtgPagos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dtgPagos.RowHeadersVisible = false;
            dtgPagos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dtgPagos.MultiSelect = false;
        }

        private ClienteBE? BuscarCliente()
        {
            if (!int.TryParse(txtCodigoCliente.Text.Trim(), out int codigo) ||
                codigo <= 0)
            {
                MessageBox.Show("Ingresa un código de cliente válido.");
                txtCodigoCliente.Focus();
                return null;
            }

            try
            {
                ClienteBE? cliente = _clienteBL.ConsultarCliente(codigo);

                if (cliente == null)
                {
                    lblCliente.Text = "Cliente no encontrado.";
                    MessageBox.Show("No existe un cliente con ese código.");
                    return null;
                }

                lblCliente.Text =
                    $"{cliente.NomCliente} {cliente.ApellCliente} | DNI: {cliente.Dni}";

                return cliente;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo consultar el cliente.\n\n" + ex.Message);
                return null;
            }
        }

        private void btnBuscarCliente_Click(object? sender, EventArgs e)
        {
            BuscarCliente();
        }

        private void txtCodigoCliente_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BuscarCliente();
            }
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            ClienteBE? cliente = BuscarCliente();

            if (cliente == null)
                return;

            if (dtpFechaDesde.Value.Date > dtpFechaHasta.Value.Date)
            {
                MessageBox.Show(
                    "La fecha desde no puede ser posterior a la fecha hasta.");
                return;
            }

            try
            {
                var pagos = _pagoBL.ConsultarPagosCliente(
                    cliente.CodigoCliente,
                    dtpFechaDesde.Value.Date,
                    dtpFechaHasta.Value.Date);

                dtgPagos.DataSource = null;
                dtgPagos.DataSource = pagos;

                ConfigurarColumnas();

                var pagosPagados = pagos
                    .Where(p => p.EstadoPago == 2)
                    .ToList();

                lblCantidadPagos.Text =
                    pagosPagados.Count.ToString();

                decimal totalPagado =
                    pagosPagados.Sum(p => p.MontoPagado);

                lblTotalPagado.Text =
                    $"S/ {totalPagado:N2}";

                if (pagos.Count == 0)
                {
                    MessageBox.Show(
                        $"No hay pagos registrados para el cliente " +
                        $"{cliente.CodigoCliente} entre " +
                        $"{dtpFechaDesde.Value:dd/MM/yyyy} y " +
                        $"{dtpFechaHasta.Value:dd/MM/yyyy}.",
                        "Sin registros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron consultar los pagos.\n\n" + ex.Message);
            }
        }

        private void ConfigurarColumnas()
        {
            string[] ocultas =
            {
                "CodigoCliente",
                "NomCliente",
                "ApellCliente",
                "EstadoPago"
            };

            foreach (string nombre in ocultas)
            {
                if (dtgPagos.Columns.Contains(nombre))
                    dtgPagos.Columns[nombre].Visible = false;
            }

            ConfigurarColumna(
                "CodigoReserva", "Reserva", 0);

            ConfigurarColumna(
                "FechaPago", "Fecha y hora", 1);

            ConfigurarColumna(
                "NombrePago", "Medio de pago", 2);

            ConfigurarColumna(
                "MontoPagado", "Monto (S/)", 3);

            ConfigurarColumna(
                "EstadoPagoTexto", "Estado", 4);

            if (dtgPagos.Columns.Contains("FechaPago"))
            {
                dtgPagos.Columns["FechaPago"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dtgPagos.Columns.Contains("MontoPagado"))
            {
                dtgPagos.Columns["MontoPagado"]
                    .DefaultCellStyle.Format = "N2";
            }
        }

        private void ConfigurarColumna(
            string nombre,
            string encabezado,
            int orden)
        {
            if (!dtgPagos.Columns.Contains(nombre))
                return;

            var columna = dtgPagos.Columns[nombre];
            columna.HeaderText = encabezado;
            columna.DisplayIndex = orden;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
