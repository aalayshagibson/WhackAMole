using System;
using System.Windows.Forms;

namespace WhackAMole
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Classic startup works across .NET 6/7/8+
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PresentationLayer.FrmStopwatch());
        }
    }
}
