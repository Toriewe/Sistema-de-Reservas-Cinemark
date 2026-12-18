using ProyCinemark_ADO.Modelos;
using ProyCinemark_BE;
using ProyCinemark_BL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class PeliculaMan01 : Form
    {
        private readonly PeliculaBL _peliculaBL = new PeliculaBL();

        public PeliculaMan01()
        {
            InitializeComponent();
        }

        private void PeliculaMan01_Load(object sender, EventArgs e)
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
            var peliculas = _peliculaBL.ListarPeliculas();
            filtro = (filtro ?? "").Trim();

            var filtradas = peliculas
                .Where(p =>
                    p.CodigoPelicula.ToString().Contains(
                        filtro, StringComparison.OrdinalIgnoreCase)
                    || p.NomPelicula.Contains(
                        filtro, StringComparison.OrdinalIgnoreCase)
                    || p.NombreGenero.Contains(
                        filtro, StringComparison.OrdinalIgnoreCase)
                    || p.NombreClasificacion.Contains(
                        filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();

            dtgDatos.DataSource = null;
            dtgDatos.DataSource = filtradas;
            ConfigurarColumnas();
            lblRegistros.Text = dtgDatos.Rows.Count.ToString();

            dtgDatos.ClearSelection();
            dtgDatos.CurrentCell = null;
        }

        private void ConfigurarColumnas()
        {
            string[] ocultas =
            {
                "CodigoGenero",
                "Clasificacion",
                "Resumen",
                "Estado"
            };

            foreach (string nombre in ocultas)
            {
                if (dtgDatos.Columns.Contains(nombre))
                    dtgDatos.Columns[nombre].Visible = false;
            }

            ConfigurarColumna("CodigoPelicula", "Código", 0, 65);
            ConfigurarColumna("NomPelicula", "Película", 1, 190);
            ConfigurarColumna("NombreGenero", "Género", 2, 100);
            ConfigurarColumna(
                "NombreClasificacion", "Clasificación", 3, 145);
            ConfigurarColumna("FechaEstreno", "Estreno", 4, 90);
            ConfigurarColumna("DuracionPeliMin", "Duración (min)", 5, 100);

            if (dtgDatos.Columns.Contains("FechaEstreno"))
                dtgDatos.Columns["FechaEstreno"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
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

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CargarDatos(txtFiltro.Text);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las películas.", ex);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using var formulario =
                    new PeliculaMan02();

                if (formulario.ShowDialog() == DialogResult.OK)
                    CargarDatos(txtFiltro.Text);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo abrir el formulario de película.", ex);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dtgDatos.CurrentRow == null ||
                dtgDatos.CurrentRow.Cells["CodigoPelicula"].Value == null)
            {
                MessageBox.Show(
                    "Selecciona la película que deseas actualizar.",
                    "Película no seleccionada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int codigo = Convert.ToInt32(
                    dtgDatos.CurrentRow.Cells["CodigoPelicula"].Value);

                using (PeliculaMan02 formulario = new PeliculaMan02(codigo))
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
                    "No se pudo actualizar la película.\n\n" + ex.Message,
                    "Error al actualizar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgDatos.CurrentRow?.Cells["CodigoPelicula"].Value == null)
            {
                MessageBox.Show("Selecciona una película para eliminar.");
                return;
            }

            int codigo = Convert.ToInt32(
                dtgDatos.CurrentRow.Cells["CodigoPelicula"].Value);

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar la película seleccionada?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                if (_peliculaBL.EliminarPelicula(codigo))
                {
                    CargarDatos(txtFiltro.Text);
                    MessageBox.Show("Película eliminada correctamente.");
                }
                else
                {
                    MessageBox.Show("No se encontró la película seleccionada.");
                }
            }
            catch (Exception ex)
            {
                MostrarError(
                    "No se pudo eliminar la película. Puede tener funciones relacionadas.",
                    ex);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(
                mensaje + "\n\n" + ex.GetBaseException().Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
