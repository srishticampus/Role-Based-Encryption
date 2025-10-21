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
    public partial class User_Encryption : Form
    {
        public User_Encryption()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = Program.content;
            textBox1.Text = Crypto.EncryptStringAES(text,key.Text);
            Program.enc = textBox1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
          User_Steganography obj=new User_Steganography();
            ActiveForm.Hide();
            obj.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string text = Program.maskedcontent;
            textBox2.Text = Crypto.EncryptStringAES(text, secretkey.Text);
            Program.maskedenc = textBox2.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
