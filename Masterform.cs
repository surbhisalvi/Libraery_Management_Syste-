using System;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Masterform : Form
    {
        int speed = 2;
        Timer timer;
        
        public Masterform()
        {
            InitializeComponent();

            label3.Text = "Sant Shiromani Ravidas Global Skills Park(Bhopal)";
            label3.AutoSize = true;

            panel4.AutoScroll = false;
            panel4.BorderStyle = BorderStyle.FixedSingle;

            timer = new Timer();
            timer.Interval = 30;
            timer.Tick += Timer_Tick;

            this.Load += Masterform_Load; // Ensure initialization after form loads
        }

        private void Masterform_Load(object sender, EventArgs e)
        {
            label3.Left = panel4.Width; // Start from right
            label3.Top = (panel4.Height - label3.Height) / 2;

            timer.Start();
           
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            label3.Left -= speed;

            if (label3.Right < 0)
            {
                label3.Left = panel4.Width;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer.Stop(); // Stop timer when closing
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products products = new Products();
            products.MdiParent = this;
            products.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Suppliers suppliers = new Suppliers();
            suppliers.MdiParent = this;
            suppliers.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StockTransaction st = new StockTransaction();
            st.MdiParent = this;
            st.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Report st = new Report();
            st.MdiParent = this;
            st.Show();
        }

        private void button6_Click(object sender, EventArgs e) =>
            OpenUrl("https://www.instagram.com/ssrgspofficial/");

        private void button7_Click(object sender, EventArgs e) =>
            OpenUrl("https://www.facebook.com/OfficialSSRGSP/");

        private void button8_Click(object sender, EventArgs e) =>
            OpenUrl("https://www.linkedin.com/company/ssrgsp/");

        private void button9_Click(object sender, EventArgs e) =>
            OpenUrl("https://www.youtube.com/@ssrglobalskillspark-l1y");

        private void OpenUrl(string url)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to Open Link: " + ex.Message);
            }
        }

     

        private void button11_Click(object sender, EventArgs e)
       
        {
            OpenUrl("https://www.instagram.com/reel/DINylhWhbu4/?igsh=a3d0cWhnMm12bmoz");

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
           
        }

       

        private void button14_Click(object sender, EventArgs e)
        {
            Masterform masterform = new Masterform();
            masterform.ShowDialog();

        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            OpenUrl("https://openlibrary.org");
        }
    }
}
