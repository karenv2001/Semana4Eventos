using System;
using System.Windows.Forms;

namespace InventarioEventos
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Iniciar estilos visuales del sistema
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cargar el formulario principal
            Application.Run(new Form1());
        }
    }
}
