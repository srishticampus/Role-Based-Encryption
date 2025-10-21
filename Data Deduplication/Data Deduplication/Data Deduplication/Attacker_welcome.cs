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
    public partial class Attacker_welcome : Form
    {
        public Attacker_welcome()
        {
            InitializeComponent();
            timer1.Enabled = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            Attacker_BasePage obj = new Attacker_BasePage();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
