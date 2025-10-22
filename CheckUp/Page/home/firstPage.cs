using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckUp
{
    public partial class FirstPage : Form
    {
        public FirstPage()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Tick += new EventHandler(timer1_Tick);
            timer1.Start();
        }

        public bool loading = false;
        private int dotCount = 0;

        private void imgCover_MouseHover(object sender, EventArgs e)
        {
            imgCover.Size = new Size(720, 740);
            imgCover.Location = new Point(625, 10);
        }

        private void imgCover_MouseLeave(object sender, EventArgs e)
        {
            imgCover.Size = new Size(707, 725);
            imgCover.Location = new Point(640, 17);
        }

        private Random random = new Random();

        private List<string> randomTextOptions = new List<string>
        {
            "Preparing the application",
            "Loading resources",
            "Initializing components",
            "Configuring settings",
            "Optimizing performance"

        };

        private void timer1_Tick(object sender, EventArgs e)
        {
            dotCount = (dotCount % 3) + 1;

            int randomIndex = random.Next(randomTextOptions.Count);
            string randomText = randomTextOptions[randomIndex];

            lblLoading.Text = $"{randomText}{new string('.', dotCount)}";
        }

        private void FirstPage_Load(object sender, EventArgs e)
        {
            lblLoading.Text = "Loading the main program..";

            loading = true;

            // Create a new thread to sleep for 3 seconds
            new Thread(() =>
            {
                Thread.Sleep(5000);

                // Close the form on the main thread
                this.Invoke((MethodInvoker)delegate
                {
                    timer1.Stop();
                    this.Close();
                });

            }).Start();
        }
    }
}
