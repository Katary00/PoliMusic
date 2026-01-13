using System;
using System.Windows.Forms;
using WinAppPoliMusicV0.Forms;

namespace WinAppPoliMusicV0
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // OPCIÓN 1: Iniciar directo con Login (sin splash)
            // Application.Run(new FrmLogin());

            // OPCIÓN 2: Iniciar con Splash Screen (recomendado)
            Application.Run(new FrmSplash());

            // OPCIÓN 3: Iniciar con Login mejorado (con animaciones)
            // Application.Run(new FrmLoginEnhanced());
        }
    }
}