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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Enter activa el botón Ingresar
            this.AcceptButton = btnIngresar;

            // Opcional: Escape también cierra el formulario
            this.CancelButton = btnCerrar;
        }


        private readonly UsuarioBL _usuarioBL = new UsuarioBL();

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = _usuarioBL.IniciarSesion(
                    txtUsuario.Text,
                    txtContrasena.Text);

                if (usuario == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                    txtContrasena.Clear();
                    txtUsuario.Focus();
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo validar el acceso.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lnkRegistrarse_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var formulario = new RegistroUsuario();
            formulario.ShowDialog(this);
        }
    }
}
