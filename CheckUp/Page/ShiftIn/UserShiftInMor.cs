using CheckUp.Page.home;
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
using Dapper;
using NSRFile;
using CheckUp.Page.Classes;

namespace CheckUp.Page.ShiftIn
{
    public partial class UserShiftInMor : UserControl
    {
        public UserShiftInMor()
        {
            InitializeComponent();

            la_User.Text = Properties.Settings.Default.Username;
            la_pass.Text = Properties.Settings.Default.Password;
        }

        Img_Sql img_Sql = new Img_Sql();
        General general = new General();

        void DisplayStaff() {
            string query = "SELECT ts.id, ts.name, ts.gender, ts.position, ts.img FROM tbl_staffs ts WHERE ts.id = @id;";
            int id = general.DisplayId(la_User.Text, la_pass.Text);

            try
            {using (var conn = new SqlConnection(Program.Connect))
                {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int _id = Convert.ToInt32(reader["id"]);
                        la_id.Text = ": " + _id.ToString("N0");

                        string name = reader["name"].ToString();
                        string gender = reader["gender"].ToString().ToLower();
                        string title = gender == "male" ? "Mr." : (gender == "female" ? "Ms." : "");

                        la_Name.Text = ": " + title + " " + name;
                        la_position.Text = ": " + reader["position"].ToString();
                        byte[] pic = (byte[])reader["img"];
                        Image img = img_Sql.ConvertByteArrayToImage(pic);
                        imgStaff.Image = img;
                    }
                    reader.Close();
                    conn.Close();
                }
            }catch { }
        }

        void ViewIn() {
            int id = general.DisplayId(la_User.Text, la_pass.Text);
            string query = "SELECT tsi.id_staff, ts.name, ts.gender, tsi.date, tsi.arrived FROM tbl_mornigShiftIn tsi JOIN tbl_staffs ts ON tsi.id_staff = ts.id WHERE tsi.id_staff = @id;";
            using(var conn = new SqlConnection(Program.Connect)) { 
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader()){
                        var dt = new DataTable();
                        dt.Load(reader);
                        dataShiftIn.DataSource = dt;
                        reader.Close();
                    }
                    conn.Close();
                }catch (Exception ex) { MessageBox.Show("Error " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        void ViewOut() {
            int id = general.DisplayId(la_User.Text, la_pass.Text);
            string query = "SELECT tso.id_staff, ts.name, ts.gender, tso.date, tso.leave FROM tbl_morningShiftOut tso JOIN tbl_staffs ts ON tso.id_staff = ts.id WHERE tso.id_staff = @id_staff;";
            using(var conn = new SqlConnection(Program.Connect)) {
                try {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_staff", id);
                    using(var reader = cmd.ExecuteReader()) {
                        var dt = new DataTable();
                        dt.Load(reader);
                        DataGridOut.DataSource = dt;
                        reader.Close();
                    }
                    conn.Close();
                }catch(Exception ex) { MessageBox.Show("Error : " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error); }            
            }
        }

        private void UserShiftInMor_Resize(object sender, EventArgs e)
        {
            if (ParentForm.WindowState == FormWindowState.Maximized)
            {
                la_copy.Location = new Point(700, 34);
            }
            else
            {
                la_copy.Location = new Point(303, 34);
            }
        }

        private void btnTimeIn_Click(object sender, EventArgs e)
        {
            int id = general.DisplayId(la_User.Text, la_pass.Text);
            DateTime db = DateTime.Now;
            string dbArrived =  db.ToString("HH:mm:ss");
            string queryCheck = "SELECT COUNT(*) FROM tbl_mornigShiftIn WHERE id_staff = @id_staff AND CAST(date AS DATE) = CAST(@date AS DATE)";
            string queryInsert = "INSERT INTO tbl_mornigShiftIn(id_staff, date, arrived) VALUES(@id_staff, @date, @arrived)";

            using (var conn = new SqlConnection(Program.Connect)) {
                try{
                    conn.Open();
                    // Check if the user has already checked in today
                    var cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@id_staff", id);
                    cmdCheck.Parameters.AddWithValue("@date", db);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0){
                        ToolTipMessage.SetToolTip(btnTimeIn, "You have already checked your morning attendance today.");
                        return;
                    }

                    // Insert the check-in record
                    var cmdInsert = new SqlCommand(queryInsert, conn);
                    cmdInsert.Parameters.AddWithValue("@id_staff", id);
                    cmdInsert.Parameters.AddWithValue("@date", db);
                    cmdInsert.Parameters.AddWithValue("@arrived", dbArrived);
                    int add = cmdInsert.ExecuteNonQuery();

                    if (add > 0)
                        ToolTipMessage.SetToolTip(btnTimeIn, "You have checked your morning attendance.");
                    
                    conn.Close();
                }catch (Exception ex){MessageBox.Show("Error: " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);}
            }
        }

        private void UserShiftInMor_Load(object sender, EventArgs e)
        {
            DisplayStaff();
        }

        private void bunifuToggleSwitch1_Click(object sender, EventArgs e)
        {
            if (SwitchIn.Checked) { 
                imgGrid.Visible = false;
                dataShiftIn.Visible = true;
                dataShiftIn.Location = new Point(0, 0);
                SwitchOut.Checked = false;
                DataGridOut.Visible = false;
            }
            else { 
                imgGrid.Visible = true;
                dataShiftIn.Visible = false;
            }
        }

        private void SwitchOut_Click(object sender, EventArgs e)
        {
            if (SwitchOut.Checked) { 
                imgGrid.Visible = false;
                DataGridOut.Visible = true;
                DataGridOut.Location = new Point(0, 0);
                SwitchIn.Checked = false;
                dataShiftIn.Visible = false;
            }
            else { 
                imgGrid.Visible = true;
                DataGridOut.Visible = false;
            }
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;

            if(SwitchIn.Checked) {
                if (!string.IsNullOrEmpty(search)) { }
                else
                    ViewIn();
            }
            else if (SwitchOut.Checked) { 
                if(!string.IsNullOrEmpty(search)) { }
                else
                    ViewOut();
            }
        }

        private void btTimeOut_Click(object sender, EventArgs e)
        {
            int id = general.DisplayId(la_User.Text, la_pass.Text);
            DateTime db = DateTime.Now;
            string leave = db.ToString("HH:mm:ss");
            string queryCheck = "SELECT COUNT(*) FROM tbl_morningShiftOut WHERE id_staff = @id_staff AND CAST(date AS DATE) = CAST(@date AS DATE)";
            string query = "INSERT INTO tbl_morningShiftOut(id_staff, date, leave) VALUES(@id_staff, @date, @leave)";

            using(var conn = new SqlConnection(Program.Connect)) {
                try { 
                    conn.Open();
                    var cmdCheck = new SqlCommand(queryCheck, conn);
                    cmdCheck.Parameters.AddWithValue("@id_staff", id);
                    cmdCheck.Parameters.AddWithValue("@date", db);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0) { 
                        ToolTipMessage.SetToolTip(btTimeOut, "You have already checked your morning take a break today.");
                        return;
                    }

                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_staff", id);
                    cmd.Parameters.AddWithValue("@date", db);
                    cmd.Parameters.AddWithValue("@leave", leave);
                    int add = cmd.ExecuteNonQuery();
                    if (add > 0)
                        ToolTipMessage.SetToolTip(btTimeOut, "You have checked your morning take a break.");
                    conn.Close();
                }
                catch (Exception ex) { MessageBox.Show("Error : " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void imgGrid_Click(object sender, EventArgs e)
        {

        }
    }
}
