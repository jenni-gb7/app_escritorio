using System;
using System.Windows.Forms;
using AppSCC.vista;

namespace AppSCC
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form5()); 
        }
    }
}
