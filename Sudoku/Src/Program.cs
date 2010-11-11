using System;
using System.Windows.Forms;

namespace Sudoku
{

    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //
            Form1 f = new Form1();
            f.StartPosition = FormStartPosition.Manual;
            f.Location = new System.Drawing.Point(78, 74);
            //
            Application.Run(f);
        }
    }

}