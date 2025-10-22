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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page.Staffs
{
    public partial class frAdd : Form
    {
        public frAdd()
        {
            InitializeComponent();

            
        }

        Img_Sql img_Sql = new Img_Sql();
        Helper helper = new Helper();
        General general = new General();
        bool isResize = false;

        void ResizeForm(int width, int height) {
            Form form = this.FindForm();
            if(form != null) { 
                form.SuspendLayout();
                form.ClientSize = new Size(width, height);
                form.ResumeLayout();
            }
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

            if(txtName.Text == "Enter name")
                la_name.Text = "";
        }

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

        private void BttMore_Click(object sender, EventArgs e)
        {
            if(isResize) {
                imgStaff.Visible = false;
                BtOpen.Visible = false;
                btDelete.Visible = false;

                ResizeForm(1815, 771);
                isResize = false;
            }
            else { 
                imgStaff.Visible = true;
                BtOpen.Visible = true;
                btDelete.Visible = true;

                ResizeForm(1815, 1068);
                isResize = true;
            }
        }

        private void txtPhone_MouseEnter(object sender, EventArgs e)
        {
            if(txtPhone.Text == "Enter phone") {
                la_phone.Text = "Enter phone";
                txtPhone.Text = "";
            }
        }

        private void txtPhone_MouseLeave(object sender, EventArgs e)
        {
            la_phone.Text = "Enter phone";
            if(!string.IsNullOrEmpty(la_phone.Text))
                la_phone.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtPhone.Text == "Enter phone")
                la_phone.Text = "";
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
            if(!string.IsNullOrEmpty (la_position.Text))
                la_position.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtPosition.Text == "Enter position")
                la_position.Text = "";
        }

        private void txtSalary_MouseEnter(object sender, EventArgs e)
        {
            if(txtSalary.Text == "Enter salary") {
                la_salary.Text = "Enter salary";
                txtSalary.Text = "";
            }
    
        }

        private void txtSalary_MouseLeave(object sender, EventArgs e)
        {
            la_salary.Text = "Enter salary";
            if(!string.IsNullOrEmpty(la_salary.Text))
                la_salary.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtSalary.Text == "Enter salary")
                la_salary.Text = "";
        }

        private void txtAddress_MouseEnter(object sender, EventArgs e)
        {
            if(txtAddress.Text == "Enter address") {
                la_address.Text = "Enter address";
                txtAddress.Text = "";
            }
        }

        private void txtAddress_MouseLeave(object sender, EventArgs e)
        {
            la_address.Text = "Enter address";
            if(!string.IsNullOrEmpty (la_address.Text))
                la_address.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtAddress.Text == "Enter address")
                la_address.Text = "";
        }

        private void BtOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Use the CopyImage method to load the image without locking the file
                imgStaff.Image = Program.CopyImage(openFileDialog.FileName);
                imgStaff.Tag = openFileDialog.FileName; // Store the file path in the Tag property for later use
            }
        }


        private void btDelete_Click(object sender, EventArgs e)
        {
            imgStaff.Image = Properties.Resources.photoshop;
        }

        private async void btSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            DateTime dob = Datedob.Value;
            string phone = txtPhone.Text;
            string position = txtPosition.Text;

            float salary; 
            float.TryParse(txtSalary.Text, out salary);

            string type = dropType.Text;
            string address = txtAddress.Text;

            string gender = string.Empty;

            if (radioMale.Checked)
                gender = "Male";
            else if (radioFamale.Checked)
                gender = "Female";
            Image image = imgStaff.Image;

            if (la_titleForm.Text == "Update Staffs Information"){
                int id;
                int.TryParse(txtId.Text, out id);
                string query = "UPDATE tbl_staffs SET name = @name, gender = @gender, dob = @dob, phone = @phone, position = @position, salary = @salary, type = @type, address = @address WHERE id = @id";

                byte[] pic = img_Sql.ConvertUpdate(image);
                if (pic != null)
                    query = "UPDATE tbl_staffs SET name = @name, gender = @gender, dob = @dob, phone = @phone, position = @position, salary = @salary, type = @type, address = @address, img = @img WHERE id = @id";

                using (var conn = new SqlConnection(Program.Connect)) {
                    try { 
                        conn.Open();

                        var cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@dob", dob);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@salary", salary);
                        cmd.Parameters.AddWithValue("@type", type);
                        cmd.Parameters.AddWithValue("@address", address);

                        if (pic != null){
                            SqlParameter para = new SqlParameter("@img", SqlDbType.Image);
                            para.Value = pic;
                            cmd.Parameters.Add(para);
                        }

                        int up = cmd.ExecuteNonQuery();
                        if (up > 0){
                            general.Success("Data updeted successfully!!");                            
                            helper.ClearTextBox(pn_add);
                            helper.ClearComboBox(pn_add);
                            this.Close();
                        }
                        else
                            MessageBox.Show("No rows were updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        conn.Close();

                    }catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
                }
                //MessageBox.Show("id");
            }
            else if (txtName.Text == "Enter name" || txtName.Text == "" || txtPhone.Text == "Enter phone" || txtPhone.Text == "" || txtPosition.Text == "Enter position" || txtPosition.Text == "" || txtSalary.Text == "Enter salary" || txtSalary.Text == "" || dropType.SelectedIndex == -1 || txtAddress.Text == "Enter address" || txtAddress.Text == "")
                general.Invalid("Please fill on basic information first!!");
            else {
                txtSalary_Leave(null, null);
                string query = "INSERT INTO tbl_staffs(name, gender, dob, phone, position, salary, type, address, img) VALUES (@name, @gender, @dob, @phone, @position, @salary, @type, @address, @img)";

                using (var conn = new SqlConnection(Program.Connect)){
                    try{
                        conn.Open();

                        var cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@dob", dob);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@salary", salary);
                        cmd.Parameters.AddWithValue("@type", type);
                        cmd.Parameters.AddWithValue("@address", address);

                        var para = new SqlParameter("@img", SqlDbType.Image);
                        var pic = img_Sql.ConvertImageToByteArray(image);
                        para.Value = pic;
                        cmd.Parameters.Add(para);

                        int add = cmd.ExecuteNonQuery();
                        if (add > 0){
                            general.Success("Data saved successfully!!");
                            helper.ClearTextBox(pn_add);
                            helper.ClearComboBox(pn_add);



                            string NewId = "SELECT MAX(id) FROM tbl_staffs";
                            try
                            {
                                Cursor = Cursors.WaitCursor; // Show loading cursor
                                int id = await UserStaffHome.DisplayIDAsync<int>(NewId, Program.Connect);
                                txtId.Text = id.ToString("N0"); // Format without commas
                                                                   // Optional: Format as string-based ID
                                                                   // fr.txtId.Text = $"STF{id:D3}"; // e.g., STF001
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error retrieving ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; // Exit if ID retrieval fails
                            }
                            finally
                            {
                                Cursor = Cursors.Default; // Restore cursor
                            }
                        }
                        conn.Close();
                    }
                    catch (Exception ex) { general.Invalid("Error : " + ex.Message); }
                }
            }
        }

        private void BtCancel_Click(object sender, EventArgs e)
        {

        }

        private void txtSalary_Leave(object sender, EventArgs e)
        {
            string num = @"^[0-9]+$";
            if(Regex.IsMatch(txtSalary.Text, num) == false) {
                errorProvider1.SetError(this.txtSalary, "Please input only number!!");
                txtSalary.Focus();            
            }
            else
                errorProvider1.Clear();
        }
    }
}
