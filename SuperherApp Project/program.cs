using System;
using System.Windows.Forms;

namespace SuperheroApp
{
    static class Program
    {
        [STAThread] // Required for Windows Forms
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm()); // Start your main form
        }
    }
}
