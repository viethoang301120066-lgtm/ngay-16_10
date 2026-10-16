using System;
using System.Windows.Forms;

namespace btap2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Khởi chạy chính xác Form1
            Application.Run(new Form1());
        }
    }
}