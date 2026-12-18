using ProyCinemark_BE;
using ProyCinemark_BL;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class FuncionMan02 : Form
    {
        private readonly FuncionBL _funcionBL = new FuncionBL();
        private readonly FuncionCatalogoBL _catalogoBL =
            new FuncionCatalogoBL();

        private bool _cargandoCombos;
        private bool _cierreConfirmado;

        public FuncionMan02()
        {
            InitializeComponent();
        }

        private void Funciones02_Load(object sender, EventArgs e)
        {
            try
            {
                dtpFecha.MinDate = DateTime.Today;
                dtpFecha.Value = DateTime.Today;
                CargarCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los datos para la función.\n\n"
                    + ex.GetBaseException().Message,
                    "Error al cargar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarCombos()
        {
            _cargandoCombos = true;

            try
            {
                cboProyeccion.DropDownStyle = ComboBoxStyle.DropDownList;
                cboSede.DropDownStyle = ComboBoxStyle.DropDownList;
                cboPelicula.DropDownStyle = ComboBoxStyle.DropDownList;
                cboSala.DropDownStyle = ComboBoxStyle.DropDownList;

                var proyecciones = _catalogoBL.ListarTiposProyeccion();
                proyecciones.Insert(0, new TipoProyeccionBE
                {
                    CodigoTipoProyeccion = "",
                    NombreTipo = "--Seleccione--"
                });

                cboProyeccion.DisplayMember =
                    nameof(TipoProyeccionBE.NombreTipo);
                cboProyeccion.ValueMember =
                    nameof(TipoProyeccionBE.CodigoTipoProyeccion);
                cboProyeccion.DataSource = proyecciones;
                cboProyeccion.SelectedIndex = 0;

                var sedes = _catalogoBL.ListarSedes();
                sedes.Insert(0, new SedeBE
                {
                    CodigoSede = 0,
                    NomSede = "--Seleccione--"
                });

                cboSede.DisplayMember = nameof(SedeBE.NomSede);
                cboSede.ValueMember = nameof(SedeBE.CodigoSede);
                cboSede.DataSource = sedes;
                cboSede.SelectedIndex = 0;

                var peliculas = _catalogoBL.ListarPeliculas();
                peliculas.Insert(0, new PeliculaBE
                {
                    CodigoPelicula = 0,
                    NomPelicula = "--Seleccione--"
                });

                cboPelicula.DisplayMember =
                    nameof(PeliculaBE.NomPelicula);
                cboPelicula.ValueMember =
                    nameof(PeliculaBE.CodigoPelicula);
                cboPelicula.DataSource = peliculas;
                cboPelicula.SelectedIndex = 0;

                cboSala.DataSource = null;
                cboSala.Enabled = false;
            }
            finally
            {
                _cargandoCombos = false;
            }
        }

        private void cboSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargandoCombos)
                return;

            try
            {
                cboSala.DataSource = null;
                cboSala.Enabled = false;

                if (cboSede.SelectedValue == null ||
                    !int.TryParse(
                        cboSede.SelectedValue.ToString(),
                        out int codigoSede) ||
                    codigoSede <= 0)
                {
                    return;
                }

                List<SalaBE> salas =
                    _catalogoBL.ListarSalas(codigoSede);

                cboSala.DisplayMember = nameof(SalaBE.CodigoSala);
                cboSala.ValueMember = nameof(SalaBE.CodigoSala);
                cboSala.DataSource = salas;
                cboSala.Enabled = salas.Count > 0;

                if (salas.Count == 0)
                {
                    MessageBox.Show(
                        "La sede seleccionada no tiene salas activas.",
                        "Sin salas disponibles",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar las salas de la sede.\n\n"
                    + ex.GetBaseException().Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                    cboProyeccion.SelectedValue?.ToString()))
            {
                MessageBox.Show("Selecciona un tipo de proyección.");
                return;
            }

            if (!int.TryParse(
                    cboSede.SelectedValue?.ToString(),
                    out int codigoSede) ||
                codigoSede <= 0)
            {
                MessageBox.Show("Selecciona una sede.");
                return;
            }

            if (!int.TryParse(
                    cboSala.SelectedValue?.ToString(),
                    out int codigoSala) ||
                codigoSala <= 0)
            {
                MessageBox.Show("Selecciona una sala activa.");
                return;
            }

            if (!int.TryParse(
                    cboPelicula.SelectedValue?.ToString(),
                    out int codigoPelicula) ||
                codigoPelicula <= 0)
            {
                MessageBox.Show("Selecciona una película.");
                return;
            }

            try
            {
                var funcion = new FuncionBE
                {
                    CodigoTipoProyeccion =
                        cboProyeccion.SelectedValue!.ToString()!,
                    CodigoSede = codigoSede,
                    CodigoSala = codigoSala,
                    CodigoPelicula = codigoPelicula,
                    FechaFuncion =
                        DateOnly.FromDateTime(dtpFecha.Value),
                    HoraInicio =
                        TimeOnly.FromDateTime(dtpInicio.Value),
                    HoraFin =
                        TimeOnly.FromDateTime(dtpFin.Value),
                    Estado = true
                };

                if (!_funcionBL.InsertarFuncion(funcion))
                {
                    MessageBox.Show("No se pudo registrar la función.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar la función.\n\n"
                    + ex.GetBaseException().Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir sin guardar?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _cierreConfirmado = true;
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void Funciones02_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || _cierreConfirmado)
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir sin guardar?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _cierreConfirmado = true;
                DialogResult = DialogResult.Cancel;
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}