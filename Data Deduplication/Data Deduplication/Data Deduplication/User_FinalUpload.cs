using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace Data_Deduplication
{
    public partial class User_FinalUpload : Form
    {
        BaseConnection con = new BaseConnection();
        public static string fid = "";
        public User_FinalUpload()
        {
            InitializeComponent();
            string fileName = Path.GetFileName(Program.FileUploadPath);
            label1.Text = fileName;
            fileid();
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (File.Exists(Application.StartupPath + "\\Files\\" + textBox1.Text + ".txt"))
            {
                MessageBox.Show("A file exists with similair file name ...Please choose another name");
                textBox1.Text = "";
            }
            else
            {
                fileid();
                string orgfile = "";
               // string text = File.ReadAllText(Program.FileUploadPath, Encoding.UTF8);
                orgfile= Program.enc;
                label3.Text = textBox1.Text+".txt";
                File.Create(Application.StartupPath + "\\Files\\" + textBox1.Text +"-"+ fid+".txt").Dispose();
                string path = "\\Files\\" + textBox1.Text + "-" + fid + ".txt";
                using (TextWriter tw = new StreamWriter(Application.StartupPath + "\\Files\\" + textBox1.Text + "-" + fid + ".txt"))
                {
                    tw.WriteLine(orgfile);
                }
                string query = "insert into files values(" + fid + ",'" + Program.userid + "','" + path+ "','Normal')";
                if (con.exec1(query) > 0)
                {
                    MessageBox.Show("File Uploaded...");
                    this.Close();
                }
                label5.Text = "File Uploaded in Cloud..";
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
