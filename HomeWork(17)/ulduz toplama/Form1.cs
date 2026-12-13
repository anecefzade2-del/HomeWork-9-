
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ulduz_toplama
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;

        Random random = new Random();

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer2.Interval = 800;

            timer1.Tick += timer1_Tick;
            timer2.Tick += timer2_Tick;

            pictureBox1.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;

            label1.Text = "Xal: " + xal;
            label2.Text = "Vaxt: " + vaxt;

            pictureBox1.Visible = true;
            button1.Enabled = false;

            UlduzYerlestir();

            timer1.Start();
            timer2.Start();
        }

        private void UlduzYerlestir()
        {
            int maxX = panel1.ClientSize.Width - pictureBox1.Width;
            int maxY = panel1.ClientSize.Height - pictureBox1.Height;

            if (maxX < 0 || maxY < 0)
                return;

            int x = random.Next(0, maxX + 1);
            int y = random.Next(0, maxY + 1);

            pictureBox1.Location = new Point(x, y);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (vaxt <= 0)
                return;

            xal++;

            label1.Text = "Xal: " + xal;

            UlduzYerlestir();
        }

    
        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;

            label2.Text = "Vaxt: " + vaxt;

            if (vaxt <= 0)
            {
                timer1.Stop();
                timer2.Stop();

                pictureBox1.Visible = false;
                button1.Enabled = true;

                MessageBox.Show(
                    "Vaxt bitdi!\nTopladığınız xal: " + xal,
                    "Oyun bitdi"
                );
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzYerlestir();
        }
    }
}
