using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Data_Deduplication
{
    public partial class User_Decryption : Form
    {
        public static string filename = "";
        public User_Decryption()
        {
            InitializeComponent();
        }
        public User_Decryption(string f)
        {
            InitializeComponent();
            filename = f;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
            string text = File.ReadAllText(Application.StartupPath+"\\"+filename, Encoding.UTF8);
            string st = Crypto.DecryptStringAES(text, key.Text);
            textBox1.Text = st;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Incorrect key");
                key.Text = "";
            }
        }
    }
}
