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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection;
using System.IO;

namespace Data_Deduplication
{
    public partial class Admin_Download : Form
    {
        BaseConnection con=new BaseConnection();
        public Admin_Download()
        {
            InitializeComponent();
            if (Program.usertype == "admin")
            {
                filldetails();
            }
            else
            {
                filldetails2();
            }

        }

        public void filldetails()
        {
            string query1 = " select fileid,path from files";
            SqlDataReader dr = con.ret_dr(query1);
            int index = 0;
            while (dr.Read())
            {
                ListViewItem lst = new ListViewItem(dr[0].ToString(), 0);

                Image img = Image.FromFile(Application.StartupPath+ dr[1].ToString());
                imageList1.Images.Add(img);
                ListViewItem item = new ListViewItem(dr[0].ToString(), index);
                listView1.Items.Add(item);
                index++;

            }
        }

        public void filldetails2()
        {
            string query1 = " select fileid,MaskPath from files";
            SqlDataReader dr = con.ret_dr(query1);
            int index = 0;
            while (dr.Read())
            {
                ListViewItem lst = new ListViewItem(dr[0].ToString(), 0);

                Image img = Image.FromFile(Application.StartupPath + dr[1].ToString());
                imageList1.Images.Add(img);
                ListViewItem item = new ListViewItem(dr[0].ToString(), index);
                listView1.Items.Add(item);
                index++;

            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                string selectedText = listView1.SelectedItems[0].Text;

                //MessageBox.Show("You clicked on: " + fileNameWithoutExtension);
                Admin_fileread obj = new Admin_fileread(selectedText);
                ActiveForm.Hide();
                obj.Show();
            }
        }
    }
}
