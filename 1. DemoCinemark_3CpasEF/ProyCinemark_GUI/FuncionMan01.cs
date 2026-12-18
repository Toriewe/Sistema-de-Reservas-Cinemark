using ProyCinemark_BL;
using ProyCinemark_BE;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class FuncionMan01 : Form
    {
        private readonly FuncionBL _funcionBL = new FuncionBL();

        public FuncionMan01()
        {
            InitializeComponent();
        }

        private void Funciones_Load(object sender, EventArgs e)
        {
            dtgDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgDatos.MultiSelect = false;
            dtgDatos.ReadOnly = true;
            dtgDatos.AllowUserToAddRows = false;
            dtgDatos.AutoGenerateColumns = true;

            CargarDatos("");
        }

        private void CargarDatos(string filtro)
        {
            var funciones = _funcionBL.ListarFunciones();
            filtro = (filtro ?? "").Trim();

            var funcionesFiltradas = funciones
     .Where(f =>
         f.CodigoFuncion.ToString().Contains(filtro, StringComparison.OrdinalIgnoreCase)
         || f.NombrePelicula.Contains(filtro, StringComparison.OrdinalIgnoreCase)
         || f.NombreSede.Contains(filtro, StringComparison.OrdinalIgnoreCase)
         || f.NombreTipoProyeccion.Contains(filtro, StringComparison.OrdinalIgnoreCase)
         || f.CodigoSala.ToString().Contains(filtro, StringComparison.OrdinalIgnoreCase))
     .ToList();

            dtgDatos.DataSource = null;
            dtgDatos.DataSource = funcionesFiltradas;
            ConfigurarColumnas();
            lblRegistros.Text = dtgDatos.Rows.Count.ToString();

            dtgDatos.ClearSelection();
            dtgDatos.CurrentCell = null;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CargarDatos(txtFiltro.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las funciones.\n\n"
                    + ex.GetBaseException().Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var formulario = new FuncionMan02())
                {
                    if (formulario.ShowDialog() == DialogResult.OK)
                        CargarDatos(txtFiltro.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el formulario para registrar la función.\n\n"
                    + ex.GetBaseException().Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dtgDatos.CurrentRow == null ||
                dtgDatos.CurrentRow.Cells["CodigoFuncion"].Value == null)
            {
                MessageBox.Show(
                    "Selecciona una función para actualizar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int codigo = Convert.ToInt32(
                    dtgDatos.CurrentRow.Cells["CodigoFuncion"].Value);

                using (var formulario = new FuncionMan03(codigo))
                {
                    if (formulario.ShowDialog() == DialogResult.OK)
                        CargarDatos(txtFiltro.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar la función.\n\n"
                    + ex.GetBaseException().Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgDatos.CurrentRow == null ||
                dtgDatos.CurrentRow.Cells["CodigoFuncion"].Value == null)
            {
                MessageBox.Show(
                    "Selecciona una función para eliminar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int codigo = Convert.ToInt32(
                dtgDatos.CurrentRow.Cells["CodigoFuncion"].Value);

            DialogResult confirmacion = MessageBox.Show(
                $"¿Deseas eliminar la función {codigo}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                if (_funcionBL.EliminarFuncion(codigo))
                {
                    CargarDatos(txtFiltro.Text);

                    MessageBox.Show(
                        "Función eliminada correctamente.",
                        "Operación completada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró la función seleccionada.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar la función. Puede tener reservas relacionadas.\n\n"
                    + ex.GetBaseException().Message,
                    "Error al eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ConfigurarColumnas()
        {
            string[] columnasTecnicas =
            {
        "CodigoTipoProyeccion",
        "CodigoSede",
        "CodigoPelicula",
        "Estado"
    };

            foreach (string nombre in columnasTecnicas)
            {
                if (dtgDatos.Columns.Contains(nombre))
                    dtgDatos.Columns[nombre].Visible = false;
            }

            ConfigurarColumna("CodigoFuncion", "N.º función", 0, 75);
            ConfigurarColumna("NombrePelicula", "Película", 1, 185);
            ConfigurarColumna("NombreSede", "Sede", 2, 155);
            ConfigurarColumna("CodigoSala", "Sala", 3, 55);
            ConfigurarColumna("NombreTipoProyeccion", "Proyección", 4, 90);
            ConfigurarColumna("FechaFuncion", "Fecha", 5, 90);
            ConfigurarColumna("HoraInicio", "Hora de inicio", 6, 85);
            ConfigurarColumna("HoraFin", "Hora de fin", 7, 85);

            if (dtgDatos.Columns.Contains("FechaFuncion"))
                dtgDatos.Columns["FechaFuncion"].DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dtgDatos.Columns.Contains("HoraInicio"))
                dtgDatos.Columns["HoraInicio"].DefaultCellStyle.Format = "HH:mm";

            if (dtgDatos.Columns.Contains("HoraFin"))
                dtgDatos.Columns["HoraFin"].DefaultCellStyle.Format = "HH:mm";
        }

        private void ConfigurarColumna(
            string nombre,
            string encabezado,
            int orden,
            int ancho)
        {
            if (!dtgDatos.Columns.Contains(nombre))
                return;

            var columna = dtgDatos.Columns[nombre];
            columna.HeaderText = encabezado;
            columna.DisplayIndex = orden;
            columna.Width = ancho;
        }
    }
}
