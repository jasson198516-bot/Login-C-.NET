using Login3Capas.Negocio;
using System;
using System.Windows.Forms;

namespace Login3Capas.Presentacion
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            

            var servicio = new UsuarioService();
            Application.Run(new Form1(servicio));
        }
    }
}
