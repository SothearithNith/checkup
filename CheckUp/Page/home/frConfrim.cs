using CheckUp.Page.Classes;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CheckUp.Page.home
{
    public partial class frConfrim : Form
    {
        public frConfrim()
        {
            InitializeComponent();
        }

        public bool isConfirm = false;

        General general = new General();

        private void txtId_MouseEnter(object sender, EventArgs e)
        {
            if (txtId.Text == "Enter identity"){
                la_id.Text = "Enter identity";
                txtId.Text = "";
            }
        }

        private void txtId_MouseLeave(object sender, EventArgs e)
        {
            la_id.Text = "Enter identity";
            if (!string.IsNullOrEmpty(la_id.Text))
                la_id.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtId.Text == "Enter identity")
                la_id.Text = "";
        }

        private void txtName_MouseEnter(object sender, EventArgs e)
        {
            if(txtName.Text == "Enter name") {
                la_name.Text = "Enter name";
                txtName.Text = "";
            }
        }

        private void txtName_MouseLeave(object sender, EventArgs e)
        {
            la_name.Text = "Enter name";
            if(!string.IsNullOrEmpty(la_name.Text))
                la_name.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtName.Text == "Enter name")
                la_name.Text = "";
        }

        private void txtPosition_MouseEnter(object sender, EventArgs e)
        {
            if(txtPosition.Text == "Enter position") {
                la_position.Text = "Enter position";
                txtPosition.Text = "";
            }
        }

        private void txtPosition_MouseLeave(object sender, EventArgs e)
        {
            la_position.Text = "Enter position";
            if(!string.IsNullOrEmpty(la_position.Text))
                la_position.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtPosition.Text == "Enter position")
                la_position.Text = "";
        }

        private void bttCheck_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(txtId.Text, out id);
            string name = txtName.Text;
            string position = txtPosition.Text;         

            if (txtId.Text == "Enter identity" || txtId.Text == "" || txtName.Text == "Enter name" || txtName.Text == "" || txtPosition.Text == "Enter position" || txtPosition.Text == "")
                general.Invalid("Please fill in all the text boxes!!");
            else{
                string query = "SELECT COUNT(1) FROM tbl_staffs WHERE Id = @Id AND name = @name AND position = @position";
                string queryCheck = "SELECT COUNT(1) FROM tbl_account ta JOIN tbl_staffs ts ON ta.id_staff = ts.id WHERE ts.id = @id AND ts.name = @name AND ts.position = @position";

                using (var conn = new SqlConnection(Program.Connect)){
                    try {
                        conn.Open();
                        using (var cmd = new SqlCommand(query, conn)){
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@position", position);

                            int staffExists = (int)cmd.ExecuteScalar();
                            if (staffExists > 0){
                                using (var cmdCheck = new SqlCommand(queryCheck, conn)){
                                    cmdCheck.Parameters.AddWithValue("@id", id);
                                    cmdCheck.Parameters.AddWithValue("@name", name);
                                    cmdCheck.Parameters.AddWithValue("@position", position);

                                    int accountExists = (int)cmdCheck.ExecuteScalar();
                                    if (accountExists > 0){ 
                                        general.Invalid("Mr/Ms. " + name + "You already have an account.");
                                        var log = new loginPage();
                                        log.loginPage_Load(null, null);
                                    }
                                    else{
                                        general.Success("Welcome Mr/Ms. " + name + ", please register your account.");
                                        Properties.Settings.Default.name_re = name;
                                        Properties.Settings.Default.id_re = id;
                                        Properties.Settings.Default.Save();
                                        this.isConfirm = true;
                                        this.Close();
                                    }
                                }
                            }
                            else
                                general.Invalid("Make sure you're a staff member of the company!!");
                        }
                    }
                    catch (Exception ex){general.Invalid("Error: " + ex.Message);}
                }
            }
        }


        private void txtId_Leave(object sender, EventArgs e)
        {
            string num = @"^[0-9]+$";
            if (Regex.IsMatch(txtId.Text, num) == false){
                general.Invalid("Please input only number!!");
                txtId.Focus();
            }
        }
    }
}
