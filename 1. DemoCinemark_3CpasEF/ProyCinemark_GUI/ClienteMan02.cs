using ProyCinemark_BE;
using ProyCinemark_BL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProyReservasCinemark_GUI
{
    public partial class ClienteMan02 : Form
    {
        private readonly int _codigoCliente;
        private readonly ClienteBL _clienteBL = new ClienteBL();
        private readonly UbigeoBL _ubigeoBL = new UbigeoBL();

        public ClienteMan02()
        {
            InitializeComponent();
        }

        // Constructor usado para actualizar un cliente existente.
        public ClienteMan02(int codigoCliente) : this()
        {
            _codigoCliente = codigoCliente;
            Text = "Actualizar cliente";
            btnGrabar.Text = "Actualizar";
        }

        private void ClienteMan02_Load(object sender, EventArgs e)
        {
            try
            {
                chkActivo.Checked = _codigoCliente == 0;

                // El nacimiento es opcional; el check indica si se ingresó una fecha.
                dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
                dtpFechaNacimiento.ShowCheckBox = true;
                dtpFechaNacimiento.MaxDate = DateTime.Today;
                dtpFechaNacimiento.Value = DateTime.Today;
                dtpFechaNacimiento.Checked = false;

                // La base admite F, M y O. La fecha y el sexo pueden quedar vacíos.
                if (!cboSexo.Items.Contains("O"))
                    cboSexo.Items.Add("O");
                if (cboSexo.Items.Count > 0)
                    cboSexo.SelectedIndex = 0;

                CargarUbigeos();

                if (_codigoCliente > 0)
                    CargarCliente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la información del formulario.\n\n"
                    + ex.GetBaseException().Message,
                    "Error al cargar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarUbigeos()
        {
            lblDistrito.Text = "Ubigeo:";

            var ubigeos = _ubigeoBL.ListarUbigeos();
            ubigeos.Insert(0, new UbigeoBE());

            cboDistrito.DisplayMember = nameof(UbigeoBE.Descripcion);
            cboDistrito.ValueMember = nameof(UbigeoBE.CodigoUbigeo);
            cboDistrito.DataSource = ubigeos;
            cboDistrito.SelectedIndex = 0;
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();
                string dni = txtDNI.Text.Trim();
                string correo = txtCorreo.Text.Trim();
                string telefono = txtTelefono.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre) ||
                    string.IsNullOrWhiteSpace(apellido) ||
                    string.IsNullOrWhiteSpace(dni))
                {
                    MessageBox.Show("Ingresa nombres, apellidos y DNI.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(
                Convert.ToString(cboDistrito.SelectedValue)))
                {
                    MessageBox.Show("Selecciona un UBIGEO.");
                    return;
                }

                if (dtpFechaNacimiento.Checked &&
                    dtpFechaNacimiento.Value.Date > DateTime.Today)
                {
                    MessageBox.Show("La fecha de nacimiento no puede ser futura.");
                    return;
                }

                var cliente = new ClienteBE
                {
                    NomCliente = nombre,
                    ApellCliente = apellido,
                    Dni = dni,
                    CorreoCliente = string.IsNullOrWhiteSpace(correo) ? null : correo,
                    TelCliente = string.IsNullOrWhiteSpace(telefono) ? null : telefono,
                    FechaNaciCliente = dtpFechaNacimiento.Checked
                        ? dtpFechaNacimiento.Value.Date
                        : null,
                    Sexo = cboSexo.SelectedIndex > 0
                        ? cboSexo.SelectedItem?.ToString()
                        : null,
                    CodigoUbigeo = cboDistrito.SelectedValue.ToString()!,
                    Estado = chkActivo.Checked
                };

                bool guardado;

                if (_codigoCliente == 0)
                {
                    guardado = _clienteBL.InsertarCliente(cliente);
                }
                else
                {
                    cliente.CodigoCliente = _codigoCliente;
                    guardado = _clienteBL.ActualizarCliente(cliente);
                }

                if (!guardado)
                {
                    MessageBox.Show(
                        _codigoCliente == 0
                            ? "No se pudo registrar el cliente."
                            : "No se pudo actualizar el cliente.");
                    return;
                }

                MessageBox.Show(
                    _codigoCliente == 0
                        ? "Cliente registrado correctamente."
                        : "Cliente actualizado correctamente.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message;
                if (ex.InnerException is not null &&
                    ex is not ArgumentException &&
                    !mensaje.Contains("DNI", StringComparison.OrdinalIgnoreCase))
                {
                    mensaje += "\n\nDetalle: " + ex.GetBaseException().Message;
                }

                MessageBox.Show(
                    mensaje,
                    "No se pudo guardar el cliente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarCliente()
        {
            ClienteBE? cliente = _clienteBL.ConsultarCliente(_codigoCliente);

            chkActivo.Checked = cliente.Estado;

            if (cliente == null)
            {
                MessageBox.Show("No se encontró el cliente.");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtNombre.Text = cliente.NomCliente;
            txtApellido.Text = cliente.ApellCliente;
            txtDNI.Text = cliente.Dni;
            txtCorreo.Text = cliente.CorreoCliente ?? "";
            txtTelefono.Text = cliente.TelCliente ?? "";

            if (cliente.FechaNaciCliente.HasValue)
            {
                dtpFechaNacimiento.Value = cliente.FechaNaciCliente.Value.Date;
                dtpFechaNacimiento.Checked = true;
            }
            else
            {
                dtpFechaNacimiento.Value = DateTime.Today;
                dtpFechaNacimiento.Checked = false;
            }

            cboSexo.SelectedItem = cliente.Sexo;
            if (cboSexo.SelectedIndex < 0 && cboSexo.Items.Count > 0)
                cboSexo.SelectedIndex = 0;

            cboDistrito.SelectedValue = cliente.CodigoUbigeo;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Para cerrar el formulario, confirmamos la cancelación.
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea cancelar y cerrar sin guardar?",
                "Confirmar cancelación",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.OK)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void cboDistrito_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void txt_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}

