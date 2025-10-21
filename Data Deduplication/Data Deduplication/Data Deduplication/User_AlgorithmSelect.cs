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
    public partial class User_AlgorithmSelect : Form
    {
        public User_AlgorithmSelect()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Normal")
            {
              
            }
            else if (comboBox1.Text == "ZEUS")
            {
                User_Zeus_DuplicationCheck obj = new User_Zeus_DuplicationCheck();
                ActiveForm.Hide();
                obj.Show();
            }
            else
            {
                MessageBox.Show("Please select an File Transfer Algorithm");
            }
        }

    }
}
