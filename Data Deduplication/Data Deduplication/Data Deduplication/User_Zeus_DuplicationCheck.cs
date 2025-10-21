using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;

namespace Data_Deduplication
{
    public partial class User_Zeus_DuplicationCheck : Form
    {
        public User_Zeus_DuplicationCheck()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (File.Exists(Application.StartupPath + "\\temphash\\hashfile.txt"))
            {

                string text = File.ReadAllText(Application.StartupPath + "\\temphash\\hashfile.txt", Encoding.UTF8);
                string[] lines = Regex.Split(text, "\r\n");
                for (int i = 0; i < lines.Count(); i++)
                {
                    sha256.Items.Add(lines[i]);
                }
            }
         
            if (File.Exists(Application.StartupPath + "\\Hash\\hashfile.txt"))
            {
                string text = File.ReadAllText(Application.StartupPath + "\\\\Hash\\hashfile.txt", Encoding.UTF8);
                string[] lines = Regex.Split(text, "\r\n");
                for (int i = 0; i < lines.Count(); i++)
                {
                    target.Items.Add(lines[i]);
                }
            }
            button1.Enabled = true;
            button3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            MessageBox.Show("This process takes time...Please Wait");
            int count = 0;
            for (int i = 0; i < sha256.Items.Count; i++)
            {
                sha256.SelectedIndex = i;
                for (int j = 0; j < target.Items.Count; j++)
                {
                    target.SelectedIndex = j;
                    if (sha256.SelectedItem.ToString() == target.SelectedItem.ToString())
                    {
                        count++;

                    }


                }
                if (count > 0)
                {

                    if (duplicate.Items.Contains(sha256.SelectedItem.ToString()))
                    {

                    }
                    else
                    {
                        duplicate.Items.Add(sha256.SelectedItem.ToString());
                    }
                }
                else
                {
                    if (newhash.Items.Contains(sha256.SelectedItem.ToString()))
                    {

                    }
                    else
                    {
                        newhash.Items.Add(sha256.SelectedItem.ToString());
                    }
                }
                count = 0;
            }

            lb.Text = "Duplicate Codes found : " + duplicate.Items.Count.ToString();
            lb2.Text = "New Codes found : " + newhash.Items.Count.ToString();
            button2.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (File.Exists(Application.StartupPath + "\\Hash\\hashfile.txt"))
            {
                using (StreamWriter sw = File.AppendText(Application.StartupPath + "\\Hash\\hashfile.txt"))
                {
                    for (int j = 0; j < newhash.Items.Count; j++)
                    {
                        newhash.SelectedIndex = j;
                        sw.WriteLine(newhash.SelectedItem.ToString());
                    }

                }
            }
            User_Encryption obj = new User_Encryption();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
