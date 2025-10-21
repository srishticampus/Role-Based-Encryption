using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Data_Deduplication
{
    public partial class User_Download : Form
    {
        BaseConnection con = new BaseConnection();
        public static string newpath = "";
        public User_Download()
        {
            InitializeComponent();
            fillgrid();
            fillcombo();
        }
        public void fillcombo()
        {
            comboBox1.Items.Clear();
            string query1 = "select Fileid from files where userid='" + Program.userid + "'";
            SqlDataReader dr = con.ret_dr(query1);
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());

            }


        }
        public void fillgrid()
        {
            try
            {


                string query1 = "select Fileid,path,method from files where userid='" + Program.userid + "'";

                DataSet ds1 = con.ret_ds(query1);
                dataGridView2.DataSource = ds1.Tables[0].DefaultView;



            }
            catch (Exception ex)
            {
                MessageBox.Show("exception occured....");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            using (var fbd = new FolderBrowserDialog())
            {
                DialogResult result = fbd.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    newpath = fbd.SelectedPath;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
                string p = "";

                string query1 = "select path from files where fileid='" + comboBox1.Text + "'";
                SqlDataReader dr = con.ret_dr(query1);
                if (dr.Read())
                {
                    p = dr[0].ToString();

                }
                User_Decryption obj = new User_Decryption(p);
                ActiveForm.Hide();
                obj.Show();







            
        }
    }
}

