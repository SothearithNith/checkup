using CheckUp.Page.home;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page
{
    public partial class UserAbout : UserControl
    {
        public UserAbout()
        {
            InitializeComponent();
        }

        private void imgWeb_Click(object sender, EventArgs e)
        {
            Process.Start("http://nithsothearith.wuaze.com/?i=2");
        }

        private void imgTele_Click(object sender, EventArgs e)
        {
            Process.Start("https://t.me/NithSothearith");
        }

        private void imgFb_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.facebook.com/pes.khmer.7121");
        }

        private void imgIg_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.instagram.com/xiangqi_sr/?hl=en");
        }

        private void la_back_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var login = new UserLogin() { Dock = DockStyle.Fill };

            pdAbout.Controls.Clear();
            pdAbout.Controls.Add(login);
        }

        private void imgCover_MouseHover(object sender, EventArgs e)
        {
            imgCover.Image = CheckUp.Properties.Resources.my_img_03;
        }

        private void imgCover_MouseLeave(object sender, EventArgs e)
        {
            imgCover.Image = CheckUp.Properties.Resources.IMG_1802;
        }
    }
}
