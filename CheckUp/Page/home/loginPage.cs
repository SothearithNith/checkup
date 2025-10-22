using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page.home
{
    public partial class loginPage : Form
    {
        public loginPage()
        {
            InitializeComponent();
        }

        public bool isLogin = false;
        public bool isGeneral = false;
        public bool isMain = false;
        UserLogin login = new UserLogin();

        private void ShowLogin(){
            login.Dock = DockStyle.Fill;
            login.txtUser.Focus();
            pdLogin.Controls.Clear();
            pdLogin.Controls.Add(login);
        }

        public void loginPage_Load(object sender, EventArgs e)
        {
            ShowLogin();
        }
    }
}
