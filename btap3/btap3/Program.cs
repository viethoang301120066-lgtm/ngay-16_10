using System;
using System.Windows.Forms;

namespace btap3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain()); // Chạy Form Main
        }
    }
}