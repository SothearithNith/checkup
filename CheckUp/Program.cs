using CheckUp.Page;
using CheckUp.Page.home;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace CheckUp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        public static FirstPage firstPage;
        public static loginPage loginPage;
        public static MainForm main;
        public static MainGeneral general;
              

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            firstPage = new FirstPage();
            Application.Run(firstPage);
            firstPage.Close();

            back:
            loginPage = new loginPage();
            main = new MainForm();
            general = new MainGeneral();

            Application.Run(loginPage);
            if (loginPage.isMain) { 
                Application.Run(main);
                if(main.isLogout)
                    goto back;
            }
            else if(loginPage.isGeneral) {
                Application.Run(general);
                if(general.isLogout)
                    goto back;
            }
        }

        public static System.Drawing.Image CopyImage(string path){
            System.Drawing.Image img;
            using (Bitmap bmpTemp = new Bitmap(path)){
                img = new Bitmap(bmpTemp);
                return img;
            }
        }

        public static string Connect = @"Data Source=.\SqlExpress; Initial Catalog= checkUp; Integrated Security= True;";
    }
}
