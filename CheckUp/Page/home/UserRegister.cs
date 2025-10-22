using CheckUp.Page.Classes;
using NSRFile;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page.home
{
    public partial class UserRegister : UserControl
    {
        public UserRegister()
        {
            InitializeComponent();            
        }

        bool hideP = false;
        General general = new General();
        Helper helper = new Helper();

        void Display() {
            int id = Properties.Settings.Default.id_re;
            string user = txtUser.Text;
            string pass = txtPass.Text;
            string status = "General staff";
            string query = "INSERT INTO tbl_account(id_staff, [user], [pass], status) VALUES(@id_staff, @user, @pass, @status)";

            using (var conn = new SqlConnection(Program.Connect)){
                try{
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_staff", id);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    cmd.Parameters.AddWithValue("@status", status);

                    int add = cmd.ExecuteNonQuery();
                    if (add > 0) {
                        general.Success("Account register successfully!!");
                        helper.ClearTextBox(pdRegister);
                    }
                }catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        private void la_signIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var login = new UserLogin();

            pdRegister.Controls.Clear();
            pdRegister.Controls.Add(login);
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

        private void UserRegister_Load(object sender, EventArgs e)
        {
            la_name.Text = "Mr/Ms. " + Properties.Settings.Default.name_re;

        }

        private void bttSignIn_Click(object sender, EventArgs e)
        {
            Display();
        }
    }
}
