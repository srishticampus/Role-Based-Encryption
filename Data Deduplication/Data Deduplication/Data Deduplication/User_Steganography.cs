using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Data_Deduplication
{
    public partial class User_Steganography : Form
    {
        BaseConnection con = new BaseConnection();
        public static string fid = "";
        public static string orgfile = "";
        public static string maskfile = "";

        public User_Steganography()
        {
            InitializeComponent();
            textBox1.Text = Program.enc;
            textBox2.Text = Program.maskedenc;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            // openFileDialog1.Filter = "Image Files|*.png;...";

            DialogResult result = openFileDialog1.ShowDialog();


            if (result == DialogResult.OK) // Test result.
            {
                key.Text= openFileDialog1.FileName.ToString();
                pictureBox1.ImageLocation = key.Text;
               

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            // openFileDialog1.Filter = "Image Files|*.png;...";

            DialogResult result = openFileDialog1.ShowDialog();


            if (result == DialogResult.OK) // Test result.
            {
                textBox3.Text = openFileDialog1.FileName.ToString();
                pictureBox2.ImageLocation = textBox3.Text;


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            fileid();
            saveorg();
            savemasked();
            string query = "insert into files values(" + fid + ",'" +orgfile + "','" + maskfile + "')";
            if (con.exec1(query) > 0)
            {
                MessageBox.Show("File Uploaded...");
                this.Close();
            }


        }

        public void saveorg()
        {
            Steganography obj = new Steganography();

            Bitmap finalbmp = obj.embedText(textBox1.Text, (Bitmap)Bitmap.FromFile(key.Text));
            finalbmp.Save(Application.StartupPath + "\\Files\\admin\\File_" + fid + ".png", ImageFormat.Png);
            orgfile = "\\Files\\admin\\File_" + fid + ".png";
        }
        public void savemasked()
        {
            Steganography obj = new Steganography();

            Bitmap finalbmp = obj.embedText(textBox2.Text, (Bitmap)Bitmap.FromFile(textBox3.Text));
            finalbmp.Save(Application.StartupPath + "\\Files\\user\\File_" + fid + ".png", ImageFormat.Png);
            maskfile = "\\Files\\user\\File_" + fid + ".png";
        }
        public void fileid()
        {
            try
            {
                string query = "select isnull(max(fileid),100)+1 from files";
                SqlDataReader dr = con.ret_dr(query);
                if (dr.Read())
                {

                    fid = dr[0].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while generating user Id........");
            }
        }
    }
}
