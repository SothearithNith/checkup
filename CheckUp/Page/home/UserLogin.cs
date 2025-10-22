using Bunifu.UI.WinForms;
using CheckUp.Page.Classes;
using CheckUp.Page.Message;
using Dapper;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CheckUp.Page.home
{
    public partial class UserLogin : UserControl
    {      
        public UserLogin()
        {
            InitializeComponent();
        }

        public bool hideP = false;
        public bool iSI = false;      
        General general = new General();

        private void la_about_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserAbout about = new UserAbout() { Dock = DockStyle.Fill };

            pdLogin.Controls.Clear();
            pdLogin.Controls.Add(about);
        }

        private void la_signUp_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserRegister register = new UserRegister();
            var con = new frConfrim();
            con.ShowInTaskbar = false;
            con.ShowDialog();
            if(con.isConfirm){
                pdLogin.Controls.Clear();
                pdLogin.Controls.Add(register);
            }
            else{
                var log = new loginPage();
                log.loginPage_Load(null, null);
            }
        }


        private void imgCover_MouseHover_1(object sender, EventArgs e)
        {
            imgCover.Size = new System.Drawing.Size(750, 790);
            imgCover.Location = new System.Drawing.Point(678, 8);
        }

        private void imgCover_MouseLeave_1(object sender, EventArgs e)
        {
            imgCover.Size = new System.Drawing.Size(739, 770);
            imgCover.Location = new System.Drawing.Point(689, 19);
        }

        private void imgShow_Click(object sender, EventArgs e)
        {
            if (!hideP){
                txtPass.UseSystemPasswordChar = false;
                hideP = true;
                imgShow.Image = CheckUp.Properties.Resources.icons8_closed_eye_24;
                imgShow.Image = CheckUp.Properties.Resources.icons8_eye;
            }
            else{
                txtPass.UseSystemPasswordChar = true;
                hideP = false;
                imgShow.Image = CheckUp.Properties.Resources.icons8_eye;
                imgShow.Image = CheckUp.Properties.Resources.icons8_closed_eye_24;
            }
        }

        private void txtUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
                bttSignIn_Click(null, null);
        }

        private void txtPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                bttSignIn_Click(null, null);
        }

        private void bttSignIn_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;
            UserRepository repository = new UserRepository();
            string userStatus = repository.ValidateUser(user, pass);

            Properties.Settings.Default.Username = user;
            Properties.Settings.Default.Password = pass;
            Properties.Settings.Default.Display = true;
            Properties.Settings.Default.Save();

            if(txtUser.Text == "" || txtPass.Text == "") {
                general.Invalid("Please fill on username and password!!");
                txtUser.Focus();
            }
            else if (userStatus == "Admin"){
                Program.loginPage.isMain = true;
                Program.loginPage.Close();
            }
            else if (userStatus == "General staff"){
                Program.loginPage.isGeneral = true;
                Program.loginPage.Close();
            }  
            else{
                general.Invalid("Incorrect username or password. Please try again.");
                txtUser.Focus();
            }
        }

        private void UserLogin_Load(object sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void la_forgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var forgot = new ForgotPass();
            forgot.ShowInTaskbar = false;
            forgot.ShowDialog();
        }
    }

    public class UserRepository
    {
        public string ValidateUser(string username, string password)
        {
            using (IDbConnection db = new SqlConnection(Program.Connect))
            {
                string sql = "SELECT Status FROM tbl_account WHERE [user] = @user AND [pass] = @pass";
                var status = db.QueryFirstOrDefault<string>(sql, new { User = username, Pass = password });

                if (string.Equals(status, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return "Admin";
                }
                else if (string.Equals(status, "General Staff", StringComparison.OrdinalIgnoreCase))
                {
                    return "General staff";
                }
                else
                {
                    return "Invalid";
                }
            }
        }
    }

}
