using System;
using System.Windows.Forms;
using SophiaAgi.Siniflar;

namespace SophiaAgi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            VeriDeposu.BaslangicVerileriniYukle();

            Application.Run(new FrmGiris());
        }
    }
}
