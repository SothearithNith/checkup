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

namespace CheckUp.Page.Account
{
    public partial class frAccount : Form
    {
        public frAccount()
        {
            InitializeComponent();
        }

        Helper helper = new Helper();
        General general = new General();

        private void bttSearch_MouseHover(object sender, EventArgs e)
        {
            guna2HtmlToolTip1.SetToolTip(bttSearch, "Click for check identity!!");
        }

        private void txtId_MouseEnter(object sender, EventArgs e)
        {
            if (txtId.Text == "Enter identity") {
                la_id.Text = "Enter identity";
                txtId.Text = "";
            }
        }

        private void txtId_MouseLeave(object sender, EventArgs e)
        {
            la_id.Text = "Enter identity";
            if (!string.IsNullOrEmpty(txtId.Text))
                la_id.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtId.Text == "Enter identity")
                la_id.Text = "";
        }

        private void bunifuTextBox1_MouseEnter(object sender, EventArgs e)
        {
            if (txtName.Text == "Staff name")
            {
                la_name.Text = "Staff name";
                txtName.Text = "";
            }
        }

        private void bunifuTextBox1_MouseLeave(object sender, EventArgs e)
        {
            la_name.Text = "Staff name";
            if (!string.IsNullOrEmpty(txtName.Text))
                la_name.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtName.Text == "Staff name")
                la_name.Text = "";
        }

        private void bunifuTextBox2_MouseEnter(object sender, EventArgs e)
        {
            if (txtUser.Text == "Enter username")
            {
                la_user.Text = "Enter username";
                txtUser.Text = "";
            }
        }

        private void bunifuTextBox2_MouseLeave(object sender, EventArgs e)
        {
            la_user.Text = "Enter username";
            if (!string.IsNullOrEmpty(txtUser.Text))
                la_user.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtUser.Text == "Enter username")
                la_user.Text = "";
        }

        private void bunifuTextBox3_MouseEnter(object sender, EventArgs e)
        {
            if (txtPass.Text == "Enter password")
            {
                la_pass.Text = "Enter password";
                txtPass.Text = "";
            }
        }

        private void bunifuTextBox3_MouseLeave(object sender, EventArgs e)
        {
            la_pass.Text = "Enter password";
            if (!string.IsNullOrEmpty(txtPass.Text))
                la_pass.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtPass.Text == "Enter password")
                la_pass.Text = "";
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(txtId.Text, out id);
            string query = "SELECT name FROM tbl_staffs WHERE id = @id";
            string check = "SELECT id_staff FROM tbl_account WHERE id_staff = @id_staff";

            using (var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmdCheck = new SqlCommand(check, conn);
                    cmdCheck.Parameters.AddWithValue("@id_staff", id);

                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    var readerCheck = cmdCheck.ExecuteReader();
                    if (readerCheck.Read()) {
                        guna2HtmlToolTip1.SetToolTip(bttSearch, "Identity " + id + " already exists.");
                        txtUser.Enabled = txtPass.Enabled = false;
                        txtName.Text = "";
                    }
                    else {
                        readerCheck.Close();
                        var reader = cmd.ExecuteReader();
                        if (reader.Read()) {
                            txtUser.Enabled = txtPass.Enabled = true;
                            txtName.Text = reader["name"].ToString();
                        }
                        else {
                            general.Invalid("Identity not found with " + id + ", try agian!!");                         
                            txtName.Text = "";
                        }
                        reader.Close();
                    }
                    conn.Close();
                } catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                bttSearch_Click(null, null);
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(txtId.Text, out id);
            string user = txtUser.Text;
            string pass = txtPass.Text;
            string status = "General staff";

            if (la_subTilte.Text == "Update Account Information") {
                string query = "UPDATE tbl_account SET [user] = @user, [pass] = @pass WHERE id_staff = @id_staff";

                using(var conn = new SqlConnection(Program.Connect)) {
                    try { 
                        conn.Open();
                        var cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id_staff", id);
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.Parameters.AddWithValue("@pass", pass);

                        int up = cmd.ExecuteNonQuery();
                        if(up>0) {
                            general.Success("Data update successfully!!");                          
                            this.Close();
                        }
                    }
                    catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
                }
            }
            else if (txtId.Text == "Enter identity" || txtId.Text == "" || txtUser.Text == "Enter username" || txtUser.Text == "" || txtPass.Text == "Enter password" || txtPass.Text == "")
                general.Invalid("Please fill on textbox!!");
            else {
                string query = "INSERT INTO tbl_account(id_staff, [user], [pass], status) VALUES(@id_staff, @user, @pass, @status)";

                using (var conn = new SqlConnection(Program.Connect)) {
                    try {
                        conn.Open();
                        var cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id_staff", id);
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.Parameters.AddWithValue("@status", status);

                        int add = cmd.ExecuteNonQuery();
                        if (add > 0) {
                            general.Success("Data saved successfully!!");
                            helper.ClearTextBox(pa_account);
                        }
                        conn.Close();
                    } catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
                }
            }
        }
    }
}
