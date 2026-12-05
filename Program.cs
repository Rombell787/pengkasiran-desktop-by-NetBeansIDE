using System;
using System.Windows.Forms;
using Desktop_Kasir.Data;
using Desktop_Kasir.Forms;

namespace Desktop_Kasir
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseHelper.Initialize();

            Application.Run(new FormLogin());
        }
    }
}
