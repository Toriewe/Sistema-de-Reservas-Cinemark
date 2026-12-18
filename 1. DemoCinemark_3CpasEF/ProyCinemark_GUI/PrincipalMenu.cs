using ProyReservasCinemark_GUI;

namespace ProyCinemark_GUI
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            IsMdiContainer = true;
        }

        private void AbrirHijo(Form formulario)
        {
            foreach (Form hijo in MdiChildren.ToArray())
                hijo.Close();

            formulario.MdiParent = this;
            formulario.WindowState = FormWindowState.Maximized;
            formulario.Show();
        }

        private void clienteToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirHijo(new ClienteMan01());
        }

        private void películaToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirHijo(new PeliculaMan01());
        }

        private void funcionesToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirHijo(new FuncionMan01());
        }

        private void pagosToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirHijo(new ConsultaPagosCliente());
        }

        private void salirToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var respuesta = MessageBox.Show(
                "¿Estás seguro de que deseas salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}