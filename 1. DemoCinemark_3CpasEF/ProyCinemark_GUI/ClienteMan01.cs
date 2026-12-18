using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;
using ProyCinemark_BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class ClienteMan01 : Form
    {
        // Instancia de la capa de lógica de negocio.
        private readonly ClienteBL _clienteBL = new ClienteBL();

        public ClienteMan01()
        {
            InitializeComponent();
            lblRegistro.Anchor =
    AnchorStyles.Bottom | AnchorStyles.Left;

            lblRegistros.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            lblRegistros.Location = new Point(
                lblRegistro.Right + 5,
                lblRegistro.Top);
        }

        private void ClienteMan_Load(object sender, EventArgs e)
        {
            // Invocamos al método CargarDatos pasándole una cadena vacía,
            // lo cual hará que se muestren todos los clientes por defecto
            // al momento de cargar el formulario.
            dtgDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgDatos.MultiSelect = false;
            dtgDatos.ReadOnly = true;
            dtgDatos.AllowUserToAddRows = false;
            dtgDatos.AutoGenerateColumns = true;

            CargarDatos("");
        }


        //================================================================//


        private void CargarDatos(string filtro)
        {
            // Obtenemos la lista de clientes desde la capa de negocio.
            List<ClienteBE> clientes = _clienteBL.ListarClientes();

            filtro = (filtro ?? "").Trim();

            // Filtramos por nombre, apellido o DNI.
            // StringComparison.OrdinalIgnoreCase ignora si se escribe
            // el filtro en minúsculas o mayúsculas.
            var clientesFiltrados = clientes
                .Where(c =>
                    (c.NomCliente ?? "").Contains(
                        filtro,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (c.ApellCliente ?? "").Contains(
                        filtro,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (c.Dni ?? "").Contains(
                        filtro,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Mostramos la cantidad de filas filtradas.
            dtgDatos.DataSource = null;
            dtgDatos.DataSource = clientesFiltrados;
            lblRegistros.Text = dtgDatos.Rows.Count.ToString();

            dtgDatos.ClearSelection();
            dtgDatos.CurrentCell = null;
        }


        //================================================================//


        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Pasamos al método CargarDatos el texto que se escribe
                // en la caja de búsqueda.
                CargarDatos(txtFiltro.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los clientes.\n\n" + ex.Message,
                    "Error al buscar clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Usamos using para asegurar que la memoria del formulario
                // ClienteMan02 se libere al cerrarse.
                using (ClienteMan02 cli02 = new ClienteMan02())
                {
                    // Si el usuario guardó el cliente, refrescamos la grilla
                    // y aplicamos el filtro actual.
                    if (cli02.ShowDialog() == DialogResult.OK)
                    {
                        CargarDatos(txtFiltro.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el formulario de registro.\n\n" + ex.Message,
                    "Error del sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dtgDatos.CurrentRow == null ||
                dtgDatos.CurrentRow.Cells["CodigoCliente"].Value == null)
            {
                MessageBox.Show(
                    "Selecciona el cliente que deseas actualizar.",
                    "Cliente no seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int codigo = Convert.ToInt32(
                    dtgDatos.CurrentRow.Cells["CodigoCliente"].Value);

                using (ClienteMan02 formulario = new ClienteMan02(codigo))
                {
                    if (formulario.ShowDialog() == DialogResult.OK)
                    {
                        CargarDatos(txtFiltro.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar el cliente.\n\n" + ex.Message,
                    "Error al actualizar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (dtgDatos.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona el cliente que deseas eliminar.",
                    "Cliente no seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow fila = dtgDatos.SelectedRows[0];

            if (fila.Cells["CodigoCliente"].Value == null)
            {
                MessageBox.Show("No se pudo obtener el código del cliente.");
                return;
            }

            int codigo = Convert.ToInt32(
                fila.Cells["CodigoCliente"].Value);

            string nombre =
                $"{fila.Cells["NomCliente"].Value} {fila.Cells["ApellCliente"].Value}".Trim();

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que deseas eliminar a {nombre}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                if (_clienteBL.EliminarCliente(codigo))
                {
                    MessageBox.Show(
                        "Cliente eliminado correctamente.",
                        "Eliminación completada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarDatos(txtFiltro.Text);
                }
                else
                {
                    MessageBox.Show(
                        "No se encontró el cliente para eliminar.",
                        "Cliente no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el cliente. Puede estar relacionado con otros registros.\n\n"
                    + ex.Message,
                    "Error al eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dtgDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlRegistros_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}
