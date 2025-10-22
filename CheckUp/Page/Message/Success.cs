using CheckUp.Page.home;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp.Page.Message
{
    public partial class Success : Form
    {
        public Success()
        {
            InitializeComponent();
        }

        private void bttYes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
