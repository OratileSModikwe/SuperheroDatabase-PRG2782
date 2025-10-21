using SuperheroApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Superheropp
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


