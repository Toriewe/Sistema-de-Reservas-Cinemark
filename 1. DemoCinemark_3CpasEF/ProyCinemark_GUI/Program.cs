
using System;
using System.Windows.Forms;

namespace ProyCinemark_GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var login = new Login();

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Menu());
            }
        }
    }
}
