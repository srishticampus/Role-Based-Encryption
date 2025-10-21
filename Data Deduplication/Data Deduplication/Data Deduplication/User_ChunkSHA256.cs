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
using System.Security.Cryptography;


namespace Data_Deduplication
{
    public partial class User_ChunkSHA256 : Form
    {
        public User_ChunkSHA256()
        {
            InitializeComponent();
        }
        public User_ChunkSHA256(List<string> items)
        {
            InitializeComponent();
            foreach (var item in items)
            {
                chunks.Items.Add(item);
            }
        }
        string filepath = "";
        private void button3_Click(object sender, EventArgs e)
        {
            filepath = Program.FileUploadPath;
            string text = Program.content;
            var chunks1 = Regex.Matches(text, @"(\b.{1,5})(?:\s+|$)")
                   .Cast<Match>()
                   .Select(p => p.Groups[1].Value)
                   .ToList();

            for (int i = 0; i < chunks1.Count(); i++)
            {
                chunks.Items.Add(chunks1[i]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            for(int i = 0; i < chunks.Items.Count; i++)
            {
                string hashcode = "";
                chunks.SelectedIndex = i;
                string toconvert = chunks.SelectedItem.ToString();
                
                string actualResult = GenerateSHA512String(toconvert);
                hash256.Items.Add(actualResult);
               
            }
        }

        public static string GenerateSHA512String(string inputString)
        {
            SHA512 sha512 = SHA512Managed.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(inputString);
            byte[] hash = sha512.ComputeHash(bytes);
            return GetStringFromHash(hash);
        }

        private static string GetStringFromHash(byte[] hash)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < hash.Length; i++)
            {
                result.Append(hash[i].ToString("X2"));
            }
            return result.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (File.Exists(Application.StartupPath + "\\temphash\\hashfile.txt")) ;
            {
                StreamWriter strm = File.CreateText(Application.StartupPath + "\\temphash\\hashfile.txt");
                strm.Flush();
                strm.Close();
            }
            for (int i = 0; i < hash256.Items.Count; i++)
            {
                string hashcode = "";
                hash256.SelectedIndex = i;
                if (File.Exists(Application.StartupPath + "\\temphash\\hashfile.txt")) ;
                {
                    using (StreamWriter sw = File.AppendText(Application.StartupPath + "\\temphash\\hashfile.txt"))
                    {
                        sw.WriteLine(hash256.SelectedItem.ToString()+"...");

                    }
                }

               
            }
            User_DuplicationCheck obj = new User_DuplicationCheck();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
