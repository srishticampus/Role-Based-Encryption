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
    public partial class UserHome : Form
    {
        public UserHome()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            User_UploadFile obj = new User_UploadFile();
            obj.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {
          Admin_Download obj=new Admin_Download();
            obj.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
