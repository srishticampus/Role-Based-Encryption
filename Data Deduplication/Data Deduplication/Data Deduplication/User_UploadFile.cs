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
    public partial class User_UploadFile : Form
    {
        public User_UploadFile()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
              
                

                DefaultExt = "txt",
                Filter = "txt files (*.txt)|*.txt",
               
                ReadOnlyChecked = true,
                ShowReadOnly = true
            };

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filepath.Text = openFileDialog1.FileName;
                Program.FileUploadPath = openFileDialog1.FileName;
            }  
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            User_File_Read obj = new User_File_Read();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
