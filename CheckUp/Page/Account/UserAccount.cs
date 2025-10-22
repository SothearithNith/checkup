using CheckUp.Page.Classes;
using Dapper;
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
    public partial class UserAccount : UserControl
    {
        public UserAccount()
        {
            InitializeComponent();
        }
        
        Img_Sql img_Sql = new Img_Sql();
        General general = new General();

        void View() {
            using (var coon = new SqlConnection(Program.Connect)) {
                try { 
                    coon.Open();
                    var file = coon.Query("SELECT * FROM vw_account");
                    dataAccount.DataSource = file.ToList();
                    coon.Close();
                } catch(Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }


        private void UserAccount_Resize(object sender, EventArgs e)
        {
            if(ParentForm.WindowState == FormWindowState.Maximized) {
                la_copy.Location = new Point(700, 34);
            }
            else {
                la_copy.Location = new Point(303, 34);
            }
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;
            if (!string.IsNullOrEmpty(txtSearch.Text)) { 
                using(var conn = new SqlConnection(Program.Connect)) {
                    try { 
                        conn.Open();
                        string query;
                        var dynamic = new DynamicParameters();

                        if(int.TryParse(search, out _)) {
                            query = "SELECT id_staff AS id_staff, name, [user], [pass], status, img FROM vw_account WHERE id_staff = @input";
                            dynamic.Add("@input", search);
                        }
                        else {
                            query = "SELECT id_staff AS id_staff, name, [user], [pass], status, img FROM vw_account WHERE name LIKE @Name";
                            search = "%" + search + "%";
                            dynamic.Add("@Name", search);
                        }

                        var file = conn.Query(query, dynamic);
                        if(file.Count() > 0) 
                            dataAccount.DataSource = file.ToList();
                        else {
                            MessageBox.Show("Search not found with " + search + ", try again!!", "Fall", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            View();
                        }
                        conn.Close();
                        
                    }catch(Exception ex) { general.Invalid("Error : " + ex.Message);}
                }
            }
            else
                View();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var fr = new frAccount();

            fr.ShowInTaskbar = false;
            fr.ShowDialog();
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            var fr = new frAccount();
            if (dataAccount.SelectedRows.Count > 0){
                DataGridViewRow row = dataAccount.SelectedRows[0];
                fr.la_subTilte.Text = "Update Account Information"; 
                int id = Convert.ToInt32(row.Cells["id"].Value);

                fr.txtId.Text = id.ToString();
                fr.txtName.Text = row.Cells["name"].Value.ToString();
                fr.txtUser.Text = row.Cells["user"].Value.ToString();
                fr.txtPass.Text = row.Cells["pass"].Value.ToString();

                fr.txtUser.Enabled = fr.txtPass.Enabled = true;
                fr.bttSearch.Visible = false;
                fr.ShowInTaskbar = false;
                fr.ShowDialog();
            }
            else
                general.Invalid("Please select data first, before you wanna to update!!");
        }

        private void dataAccount_SelectionChanged(object sender, EventArgs e)
        {
            if (dataAccount.SelectedRows.Count > 0) {
                DataGridViewRow row = dataAccount.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["id"].Value);

                la_id.Text = ": " + id.ToString("N0");
                la_name.Text = ": " + row.Cells["name"].Value.ToString();
                la_user.Text = ": " + row.Cells["user"].Value.ToString(); 
                la_pass.Text = ": " + row.Cells["pass"].Value.ToString(); 
                la_status.Text = ": " + row.Cells["status"].Value.ToString();

                if (row.Cells["img"].Value != DBNull.Value) {
                    byte[] pic = (byte[])row.Cells["img"].Value;
                    Image img = img_Sql.ConvertByteArrayToImage(pic);
                    imgStaff.Image = img;
                }
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
                bttSearch_Click(null, null);
        }
    }
}
