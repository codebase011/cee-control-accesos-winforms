using System;
using System.Windows.Forms;

namespace CAPORTMSQL_v2_prueba
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
