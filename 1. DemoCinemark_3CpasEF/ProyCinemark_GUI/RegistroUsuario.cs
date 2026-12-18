using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProyCinemark_BL;

namespace ProyCinemark_GUI
{
    public partial class RegistroUsuario : Form
    {
        public RegistroUsuario()
        {
            InitializeComponent();
            AcceptButton = btnRegistrar;
            CancelButton = btnCancelar;
        }

        private void RegistroUsuario_Load(object sender, EventArgs e)
        {

        }

        private readonly UsuarioBL _usuarioBL = new UsuarioBL();

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;
            string confirmar = txtConfirmar.Text;

            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("Ingresa un nombre de usuario.");
                txtUsuario.Focus();
                return;
            }

            if (contrasena != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                txtConfirmar.Clear();
                txtConfirmar.Focus();
                return;
            }

            try
            {
                _usuarioBL.RegistrarUsuario(usuario, contrasena);

                MessageBox.Show("Cuenta creada. Ahora puedes iniciar sesión.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Revisa los datos");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se pudo crear la cuenta");
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Ocurrió un error al guardar la cuenta. Verifica la conexión con la base de datos.",
                    "Error");
            }
        }
    }
}
