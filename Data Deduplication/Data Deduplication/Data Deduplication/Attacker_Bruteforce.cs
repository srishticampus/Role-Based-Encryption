using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
namespace Data_Deduplication
{
    public partial class Attacker_Bruteforce : Form
    {
        public static string s = "";
        public Attacker_Bruteforce()
        {
            InitializeComponent();
            
        }
        static byte[] StringHashToByteArray(string s)
    {
        return Enumerable.Range(0, s.Length / 2).Select(i => (byte)Convert.ToInt16(s.Substring(i * 2, 2), 16)).ToArray();
    }
    static bool matches(byte[] a, byte[] b)
    {
        for (int i = 0; i < 32; i++)
            if (a[i] != b[i])
                return false;
        return true;
    }
        public void find()
        {
        Parallel.For(0, 26, a => {
            byte[] password = new byte[5];
            byte[] hash;
            byte[] one = StringHashToByteArray("1BDB85EE866D676AF25692CC6A8994ED092C53014165D7D52DE4D4FD2E470A8F89E49ABFFF31E0056DBCB68DE006FAA95A3AA0ED211EA06A0CC812C6AC078EAB");
            byte[] two = StringHashToByteArray("4C66B3CB104B16EE9B08AB8DED33C9D061EE47C672387068C98DBD2AB3676B7137DFAE0795A77312A1533EDFFED3BBAD39D8F29FB06C7D01E65F5A5330D88B4C");
            byte[] three = StringHashToByteArray("3984D0B5033258950D886BC760A867399E57D8CC396C74BEEAEFC51168CCC7D11369E882D2E591619C42192102D550FDEBB59DB528F88BB46CC1A33A30B0EC0A");
            password[0] = (byte)(97 + a);
            var sha = System.Security.Cryptography.SHA256.Create();
            for (password[1] = 97; password[1] < 123; password[1]++)
                for (password[2] = 97; password[2] < 123; password[2]++)
                    for (password[3] = 97; password[3] < 123; password[3]++)
                        for (password[4] = 97; password[4] < 123; password[4]++)
                        {
                            hash = sha.ComputeHash(password);
                            if (matches(one, hash) || matches(two, hash) || matches(three, hash))
                            {
                               // MessageBox.Show(Encoding.ASCII.GetString(password) + " => "+ BitConverter.ToString(hash).ToLower().Replace("-", ""));
                                Console.WriteLine(Encoding.ASCII.GetString(password) + " => "
                                   + BitConverter.ToString(hash).ToLower().Replace("-", ""));
                                s = Encoding.ASCII.GetString(password) + " => "
                                   + BitConverter.ToString(hash).ToLower().Replace("-", "");
                            }
                        }
        });
    }

        private void button1_Click(object sender, EventArgs e)
        {
            newfind();
          
        }
       
        public void newfind()
        {
             Parallel.For(0, 26, a => {
            byte[] password = new byte[5];
            byte[] hash;
            byte[] one = StringHashToByteArray("1BDB85EE866D676AF25692CC6A8994ED092C53014165D7D52DE4D4FD2E470A8F89E49ABFFF31E0056DBCB68DE006FAA95A3AA0ED211EA06A0CC812C6AC078EAB");
            password[0] = (byte)(97 + a);
            var sha = System.Security.Cryptography.SHA256.Create();
            for (password[1] = 97; password[1] < 123; password[1]++)
                for (password[2] = 97; password[2] < 123; password[2]++)
                    for (password[3] = 97; password[3] < 123; password[3]++)
                        for (password[4] = 97; password[4] < 123; password[4]++)
                        {
                           //////////// hash = sha.ComputeHash(password);

                            System.Security.Cryptography.SHA256 shaM = new System.Security.Cryptography.SHA256Managed();
                            hash = shaM.ComputeHash(password);
                          //  hash = GetInt64HashCode(password);
                            if (matches(one, hash))
                            {
                                // MessageBox.Show(Encoding.ASCII.GetString(password) + " => "+ BitConverter.ToString(hash).ToLower().Replace("-", ""));
                                Console.WriteLine(Encoding.ASCII.GetString(password) + " => "
                                   + BitConverter.ToString(hash).ToLower().Replace("-", ""));
                                MessageBox.Show(Encoding.ASCII.GetString(password));
                            }
                        }
             });
        }
    }

}
