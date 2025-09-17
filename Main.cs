using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Guest gt = new Guest();
            gt.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Rooms rm = new Rooms();
            rm.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Guest gt = new Guest();
            gt.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Booking bk = new Booking();
            bk.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Dashboard ds = new Dashboard();
            ds.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Booking bk = new Booking();
            bk.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Payment py = new Payment();
            py.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dd = new Dashboard();
            dd.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Payment py = new Payment();
            py.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Rooms rm = new Rooms();
            rm.Show();
        }
    }
}
