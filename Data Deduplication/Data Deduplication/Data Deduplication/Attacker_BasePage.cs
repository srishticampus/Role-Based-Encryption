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
    public partial class Attacker_BasePage : Form
    {
        public Attacker_BasePage()
        {
            InitializeComponent();
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Attacker_FindResponses obj = new Attacker_FindResponses();
            obj.Show();
        }

        private void Attacker_BasePage_Load(object sender, EventArgs e)
        {
           
        }

    }
}
