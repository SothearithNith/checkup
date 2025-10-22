using CheckUp.Page.Classes;
using CheckUp.Page.Message;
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

namespace CheckUp.Page.Staffs
{
    public partial class UserView : UserControl
    {
        public UserView()
        {
            InitializeComponent();
        }

        Img_Sql img_Sql = new Img_Sql();
        General general = new General();

        void view() { 
            using(var conn = new SqlConnection(Program.Connect)) {
                try { 
                    conn.Open();
                    var file = conn.Query("SELECT * FROM tbl_staffs");
                    dataStaffs.DataSource = file.ToList();
                    conn.Close();
                }catch(Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            var home = new UserStaffHome() { Dock = DockStyle.Fill};

            pa_view.Controls.Clear();
            pa_view.Controls.Add(home);
        }

        private void UserView_Load(object sender, EventArgs e)
        {
            view();
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            var fr = new frAdd();
            fr.La_title.Text = "CheckUp-Update Staffs";
            fr.la_titleForm.Text = "Update Staffs Information";
            if(dataStaffs.SelectedRows.Count > 0) { 
                DataGridViewRow row = dataStaffs.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["id"].Value);
                DateTime dob = Convert.ToDateTime(row.Cells["dob"].Value);
                float salary = Convert.ToSingle(row.Cells["salary"].Value);

                fr.txtId.Text = id.ToString();
                fr.txtName.Text = row.Cells["name"].Value.ToString();
                fr.Datedob.Value = dob;
                fr.txtPhone.Text = row.Cells["phone"].Value.ToString();
                fr.txtPosition.Text = row.Cells["position"].Value.ToString();
                fr.dropType.Text = row.Cells["type"].Value.ToString();
                fr.txtSalary.Text = salary.ToString();
                fr.txtAddress.Text = row.Cells["address"].Value.ToString();

                string sex = row.Cells["sex"].Value.ToString();
                if (sex == "Male")
                    fr.radioMale.Checked = true;
                else if (sex == "Female")
                    fr.radioFamale.Checked = true;

                if (row.Cells["img"].Value != DBNull.Value) {
                    byte[] img = (byte[])row.Cells["img"].Value;
                    Image pic = img_Sql.ConvertByteArrayToImage(img);
                    fr.imgStaff.Image = pic;
                }

                fr.ShowDialog();
            }
            else
                general.Invalid("Please select on data first, before you wanna to update!!");              
        }

        public void dataStaffs_SelectionChanged(object sender, EventArgs e)
        {
            try
            {if (dataStaffs.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dataStaffs.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["id"].Value);
                    float salary = Convert.ToSingle(row.Cells["salary"].Value);

                    la_id.Text = ": " + id.ToString("N0");
                    la_name.Text = ": " + row.Cells["name"].Value.ToString();
                    la_sex.Text = ": " + row.Cells["sex"].Value.ToString();
                    la_position.Text = ": " + row.Cells["position"].Value.ToString();
                    la_salary.Text = ": " + salary.ToString("C2");
                    la_address.Text = ": " + row.Cells["address"].Value.ToString();

                    if (row.Cells["img"].Value != DBNull.Value)
                    {
                        byte[] pic = (byte[])row.Cells["img"].Value;
                        Image img = img_Sql.ConvertByteArrayToImage(pic);
                        imgStaff.Image = img;
                    }
                }
            }catch { }
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;
            if(!string.IsNullOrEmpty(search) ) { 
                using(var conn = new SqlConnection(Program.Connect)) {
                    try { 
                        conn.Open();
                        string query;
                        var dynamic = new DynamicParameters();

                        if(int.TryParse(search, out _)) {
                            query = "SELECT id AS id, name, gender, dob, phone, position, salary, type, address, img FROM tbl_staffs WHERE id = @input";
                            dynamic.Add("@input", search);
                        }
                        else {
                            query = "SELECT id AS id, name, gender, dob, phone, position, salary, type, address, img FROM tbl_staffs WHERE name LIKE @Name";
                            search = "%" + search + "%";
                            dynamic.Add("@Name", search );
                        }

                        var file = conn.Query(query, dynamic);
                        if(file.Count() > 0 )
                            dataStaffs.DataSource = file.ToList();
                        else {
                            general.Invalid("Search not found with " + search + ", try, again!!");
                            view();
                        }
                        conn.Close();
                    }catch(Exception ex) { general.Invalid("Error :  " + ex.Message); }
                }
            }
            else
                view();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter) 
                bttSearch_Click(null, null);
        }

        private void BtDelete_Click(object sender, EventArgs e)
        {
            if(dataStaffs.SelectedRows.Count > 0 ) { 
                DataGridViewRow row  = dataStaffs.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["id"].Value);
                string query = "DELETE tbl_staffs WHERE id = @id";

                var con = new Confirm();
                con.ShowInTaskbar = false;
                con.La_message.Text = "Click yes for delete data, and no for cancel.";
                DialogResult result = con.ShowDialog();
                if (result == DialogResult.Yes) { 
                    using(var conn  = new SqlConnection(Program.Connect)) {
                        try { 
                            conn.Open();
                            var cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            int de = cmd.ExecuteNonQuery();
                            if(de > 0) {
                                general.Success("Data deleted successfully!!");                                
                                view();
                            }

                        }catch(Exception ex) { general.Invalid("Error :  " + ex.Message); }
                    }
                }
            }
            else 
                general.Invalid("Please select data first, before you wanna to delete!!");             
        }

        private void UserView_Resize(object sender, EventArgs e)
        {
            if(ParentForm.WindowState == FormWindowState.Maximized) {
                la_address.Visible = la_add_title.Visible = true;
            }
            else
                la_address.Visible = la_add_title.Visible = false;
        }
    }
}
