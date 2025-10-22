using CheckUp.Page.Staffs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CheckUp.Page.Account;
using System.Diagnostics;
using CheckUp.Page.ShiftIn;
using Microsoft.VisualBasic.ApplicationServices;
using CheckUp.Page.home;
using CheckUp.Page.ShiftAft;
using CheckUp.Page.Message;
using CheckUp.Page.Classes;

namespace CheckUp.Page
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var userLogin = new UserLogin();
        }

        General general = new General();

        public bool isLogout = false;

        void BttHome_Color() {
            bttHome.FillColor = Color.FromArgb(241, 29, 106);
            bttHome.ForeColor = Color.White;

            BttAccount.FillColor = Color.White;
            BttAccount.ForeColor = Color.Gray;

            btStaff.FillColor = Color.White;
            btStaff.ForeColor = Color.Gray;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.Gray;

            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.Gray;  
        }

        public void BttAft_Color()
        {
            BttShift_inAft.FillColor = Color.FromArgb(241, 29, 106);
            BttShift_inAft.ForeColor = Color.White;

            btStaff.FillColor = Color.White;
            btStaff.ForeColor = Color.Gray;

            BttAccount.FillColor = Color.White;
            BttAccount.ForeColor = Color.Gray;

            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.Gray;

            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.Gray;
        }

        public void BttStaff_Color() {
            btStaff.FillColor = Color.FromArgb(241, 29, 106);
            btStaff.ForeColor = Color.White;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.Gray;

            BttAccount.FillColor = Color.White;
            BttAccount.ForeColor = Color.Gray;

            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.Gray;

            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.Gray;
        }

        public void BttAccount_Color()
        {
            BttAccount.FillColor = Color.FromArgb(241, 29, 106);
            BttAccount.ForeColor = Color.White;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.Gray;

            btStaff.FillColor = Color.White;
            btStaff.ForeColor = Color.Gray;

            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.Gray;

            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.Gray;
        }

        public void BttInMorning_Color()
        {
            BttShift_inMor.FillColor = Color.FromArgb(241, 29, 106);
            BttShift_inMor.ForeColor = Color.White;

            btStaff.FillColor = Color.White;
            btStaff.ForeColor = Color.Gray;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.Gray;

            BttAccount.FillColor = Color.White;
            BttAccount.ForeColor = Color.Gray;

            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.Gray;
        }

        void Staff_Color(){
            btStaff.FillColor = Color.White;
            btStaff.ForeColor = Color.Gray;

            BttAccount.FillColor = Color.White;
            BttAccount.ForeColor = Color.Gray;
        }

        private void eDITSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btStaffs_Click(object sender, EventArgs e)
        {
            var staff = new UserStaffHome() { Dock = DockStyle.Fill};           

            BttStaff_Color();
            
            pdMain.Controls.Clear();
            pdMain.Controls.Add(staff);
        }

        private void BttAccount_Click(object sender, EventArgs e)
        {
            var acc = new UserAccount() { Dock = DockStyle.Fill };

            BttAccount_Color();

            pdMain.Controls.Clear();
            pdMain.Controls.Add(acc);
        }

        private void bttHome_Click(object sender, EventArgs e)
        {
            var main = new UserMainHome() { Dock = DockStyle.Fill };

            BttHome_Color();
            Staff_Color();

            pdMain.Controls.Clear();
            pdMain.Controls.Add(main);
        }

        private void Main_Load(object sender, EventArgs e)
        {
            bttHome_Click(null, null);
        }

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var con = new Confirm();
            con.ShowInTaskbar = false;
            con.La_message.Text = "Click yes for close program, and no for deny.";
            DialogResult result = con.ShowDialog();

            if (result == DialogResult.Yes){
                general.ClearSetting();
                this.Close();
            }
        }

        private void lOGOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var con = new Confirm();
            con.ShowInTaskbar = false;
            con.La_message.Text = "Click yes for logout, and no for deny.";
            DialogResult result = con.ShowDialog();

            if (result == DialogResult.Yes){
                general.ClearSetting();
                isLogout = true;
                this.Close();
            }
        }

        private void tEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://t.me/NithSothearith");
        }

        private void gMAILToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("mailto:nithsothearith@gmail.com");
        }

        private void BttShift_inMor_Click(object sender, EventArgs e)
        {
            var inShift = new UserShiftInMor() { Dock = DockStyle.Fill};
            BttInMorning_Color(); 

            pdMain.Controls.Clear();
            pdMain.Controls.Add(inShift);
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.Username = "";
            Properties.Settings.Default.Password = "";
            Properties.Settings.Default.Display = false;
            Properties.Settings.Default.Save();
        }

        private void BttShift_inAft_Click(object sender, EventArgs e)
        {
            var aft = new UserShiftAte() { Dock = DockStyle.Fill };

            BttAft_Color();
            pdMain.Controls.Clear();
            pdMain.Controls.Add(aft);
        }

        private void oPTIONSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
