using System;
using System.Windows.Forms;
using ProyCinemark_BL;
using ProyCinemark_BE;
using System.Collections.Generic;

namespace ProyReservasCinemark_GUI
{
    public partial class PeliculaMan02 : Form
    {
        private PeliculaBL peliculaBL = new PeliculaBL();
        private int _idPelicula = 0;

        public PeliculaMan02()
        {
            InitializeComponent();
            this.Text = "Nueva Película";
            Load += PeliculaMan02_Load;
        }

        public PeliculaMan02(int idPelicula)
        {
            InitializeComponent();
            _idPelicula = idPelicula;
            this.Text = "Editar Película";
            Load += PeliculaMan02_Load;
        }

        private void PeliculaMan02_Load(object sender, EventArgs e)
        {
            try
            {
                var generos = peliculaBL.ListarGeneros();
                generos.Insert(0, new KeyValuePair<int, string>(0, "--Seleccione--"));

                cboGenero.DataSource = generos;
                cboGenero.DisplayMember = "Value";
                cboGenero.ValueMember = "Key";
                cboGenero.SelectedIndex = 0;

                cboClasificacion.DataSource =
                new List<KeyValuePair<byte, string>>
                {
                new(0, "--Seleccione--"),
                new(1, "Apta para todo público"),
                new(2, "Mayores de 14 años"),
                new(3, "Mayores de 18 años")
                };

                cboClasificacion.DisplayMember = "Value";
                cboClasificacion.ValueMember = "Key";
                cboClasificacion.SelectedIndex = 0;

                if (_idPelicula > 0)
                    CargarPelicula();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos: " + ex.Message);
            }
        }

        private void CargarPelicula()
        {
            try
            {
                PeliculaBE obj = peliculaBL.ObtenerPelicula(_idPelicula);
                if (obj != null)
                {
                    txtTitulo.Text = obj.NomPelicula;
                    txtDuracion.Text = obj.DuracionPeliMin.ToString();
                    txtSinopsis.Text = obj.Resumen;
                    cboGenero.SelectedValue = obj.CodigoGenero;
                    cboClasificacion.SelectedValue = obj.Clasificacion;

                    if (obj.FechaEstreno.HasValue)
                        dtpFechaEstreno.Value = obj.FechaEstreno.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboGenero.SelectedValue == null ||
                Convert.ToInt32(cboGenero.SelectedValue) == 0 ||
                cboClasificacion.SelectedValue == null ||
                Convert.ToByte(cboClasificacion.SelectedValue) == 0)

                {
                    MessageBox.Show("Selecciona un género y una clasificación.");
                    return;
                }

                if (!short.TryParse(txtDuracion.Text, out short duracion))
                {
                    MessageBox.Show("Ingresa una duración válida.");
                    return;
                }

                PeliculaBE obj = new PeliculaBE
                {
                    NomPelicula = txtTitulo.Text.Trim(),
                    Resumen = txtSinopsis.Text.Trim(),
                    CodigoGenero = Convert.ToInt32(cboGenero.SelectedValue),
                    Clasificacion = Convert.ToByte(cboClasificacion.SelectedValue),
                    DuracionPeliMin = duracion,
                    FechaEstreno = dtpFechaEstreno.Value
                };

                bool exito;

                if (_idPelicula == 0)
                {
                    exito = peliculaBL.InsertarPelicula(obj);
                }
                else
                {
                    obj.CodigoPelicula = _idPelicula;
                    exito = peliculaBL.ActualizarPelicula(obj);
                }

                if (exito)
                {
                    MessageBox.Show("Película guardada correctamente.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("No se pudo guardar la película.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la película: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cboGenero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboClasificacion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void lblSinopsis_Click(object? sender, EventArgs e)
        {
        }
    }

}