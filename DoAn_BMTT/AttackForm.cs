using System;
using System.Collections.Generic; 
using System.ComponentModel; 
using System.Data; 
using System.Drawing; 
using System.Linq; 
using System.Security.Cryptography; 
using System.Text;
using System.Threading.Tasks; 
using System.Windows.Forms;

namespace DoAn_BMTT
{
    public partial class frmAttackForm : Form
    {
        private string realPassword;

        public frmAttackForm()
        {
            InitializeComponent();
            rbWPA2.Checked = true;
        }
        byte[] Hash(string input)
        {
            return SHA256.HashData(Encoding.UTF8.GetBytes(input));
        }
        string ToHex(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", "");
        }

        private async void btnAttack_Click(object sender, EventArgs e)
        {
            txtAttackLog.Clear(); 
            lblResult.Text = "";
            realPassword = txtrealPassword.Text; 
            if (string.IsNullOrWhiteSpace(realPassword)) 
            {
                MessageBox.Show("Vui lòng nhập mật khẩu thật của WiFi");
                return; 
            }
            string[] dictionary = txtPasswordList.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries); 
            if (rbWPA2.Checked) await 
                    BruteForceWPA2(dictionary);
            else await 
                    BruteForceWPA3(dictionary);
        }
        async Task BruteForceWPA2(string[] dictionary)
        {
            txtAttackLog.AppendText("[WPA2] Offline Brute Force Attack\n");
            byte[] realPMK = Hash(realPassword);
            foreach (string guess in dictionary)
            {
                await Task.Delay(500);
                txtAttackLog.AppendText($"Thử mật khẩu: {guess}\n");
                byte[] testPMK = Hash(guess);
                if (testPMK.SequenceEqual(realPMK))
                {
                    txtAttackLog.AppendText($"✔ Thành công! Password = {guess}\n");
                    lblResult.Text = "Brute Force WPA2: THÀNH CÔNG ❌";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }
            txtAttackLog.AppendText("❌ Không tìm được password\n");
        }

        // ================= WPA3 =================
        async Task BruteForceWPA3(string[] dictionary)
        {
            txtAttackLog.AppendText("[WPA3] Offline Brute Force Attack\n");
            foreach (string guess in dictionary)
            {
                await Task.Delay(500);
                txtAttackLog.AppendText($"Thử mật khẩu: {guess}\n");
                txtAttackLog.AppendText("→ Không có PMK để so sánh\n");
            }
            txtAttackLog.AppendText("❌ Brute force OFFLINE thất bại\n");
            lblResult.Text = "Brute Force WPA3: THẤT BẠI ✅";
            lblResult.ForeColor = System.Drawing.Color.Green;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
