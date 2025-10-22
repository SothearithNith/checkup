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

namespace CheckUp.Page.Staffs
{
    public partial class UpdatePro : Form
    {
        public UpdatePro()
        {
            InitializeComponent();

            la_user.Text = Properties.Settings.Default.Username;
            la_pass.Text = Properties.Settings.Default.Password;
        }

        General general = new General();
        Img_Sql img_Sql = new Img_Sql();

        void DisUpdate() { 
            string query = "SELECT ts.id, ts.name, ts.gender, ts.phone, ts.address, ts.img FROM tbl_staffs ts WHERE ts.id = @id;";
            int id = general.DisplayId(la_user.Text, la_pass.Text);

            using(var conn = new SqlConnection(Program.Connect)) { 
                conn.Open();
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();
                if (reader.Read()) {
                    string name = reader["name"].ToString();
                    string gender = reader["gender"].ToString().ToLower();
                    string title = gender == "male" ? "Mr." : (gender == "female" ? "Ms." : "");

                    la_name.Text = "Hello " + title + " " + name;
                    txtPhone.Text = reader["phone"].ToString();
                    txtAddress.Text = reader["address"].ToString();
                    byte[] pic = (byte[])reader["img"];
                    System.Drawing.Image img = img_Sql.ConvertByteArrayToImage(pic);
                    imgProfile.Image = img;
                }
                reader.Close();
                conn.Close();
            }
        }

        private void imgProfile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK){
                imgProfile.Image = Program.CopyImage(openFileDialog.FileName);
                imgProfile.Tag = openFileDialog.FileName;
            }
        }

        private void imgProfile_MouseHover(object sender, EventArgs e)
        {
            ToolTipMessage.SetToolTip(imgProfile, "Please click on picture for open new image.");
        }

        private void txtPhone_MouseEnter(object sender, EventArgs e)
        {
            if (txtPhone.Text == "Change phone"){
                la_phone.Text = "Change phone";
                txtPhone.Text = "";
            }
        }

        private void txtPhone_MouseLeave(object sender, EventArgs e)
        {
            la_phone.Text = "Change phone";
            if (!string.IsNullOrEmpty(la_phone.Text))
                la_phone.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtPhone.Text == "Change phone")
                la_phone.Text = "";
        }

        private void txtAddress_MouseEnter(object sender, EventArgs e)
        {
            if (txtAddress.Text == "Change address"){
                la_address.Text = "Change address";
                txtAddress.Text = "";
            }
        }

        private void txtAddress_MouseLeave(object sender, EventArgs e)
        {
            la_address.Text = "Change address";
            if (!string.IsNullOrEmpty(la_address.Text))
                la_address.ForeColor = Color.FromArgb(100, 88, 255);

            if (txtAddress.Text == "Change address")
                la_address.Text = "";
        }

        private void UpdatePro_Load(object sender, EventArgs e)
        {
            DisUpdate();
        }

        private void bttUpdate_Click(object sender, EventArgs e)
        {
            int id = general.DisplayId(la_user.Text, la_pass.Text);
            string phone = txtPhone.Text;
            string address = txtAddress.Text;
            Image img = imgProfile.Image;
            string query = "UPDATE tbl_staffs SET phone = @phone, address = @address WHERE id = @id";

            byte[] pic = img_Sql.ConvertUpdate(img);
            if(pic != null)
                query = "UPDATE tbl_staffs SET phone = @phone, address = @address, img = @img WHERE id = @id";


            using (var conn = new SqlConnection(Program.Connect)) { 
                try { 
                    conn.Open(); 
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@address", address);

                    if(pic != null) {
                        var para = new SqlParameter("@img", SqlDbType.Image);
                        para.Value = pic;
                        cmd.Parameters.Add(para);
                    }

                    int up = cmd.ExecuteNonQuery();
                    if (up > 0)
                        general.Success("Data updeted successfully!!");
                    conn.Close();
                } catch(Exception ex) { general.Invalid("Error : " + ex.Message); }
            }
        }
    }
}
