using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DoAn_BMTT
{
    public partial class Form1 : Form
    {

        BigInteger clientScalar, apScalar; 
        BigInteger clientElement, apElement;
        BigInteger sharedSecret;
        byte[] ptk;

        static readonly BigInteger PRIME = BigInteger.Parse
            ("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEBAAEDCE6AF48A03BBFD25E8CD0364141",
            System.Globalization.NumberStyles.HexNumber);
        public Form1()
        {
            InitializeComponent();
            rbWPA3.Checked = true;
        }

        BigInteger RandomBigInt() {
            byte[] data = RandomNumberGenerator.GetBytes(32);
            return BigInteger.Abs(new BigInteger(data)) % PRIME; 
        }

        byte[] Hash(byte[] data) => SHA256.HashData(data);

        string ToHex(byte[] data) => BitConverter.ToString(data).Replace("-", "");

        // ================= WPA2 ===================
        byte[] WPA2_PMK(string ssid, string password) {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes(ssid), 4096, HashAlgorithmName.SHA1);
            return pbkdf2.GetBytes(32); // 256-bit PMK
            }

        // ================= PTK ====================
        byte[] DerivePTK(byte[] pmk) { 
            byte[] aNonce = RandomNumberGenerator.GetBytes(32);
            byte[] sNonce = RandomNumberGenerator.GetBytes(32);
            byte[] data = Encoding.UTF8.GetBytes("001122334455AABBCCDDEEFF").Concat(aNonce).Concat(sNonce).ToArray(); 
            using var hmac = new HMACSHA256(pmk); 
            return hmac.ComputeHash(data); 
        }

        private void btn_Auth_Click(object sender, EventArgs e)
        {
            if (rbWPA2.Checked)
            {
                WPA2();
            }
            else
            {
                WPA3();
            }
        }

        void WPA2() { 
            txtLog.AppendText("=== WPA2-PSK ===\r\n");
            byte[] pmk = WPA2_PMK(txtSSID.Text, txtpassword.Text);
            ptk = DerivePTK(pmk); txtClientPTK.Text = ToHex(ptk); 
            txtAPPTK.Text = ToHex(ptk); txtLog.AppendText("PMK → 4-Way Handshake → PTK\r\n");
            lblStatus.Text = "Kết nối WPA2 thành công";
            lblStatus.ForeColor = System.Drawing.Color.Green; 
        }

        void WPA3()
        {
            txtLog.AppendText("=== WPA3-SAE (Dragonfly ECC) ===\r\n"); 
            // 1. PWE
            BigInteger pwe = new BigInteger(Hash( Encoding.UTF8.GetBytes(txtSSID.Text + txtpassword.Text))) % PRIME; 
            // 2. Scalars
            clientScalar = RandomBigInt();
            apScalar = RandomBigInt(); 
            // 3. Elements
            clientElement = (clientScalar * pwe) % PRIME;
            apElement = (apScalar * pwe) % PRIME; 
            // 4. Shared Secret
            BigInteger s1 = (clientScalar * apElement) % PRIME;
            BigInteger s2 = (apScalar * clientElement) % PRIME;
            if (s1 != s2) { 
                txtLog.AppendText("❌ SAE thất bại\r\n");
                return; 
            }
            sharedSecret = s1;
            byte[] pmk = Hash(sharedSecret.ToByteArray());
            ptk = DerivePTK(pmk); 
            txtClientScalar.Text = clientScalar.ToString(); 
            txtAPScalar.Text = apScalar.ToString();
            txtClientElement.Text = clientElement.ToString();
            txtAPElement.Text = apElement.ToString(); 
            txtClientSecret.Text = sharedSecret.ToString(); 
            txtAPSecret.Text = sharedSecret.ToString(); 
            txtClientPTK.Text = ToHex(ptk); 
            txtAPPTK.Text = ToHex(ptk); 
            txtLog.AppendText("SAE → PMK → 4-Way Handshake → PTK\r\n"); 
            lblStatus.Text = "Kết nối WPA3-SAE thành công"; 
            lblStatus.ForeColor = System.Drawing.Color.Green; 
        }

        private void btn_attack_Click(object sender, EventArgs e)
        {
            frmAttackForm attackForm = new frmAttackForm();
            attackForm.ShowDialog();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            txtClientScalar.Clear();
            txtClientElement.Clear();
            txtClientSecret.Clear();
            txtClientPTK.Clear();
            txtAPScalar.Clear();
            txtAPElement.Clear();
            txtAPSecret.Clear();
            txtAPPTK.Clear();
            lblStatus.Text = "Chưa kết nối";
            lblStatus.ForeColor = System.Drawing.Color.Red;
        }
    }
}
