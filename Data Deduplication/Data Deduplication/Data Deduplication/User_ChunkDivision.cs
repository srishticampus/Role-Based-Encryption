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
    public partial class User_ChunkDivision : Form
    {
        string filepath = "";
        public User_ChunkDivision()
        {
            InitializeComponent();
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
         var chunks1 = Regex.Matches(textBox1.Text, @".{1,5}")
                   .Cast<Match>()
                   .Select(m => m.Value)
                   .ToList();

            foreach (var chunk in chunks1)
            {
                chunks.Items.Add(chunk);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            filepath = Program.FileUploadPath;
            string text = File.ReadAllText(filepath, Encoding.UTF8);
            textBox1.Text = text;



        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<string> items = new List<string>();
            foreach (var item in chunks.Items)
            {
                items.Add(item.ToString());
            }

            User_ChunkSHA256 obj = new User_ChunkSHA256(items);
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
