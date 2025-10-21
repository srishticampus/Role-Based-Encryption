using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Data_Deduplication
{
    public partial class BasePage : Form
    {
        public BasePage()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Attacker_welcome OBJ = new Attacker_welcome();
            ActiveForm.Hide();
            OBJ.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "pwd")
            {
                Program.usertype="admin";
                UserHome obj = new UserHome();
                obj.Show();
            }
            else if (textBox1.Text == "user" && textBox2.Text == "pwd")
            {
                Program.usertype = "user";
                User_Home obj=new User_Home();
                obj.Show();
            }
            else
            {
                MessageBox.Show("Incorrect username or password");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = Application.StartupPath;
          
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }
    }
}
