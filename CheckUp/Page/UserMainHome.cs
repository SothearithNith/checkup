using CheckUp.Page.Account;
using CheckUp.Page.Classes;
using CheckUp.Page.ShiftAft;
using CheckUp.Page.ShiftIn;
using CheckUp.Page.Staffs;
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
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace CheckUp.Page
{
    public partial class UserMainHome : UserControl
    {
        public UserMainHome()
        {
            InitializeComponent();

            la_User.Text = Properties.Settings.Default.Username;
            la_pass.Text = Properties.Settings.Default.Password;
        }

        Img_Sql img_Sql = new Img_Sql();
        General general = new General();

        void DiplayLog() { 
            string query = "SELECT ts.id, ts.name, ts.gender, ts.img FROM tbl_staffs ts WHERE ts.id = @id;";
            int id = general.DisplayId(la_User.Text, la_pass.Text);

            using(var conn = new SqlConnection(Program.Connect))
            {
                try
                {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string name = reader["name"].ToString();
                        string gender = reader["gender"].ToString().ToLower();
                        string title = gender == "male" ? "Mr." : (gender == "female" ? "Ms." : "");

                        la_name.Text = "Hello " + title + " " + name;
                        byte[] pic = (byte[])reader["img"];
                        System.Drawing.Image img = img_Sql.ConvertByteArrayToImage(pic);
                        imgProfile.Image = img;
                    }
                    reader.Close();
                    conn.Close();
                }
                catch (Exception ex) { }
            }
        }

        

        private void UserMainHome_Load(object sender, EventArgs e)
        {           
            DateTime db = DateTime.Now;
            string get = "";

            if (db.Hour >= 5 && db.Hour < 12)
                get = "Good morning, ";
            else if (db.Hour >= 12 && db.Hour < 18)
                get = "Good afternoon, ";
            else
                get = "Good evenig, ";

            la_BigTitle.Text = get + "Guys!!";

            la_day.Text = "Today is " + db.ToString("dddd, dd MMMM yyyy");

            DiplayLog();

            int id = general.CoutStaff();
            la_staff.Text = id.ToString("N0");

            int shiftIn = general.CountShiftInMor() + general.CountShiftInAft();
            la_In.Text = shiftIn.ToString("N0") + " Records";

            int shiftOut = general.CountShiftOutMor() + general.CountShiftOutAft();
            la_out.Text = shiftOut.ToString("N0") + " Records";
        }


        private void bttSearch_Click(object sender, EventArgs e)
        {
            guna2HtmlToolTip1.SetToolTip(bttSearch, "Hello! This option is not working now!!");
            
        }


        private void UserMainHome_Resize(object sender, EventArgs e)
        {
            if (ParentForm.WindowState == FormWindowState.Maximized){
                imgMaxiShow.Visible = true;
                imgMaxiShow.Size = new System.Drawing.Size(700, 700);
                imgMaxiShow.Location = new System.Drawing.Point(1250, 100);

                string detial = "CheckUp allow the owner of company could manage staffs with muliple functions like add new staffs information, view staffs information, update staffs information, delete information, ect. And the owner could know and check the attendance also. CheckUp help us to know who arrived the company first or late. It's will who have an good habits in the company.";

                la_detial.Text = detial;

                // footer
                imgFolter.Visible = true;
                imgFolter.Size = new System.Drawing.Size(1100, 390);
                imgFolter.Location = new System.Drawing.Point(70, 400);
            }
            else{
                imgMaxiShow.Visible = false;

                string detial = "CheckUp allow the owner of company could manage staffs with muliple functions and could to manage attendance with multiple functions also.";
                la_detial.Text = detial;

                imgFolter.Visible = false;
            }
        }

        private void guna2HtmlToolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void bttViewMor_Click(object sender, EventArgs e)
        {
            var shiftIn = new frShiftIn();
            shiftIn.ShowInTaskbar = false;
            shiftIn.ShowDialog();
        }

        private void bttViewAft_Click(object sender, EventArgs e)
        {
            var shift = new frShiftAft();
            shift.ShowInTaskbar = false;
            shift.ShowDialog();
        }

        private void guna2GradientTileButton3_Click(object sender, EventArgs e)
        {
            var up = new UpdatePro();
            up.ShowInTaskbar = false;
            up.ShowDialog();
        }
    }
}
