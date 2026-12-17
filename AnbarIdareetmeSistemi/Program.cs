using System;
using System.Windows.Forms;

namespace AnbarIdareetmeSistemi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
