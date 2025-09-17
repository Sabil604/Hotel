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

namespace Hotel
{
    public partial class Dashboard : Form
    {
        string connectionString = @"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False";
        public Dashboard()
        {
            InitializeComponent();
            Dashboard_Load();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            display1();
            display2();
            display3();
        }
        private void display1()
        {
           using (SqlConnection con  = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cnn = new SqlCommand("Select count(*) from guests", con);
                Int32 count = Convert.ToInt32(cnn.ExecuteScalar());
                lblCount1.Text = count.ToString();
            }

        }
        private void display2()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cnn = new SqlCommand("Select count(*) from rooms", con);
                Int32 count = Convert.ToInt32(cnn.ExecuteScalar());
                lblCount2.Text = count.ToString();
            }

        }

        private void display3()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cnn = new SqlCommand("Select count(*) from bookings", con);
                Int32 count = Convert.ToInt32(cnn.ExecuteScalar());
                lblCount3.Text = count.ToString();
            }


        }
        private void Dashboard_Load()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT TOP 1 RoomChoice, COUNT(*) AS Count FROM Bookings GROUP BY RoomChoice ORDER BY Count DESC";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblpopularbookings.Text = $"Popular Room:{reader["RoomChoice"].ToString()}";
                    }
                    else
                    {
                        lblpopularbookings.Text = "No Bookings Yet";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }


        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
