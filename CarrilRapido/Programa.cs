using System;
using System.Windows.Forms;

namespace CarrilRapido
{
    static class Programa
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormularioJuego());
        }
    }
}
