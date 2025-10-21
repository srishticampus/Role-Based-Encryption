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
    public partial class User_File_Read : Form
    {
        public User_File_Read()
        {
            InitializeComponent();
            filepath.Text = Program.FileUploadPath;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = File.ReadAllText(filepath.Text, Encoding.UTF8);
            filecontents.Text = text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
           User_Role_Based obj=new User_Role_Based(filecontents.Text);
            ActiveForm.Hide();
            obj.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
