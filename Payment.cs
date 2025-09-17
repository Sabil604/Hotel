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
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False");


            con.Open();

            SqlCommand cnn = new SqlCommand("insert into payments Values(@pid,@firstname,@lastname,@amount,@paymentmethod)", con);

            cnn.Parameters.AddWithValue("@pid", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@firstname", textBox2.Text);
            cnn.Parameters.AddWithValue("@lastname", textBox3.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox4.Text));
            cnn.Parameters.AddWithValue("@paymentmethod", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Saved");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False");


            con.Open();

            SqlCommand cnn = new SqlCommand("Select * from payments", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False");


            con.Open();

            SqlCommand cnn = new SqlCommand("update payments set firstname=@firstname,lastname=@lastname,amount=@amount,paymentmethod=@paymentmethod where pid=@pid", con);

            cnn.Parameters.AddWithValue("@pid", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@firstname", textBox2.Text);
            cnn.Parameters.AddWithValue("@lastname", textBox3.Text);
            cnn.Parameters.AddWithValue("@amount", int.Parse(textBox4.Text));
            cnn.Parameters.AddWithValue("@paymentmethod", textBox5.Text);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Updated");

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False");


            con.Open();

            SqlCommand cnn = new SqlCommand("delete payments where pid=@pid", con);

            cnn.Parameters.AddWithValue("@pid", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Deleted.");
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-1J6VTNN\SQLEXPRESS;Initial Catalog=Hotel;Integrated Security=True;Encrypt=False");


            con.Open();

            SqlCommand cnn = new SqlCommand("Select * from payments", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }
    }
}
