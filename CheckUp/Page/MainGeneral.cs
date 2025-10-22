using CheckUp.Page.Classes;
using CheckUp.Page.Message;
using CheckUp.Page.ShiftAft;
using CheckUp.Page.ShiftIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page
{
    public partial class MainGeneral : Form
    {
        public MainGeneral()
        {
            InitializeComponent();
        }

        General general = new General();
        public bool isLogout = false;

        void Btt_ShiftMor() {
            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.DimGray;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.DimGray;

            BttShift_inMor.FillColor = Color.FromArgb(241, 29, 106);
            BttShift_inMor.ForeColor = Color.White;
        }

        void Btt_ShiftAft()
        {
            bttHome.FillColor = Color.White;
            bttHome.ForeColor = Color.DimGray;

            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.DimGray;

            BttShift_inAft.FillColor = Color.FromArgb(241, 29, 106);
            BttShift_inAft.ForeColor = Color.White;
        }

        void Btt_Home()
        {
            BttShift_inMor.FillColor = Color.White;
            BttShift_inMor.ForeColor = Color.DimGray;

            BttShift_inAft.FillColor = Color.White;
            BttShift_inAft.ForeColor = Color.DimGray;

            bttHome.FillColor = Color.FromArgb(241, 29, 106);
            bttHome.ForeColor = Color.White;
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

        private void MainGeneral_Load(object sender, EventArgs e)
        {
            var home = new UserGeneralHome() { Dock = DockStyle.Fill };
            Btt_Home();
            pn_home.Controls.Clear();
            pn_home.Controls.Add(home);
        }

        

        public void BttShift_inMor_Click(object sender, EventArgs e)
        {
            var mor = new UserShiftInMor() { Dock = DockStyle.Fill };
            Btt_ShiftMor();
            pn_home.Controls.Clear();
            pn_home.Controls.Add(mor);
        }

        private void bttHome_Click(object sender, EventArgs e)
        {
            MainGeneral_Load(null, null);
        }

        private void BttShift_inAft_Click(object sender, EventArgs e)
        {
            var aft = new UserShiftAte() { Dock = DockStyle.Fill };

            Btt_ShiftAft();
            pn_home.Controls.Clear();
            pn_home.Controls.Add(aft);
        }
    }
}
