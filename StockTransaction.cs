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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Inventory_Management_System
{
    public partial class StockTransaction : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\nandanisalvi\Desktop\surbhi]\Library\info-com\LIbrary_Management_System\Database1.mdf;Integrated Security=True");



        public StockTransaction()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ProductName = comboBox3.Text;
            int AvailableQuantity = int.Parse(textBox1.Text);
            int TransactionQuantity = int.Parse(textBox2.Text);
            string TransactionType = comboBox2.Text;
            DateTime DateofTransaction = dateTimePicker1.Value;

            int newStock = AvailableQuantity;

            if (TransactionType == "IN")
            {
                newStock = AvailableQuantity + TransactionQuantity;
            }
            else if (TransactionType == "OUT")
            {
                if (AvailableQuantity >= TransactionQuantity)
                {
                    newStock = AvailableQuantity - TransactionQuantity;
                }
                else
                {
                    MessageBox.Show("Not enough stock available!");
                    return;
                }
            }

            try
            {
                // ✅ Update Product stock
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Product SET Quantity = @qnty WHERE Book_Name = @pname", con);
                cmd.Parameters.AddWithValue("@qnty", newStock);
                cmd.Parameters.AddWithValue("@pname", ProductName);
                cmd.ExecuteNonQuery();
                con.Close();

                // ✅ Insert into StockTransaction
                con.Open();
                SqlCommand cmd1 = new SqlCommand(
         "INSERT INTO StockTransaction(Name, [Available Quantity], [Return Quantity], Type, DateofReturn) " +
         "VALUES(@pname, @currQty, @transQty, @type, @date)", con);


                cmd1.Parameters.AddWithValue("@pname", ProductName);
                cmd1.Parameters.AddWithValue("@currQty", newStock);            // FIXED
                cmd1.Parameters.AddWithValue("@transQty", TransactionQuantity);
                cmd1.Parameters.AddWithValue("@type", TransactionType);
                cmd1.Parameters.AddWithValue("@date", DateofTransaction);

                cmd1.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Transaction Saved Successfully!");

                display();
                cleartext();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void display()
        {
            con.Open();
            SqlCommand CMD = con.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "SELECT * FROM StockTransaction";
            SqlDataAdapter da = new SqlDataAdapter(CMD);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cleartext();
        }
        private void cleartext()
        {
            comboBox3.Text = "";
            textBox2.Text = "";
            textBox1.Text = "";
            comboBox2.Text = "";
            dateTimePicker1.Text = "";
            comboBox3.Focus();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            display();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                comboBox3.Text = row.Cells[0].Value.ToString();
                textBox1.Text = row.Cells[1].Value.ToString();
                textBox2.Text = row.Cells[2].Value.ToString();
                comboBox2.Text = row.Cells[3].Value.ToString();
                dateTimePicker1.Text = row.Cells[4].Value.ToString();

            }
            comboBox3.Enabled = false;
        }

        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand CMD = con.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "Select Quantity from Product where Book_Name='" + comboBox3.SelectedItem.ToString() + "'";
            SqlDataReader reader = CMD.ExecuteReader();

            while (reader.Read())
            {
                textBox1.Text = reader["Quantity"].ToString();
            }

            con.Close();
        }

        private void StockTransaction_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand CMD = new SqlCommand("SELECT Book_Name FROM Product", con);
            SqlDataReader dr = CMD.ExecuteReader();
            while (dr.Read())
            {
                comboBox3.Items.Add(dr["Book_Name"].ToString());
            }
            con.Close();

            display();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

