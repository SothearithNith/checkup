using NSRFile;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page.Staffs
{
    public partial class UserStaffHome : UserControl
    {
        public UserStaffHome()
        {
            InitializeComponent();
        }
        public static async Task<T> DisplayIDAsync<T>(string query, string connection)
        {
            T result = default(T);
            using (SqlConnection sqlConnection = new SqlConnection(connection))
            {
                try
                {
                    await sqlConnection.OpenAsync();
                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        object obj = await sqlCommand.ExecuteScalarAsync();
                        if (obj != null && obj != DBNull.Value)
                        {
                            if (typeof(T) == typeof(string))
                            {
                                // Handle string-based ID (e.g., ABC001)
                                string text = Convert.ToString(obj);
                                if (!string.IsNullOrEmpty(text))
                                {
                                    int num = text.Length;
                                    for (int i = 0; i < text.Length; i++)
                                    {
                                        if (char.IsDigit(text[i]))
                                        {
                                            num = i;
                                            break;
                                        }
                                    }

                                    string prefix = text.Substring(0, num);
                                    string numberPart = text.Substring(num);
                                    if (!int.TryParse(numberPart, out var number))
                                    {
                                        throw new FormatException("The numeric part of the ID is invalid.");
                                    }

                                    string newId = prefix + (number + 1).ToString().PadLeft(numberPart.Length, '0');
                                    result = (T)(object)newId;
                                }
                            }
                            else if (typeof(T) == typeof(int))
                            {
                                // Handle integer-based ID (e.g., MAX(id))
                                int value = Convert.ToInt32(obj);
                                result = (T)(object)(value + 1); // Increment for next ID
                            }
                            else
                            {
                                // Handle other types
                                result = (T)Convert.ChangeType(obj, typeof(T));
                            }
                        }
                        else if (typeof(T) == typeof(int))
                        {
                            // Return 1 for empty table (NULL result)
                            result = (T)(object)1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error retrieving ID: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Console.WriteLine($"Error in DisplayIDAsync: {ex}");
                }
            }
            return result;
        }

        Helper helper = new Helper();
     

        private void UserStaffHome_Resize(object sender, EventArgs e)
        {
            if (ParentForm.WindowState == FormWindowState.Maximized)
            {
                imgDisStaff_one.Location = new Point(250, 100);
                imgDisStaff_two.Location = new Point(850, 100);
                imgDisStaff_three.Location = new Point(1450, 100);

                la_dis_name_01.Location = new Point(250, 450);
                la_dis_name_two.Location = new Point(850, 450);
                la_dis_name_3.Location = new Point(1450, 450);

                imgFolter.Visible = true;
                imgFolter.Location = new Point(100, 140);
                imgFolter.Size = new Size(1850, 480);

                img_logo.Visible = true;
                img_logo.Location = new Point(50, 20);

                la_logo.Visible = true;
                la_logo.Location = new Point(160, 25);

                la_owner.Visible = true;
                la_owner.Location = new Point(163, 75);

                la_copy.Location = new Point(700, 655);
            }
            else
            {
                imgDisStaff_one.Location = new Point(49, 91);
                imgDisStaff_two.Location = new Point(439, 91);
                imgDisStaff_three.Location = new Point(825, 91);

                la_dis_name_01.Location = new Point(46, 441);
                la_dis_name_two.Location = new Point(432, 441);
                la_dis_name_3.Location = new Point(818, 441);

                imgFolter.Visible = false;
                img_logo.Visible = false;
                la_logo.Visible = false;
                la_owner.Visible = false;
                la_copy.Location = new Point(256, 36);
            }
        }

        private void btView_Click(object sender, EventArgs e)
        {
            var view = new UserView() { Dock = DockStyle.Fill };

            pa_staffs.Controls.Clear();
            pa_staffs.Controls.Add(view);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var fr = new frAdd();
            fr.ShowInTaskbar = false;

            fr.Datedob.Value = DateTime.Now;
            fr.radioMale.Checked = true;

            string query = "SELECT MAX(id) FROM tbl_staffs";
            try
            {
                Cursor = Cursors.WaitCursor; // Show loading cursor
                int id = await DisplayIDAsync<int>(query, Program.Connect);
                fr.txtId.Text = id.ToString("N0"); // Format without commas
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

            fr.ShowDialog();
        }

        
        private void UserStaffHome_Load(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(Program.Connect)){
                try{
                    conn.Open();
                    string query = "SELECT TOP 3 name, img FROM tbl_staffs ORDER BY salary DESC";

                    var cmd = new SqlCommand(query, conn);
                    var reader = cmd.ExecuteReader();
                    int index = 0;

                    while (reader.Read() && index < 3){
                        string name = reader["name"].ToString();
                        byte[] imageBytes = (byte[])reader["img"];

                        PictureBox pictureBox = null;
                        Label label = null;

                        switch (index){
                            case 0:
                                pictureBox = imgDisStaff_one;
                                label = la_dis_name_01;
                                break;
                            case 1:
                                pictureBox = imgDisStaff_two;
                                label = la_dis_name_two;
                                break;
                            case 2:
                                pictureBox = imgDisStaff_three;
                                label = la_dis_name_3;
                                break;
                        }

                        if (pictureBox != null && label != null){
                            label.Text = name;

                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                pictureBox.Image = Image.FromStream(ms);
                            }
                        }

                        index++;
                    }
                }catch (Exception ex){ MessageBox.Show("Error : " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);}
            }
        }

        private void bttSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
