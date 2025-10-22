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
    public partial class ForgotPass : Form
    {
        public ForgotPass()
        {
            InitializeComponent();
        }

        General general = new General();
        Img_Sql img_sql = new Img_Sql();

        private void txtUser_MouseEnter(object sender, EventArgs e)
        {
            if (txtUser.Text == "Enter username"){
                la_user.Text = "Enter username";
                txtUser.Text = "";
            }
        }

        private void txtUser_MouseLeave(object sender, EventArgs e)
        {
            la_user.Text = "Enter username";
            if (!string.IsNullOrEmpty(la_user.Text))
                la_user.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtUser.Text == "Enter username")
                la_user.Text = "";
        }

        private void txtNewPass_MouseEnter(object sender, EventArgs e)
        {
            if (txtNewPass.Text == "Enter new password"){
                la_pass.Text = "Enter new password";
                txtNewPass.Text = "";
            }
        }

        private void txtNewPass_MouseLeave(object sender, EventArgs e)
        {
            la_pass.Text = "Enter new password";
            if (!string.IsNullOrEmpty(la_pass.Text))
                la_pass.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtNewPass.Text == "Enter new password")
                la_pass.Text = "";
        }

        private void bttSearch_MouseHover(object sender, EventArgs e)
        {
            ToolTipMessage.SetToolTip(bttSearch, "Click for chec your username.");
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            int id = 0;
            string name = "";
            string queryId = "SELECT ta.id_staff FROM tbl_account ta WHERE ta.[user] = @Name";
            string query = "SELECT name, gender, img FROM tbl_staffs ts WHERE id = @id";

            if (string.IsNullOrEmpty(user))
                general.Invalid("Please fill on username first!!");
            else { 
                using (var conn = new SqlConnection(Program.Connect)){
                    try{
                        conn.Open();
                        using (var cmdId = new SqlCommand(queryId, conn)){
                            cmdId.Parameters.AddWithValue("@Name", user);
                            using (var readId = cmdId.ExecuteReader()){
                                if (readId.Read()){
                                    id = Convert.ToInt32(readId["id_staff"]);
                                }
                                else{
                                    general.Invalid("Username not found with " + user + ", please try again!!");
                                    return;
                                }
                            }
                        }

                        using (var cmd = new SqlCommand(query, conn)){
                            cmd.Parameters.AddWithValue("@id", id);
                            using (var read = cmd.ExecuteReader()){
                                if (read.Read()){
                                    name = read["name"].ToString();
                                    string gender = read["gender"].ToString().ToLower();
                                    string title = gender == "male" ? "Mr." : (gender == "female" ? "Ms." : "");
                                    general.Success("Welcome " + title + " "+  name);
                                    byte[] pic = (byte[])read["img"];
                                    Image img = img_sql.ConvertByteArrayToImage(pic);
                                    imgProfile.Image = img;

                                    txtNewPass.Enabled = true;
                                }
                            }
                        }
                    }catch (Exception ex){general.Invalid("Error: " + ex.Message);}
                }
            }
        }

        private void txtUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter) 
                bttSearch_Click(null, null);
        }

        private void bttUpdate_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtNewPass.Text;
            string query = "UPDATE tbl_account SET [pass] = @pass WHERE [user] = @user";

            if (txtUser.Text == "Enter username" || txtUser.Text == "" || txtNewPass.Text == "Enter new password" || txtNewPass.Text == "")
                general.Invalid("Please fill on username and password!!");
            else { 
                using(var conn = new SqlConnection(Program.Connect)) {
                    try { 
                        conn.Open();
                        var cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.Parameters.AddWithValue("@user", user);
                    
                        int up = cmd.ExecuteNonQuery();
                        if (up > 0)
                            general.Success("Password have changed successfully.");
                    }catch(Exception ex) { general.Invalid("Error : " + ex.Message); }
                }
            }
        }
    }
}
