using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Data_Deduplication
{
    public partial class User_Registration : Form
    {
        BaseConnection con = new BaseConnection();
        public static string uid = "";
        public User_Registration()
        {
            InitializeComponent();
            userid();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void userid()
        {
            try
            {
                string query = "select isnull(max(Userid),100)+1 from user_table";
                SqlDataReader dr = con.ret_dr(query);
                if (dr.Read())
                {
                    
                    uid = dr[0].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while generating user Id........");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            userid();
             string query = "insert into user_table values(" + uid + ",'"+name.Text+"','"+mailid.Text+"','"+mobile.Text+"','" + user.Text + "','" + pwd.Text + "')";
             if (con.exec1(query) > 0)
             {
                 MessageBox.Show("User Registered...");
                 this.Close();
             }
        }

        private void mailid_Validating(object sender, CancelEventArgs e)
        {
            System.Text.RegularExpressions.Regex rEmail = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$");

            if (mailid.Text.Length > 0 && mailid.Text.Trim().Length != 0)
            {
                if (!rEmail.IsMatch(mailid.Text.Trim()))
                {
                    MessageBox.Show("check email id");
                    mailid.SelectAll();
                    e.Cancel = true;
                }
            }
        }

        private void mobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
