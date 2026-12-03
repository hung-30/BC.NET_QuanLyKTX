using System;
using System.Windows.Forms;
using QuanLyKTX.GUI;

namespace QuanLyKTX
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmLogin());
        }
    }
}
