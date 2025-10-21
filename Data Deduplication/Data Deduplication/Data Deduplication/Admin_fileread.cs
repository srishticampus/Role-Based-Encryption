using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;

namespace Data_Deduplication
{
    public partial class Admin_fileread : Form
    {
        BaseConnection con = new BaseConnection();
        public static string filepath = "";
        public Admin_fileread(string fileid)
        {
            InitializeComponent();
            if (Program.usertype == "admin")
            {
                filldetails(fileid);
            }
            else
            {
                filldetails2(fileid);
            }
        }
        public void filldetails2(string fileid)
        {
            string query1 = " select fileid,MaskPath from files where fileid='" + fileid + "'";
            SqlDataReader dr = con.ret_dr(query1);

            if (dr.Read())
            {
                filepath = System.Windows.Forms.Application.StartupPath + dr[1].ToString();
            }
            pictureBox1.ImageLocation = filepath;
        }
        public void filldetails(string fileid)
        {
            string query1 = " select fileid,path from files where fileid='" + fileid + "'";
            SqlDataReader dr = con.ret_dr(query1);

            if (dr.Read())
            {
                filepath = System.Windows.Forms.Application.StartupPath + dr[1].ToString();
            }
            pictureBox1.ImageLocation = filepath;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Steganography obj = new Steganography();
            string final = obj.extractText((Bitmap)Bitmap.FromFile(filepath));
            textBox3.Text=final;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string st = Crypto.DecryptStringAES(textBox3.Text, key.Text);
            textBox1.Text = st;
        }
    }
}
