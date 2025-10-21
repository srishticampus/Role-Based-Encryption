using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Data_Deduplication
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        public static string FileUploadPath = "";
        public static string userid = "101";
        public static string enc="";
        public static string maskedenc = "";

        public static string content = "";
        public static string maskedcontent = "";

        public static string usertype= "";
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new BasePage());
        }
    }
}
