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
    public partial class Formdsd1 : Form
    {
        public Formdsd1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "button clicked";
            button1.BackColor = Color.GreenYellow;
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            label1.Text = "cursor over me";
            button1.BackColor = Color.Red;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            label1.Text = "cursor not over me";
            button1.BackColor = Color.Green;
        }
    }
}
