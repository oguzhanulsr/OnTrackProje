using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DotNetEnv;

namespace OnTrack
{
    internal static class Program
    {
        
        /// Uygulamanın ana girdi noktası.
        
        [STAThread]
        static void Main()
        {
            Env.Load();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.LoginForm());
        }
    }
}