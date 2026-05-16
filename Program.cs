using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Farmland_Managementsystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            frmsplash splash = new frmsplash();
            splash.ShowDialog();

            frmlogin login = new frmlogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new frmhome());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}

