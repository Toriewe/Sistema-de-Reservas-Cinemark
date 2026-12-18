using ProyCinemark_BE;
using ProyCinemark_BL;
using System;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class FuncionMan03 : Form
    {
        private readonly FuncionBL _funcionBL = new FuncionBL();
        private readonly FuncionCatalogoBL _catalogoBL =
            new FuncionCatalogoBL();

        private readonly int _codigoFuncion;
        private bool _cargandoCombos;
        private bool _cierreConfirmado;

        public FuncionMan03(int codigoFuncion)
        {
            InitializeComponent();
            _codigoFuncion = codigoFuncion;
        }

        private void Funciones03_Load(object sender, EventArgs e)
        {
            try
            {
                CargarCombos();

                FuncionBE? funcion =
                    _funcionBL.ConsultarFuncion(_codigoFuncion);

                if (funcion == null)
                {
                    MessageBox.Show("No se encontró la función.");
                    _cierreConfirmado = true;
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                DateOnly fechaActual = DateOnly.FromDateTime(DateTime.Today);

                if (funcion.FechaFuncion < fechaActual)
                {
                    MessageBox.Show(
                        "No se puede modificar una función cuya fecha ya pasó.",
                        "Fecha pasada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _cierreConfirmado = true;
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                dtpFecha.MinDate = DateTime.Today;
                dtpFecha.Value =
                    funcion.FechaFuncion.ToDateTime(TimeOnly.MinValue);

                lblCodigo.Text = funcion.CodigoFuncion.ToString();

                _cargandoCombos = true;
                cboProyeccion.SelectedValue =
                    funcion.CodigoTipoProyeccion;
                cboSede.SelectedValue = funcion.CodigoSede;
                cboPelicula.SelectedValue = funcion.CodigoPelicula;
                _cargandoCombos = false;

                CargarSalas(funcion.CodigoSede);
                cboSala.SelectedValue = funcion.CodigoSala;

                dtpFecha.Value =
                    funcion.FechaFuncion.ToDateTime(TimeOnly.MinValue);

                dtpInicio.Value =
                    DateTime.Today.Add(funcion.HoraInicio.ToTimeSpan());

                dtpFin.Value =
                    DateTime.Today.Add(funcion.HoraFin.ToTimeSpan());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los datos de la función.\n\n"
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

                var proyecciones =
                    _catalogoBL.ListarTiposProyeccion();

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

        private void CargarSalas(int codigoSede)
        {
            var salas = _catalogoBL.ListarSalas(codigoSede);

            cboSala.DataSource = null;
            cboSala.DisplayMember = nameof(SalaBE.CodigoSala);
            cboSala.ValueMember = nameof(SalaBE.CodigoSala);
            cboSala.DataSource = salas;
            cboSala.Enabled = salas.Count > 0;
        }

        private void cboSede_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_cargandoCombos)
                return;

            if (int.TryParse(
                    cboSede.SelectedValue?.ToString(),
                    out int codigoSede) &&
                codigoSede > 0)
            {
                try
                {
                    CargarSalas(codigoSede);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudieron cargar las salas.\n\n"
                        + ex.GetBaseException().Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                cboSala.DataSource = null;
                cboSala.Enabled = false;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                    cboSede.SelectedValue?.ToString(),
                    out int codigoSede) ||
                codigoSede <= 0 ||
                !int.TryParse(
                    cboSala.SelectedValue?.ToString(),
                    out int codigoSala) ||
                codigoSala <= 0 ||
                !int.TryParse(
                    cboPelicula.SelectedValue?.ToString(),
                    out int codigoPelicula) ||
                codigoPelicula <= 0 ||
                string.IsNullOrWhiteSpace(
                    cboProyeccion.SelectedValue?.ToString()))
            {
                MessageBox.Show(
                    "Selecciona un tipo de proyección, sede, sala y película.");
                return;
            }

            try
            {
                var funcion = new FuncionBE
                {
                    CodigoFuncion = _codigoFuncion,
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

                if (!_funcionBL.ActualizarFuncion(funcion))
                {
                    MessageBox.Show("No se pudo actualizar la función.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar la función.\n\n"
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

        private void Funciones03_FormClosing(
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