namespace DoAn_BMTT
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            lblStatus = new Label();
            label11 = new Label();
            txtLog = new TextBox();
            groupBox1 = new GroupBox();
            groupBox4 = new GroupBox();
            txtAPPTK = new TextBox();
            txtAPSecret = new TextBox();
            txtAPElement = new TextBox();
            txtAPScalar = new TextBox();
            txtClientPTK = new TextBox();
            txtClientSecret = new TextBox();
            txtClientElement = new TextBox();
            txtClientScalar = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox3 = new GroupBox();
            rbWPA3 = new RadioButton();
            rbWPA2 = new RadioButton();
            btn_reset = new Button();
            btn_attack = new Button();
            btn_Auth = new Button();
            txtpassword = new TextBox();
            txtSSID = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblStatus);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(txtLog);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 309);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(800, 141);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Log xác thực";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(621, 112);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(92, 20);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Chưa kết nối";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(488, 112);
            label11.Name = "label11";
            label11.Size = new Size(127, 20);
            label11.TabIndex = 1;
            label11.Text = "Trạng thái kết nối:";
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Top;
            txtLog.Location = new Point(3, 23);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(794, 78);
            txtLog.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(btn_reset);
            groupBox1.Controls.Add(btn_attack);
            groupBox1.Controls.Add(btn_Auth);
            groupBox1.Controls.Add(txtpassword);
            groupBox1.Controls.Add(txtSSID);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 303);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Input mô phỏng";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtAPPTK);
            groupBox4.Controls.Add(txtAPSecret);
            groupBox4.Controls.Add(txtAPElement);
            groupBox4.Controls.Add(txtAPScalar);
            groupBox4.Controls.Add(txtClientPTK);
            groupBox4.Controls.Add(txtClientSecret);
            groupBox4.Controls.Add(txtClientElement);
            groupBox4.Controls.Add(txtClientScalar);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(label3);
            groupBox4.Location = new Point(210, 124);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(578, 164);
            groupBox4.TabIndex = 8;
            groupBox4.TabStop = false;
            groupBox4.Text = "    Client                                                             Access Poin ( AP)                      ";
            // 
            // txtAPPTK
            // 
            txtAPPTK.Location = new Point(425, 128);
            txtAPPTK.Name = "txtAPPTK";
            txtAPPTK.Size = new Size(125, 27);
            txtAPPTK.TabIndex = 15;
            // 
            // txtAPSecret
            // 
            txtAPSecret.Location = new Point(425, 88);
            txtAPSecret.Name = "txtAPSecret";
            txtAPSecret.Size = new Size(125, 27);
            txtAPSecret.TabIndex = 14;
            // 
            // txtAPElement
            // 
            txtAPElement.Location = new Point(425, 55);
            txtAPElement.Name = "txtAPElement";
            txtAPElement.Size = new Size(125, 27);
            txtAPElement.TabIndex = 13;
            // 
            // txtAPScalar
            // 
            txtAPScalar.Location = new Point(425, 16);
            txtAPScalar.Name = "txtAPScalar";
            txtAPScalar.Size = new Size(125, 27);
            txtAPScalar.TabIndex = 12;
            // 
            // txtClientPTK
            // 
            txtClientPTK.Location = new Point(137, 128);
            txtClientPTK.Name = "txtClientPTK";
            txtClientPTK.Size = new Size(125, 27);
            txtClientPTK.TabIndex = 11;
            // 
            // txtClientSecret
            // 
            txtClientSecret.Location = new Point(137, 88);
            txtClientSecret.Name = "txtClientSecret";
            txtClientSecret.Size = new Size(125, 27);
            txtClientSecret.TabIndex = 10;
            // 
            // txtClientElement
            // 
            txtClientElement.Location = new Point(137, 55);
            txtClientElement.Name = "txtClientElement";
            txtClientElement.Size = new Size(125, 27);
            txtClientElement.TabIndex = 9;
            // 
            // txtClientScalar
            // 
            txtClientScalar.Location = new Point(137, 16);
            txtClientScalar.Name = "txtClientScalar";
            txtClientScalar.Size = new Size(125, 27);
            txtClientScalar.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(297, 23);
            label10.Name = "label10";
            label10.Size = new Size(74, 20);
            label10.TabIndex = 7;
            label10.Text = "AP Scalar:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(297, 62);
            label9.Name = "label9";
            label9.Size = new Size(88, 20);
            label9.TabIndex = 6;
            label9.Text = "AP Element:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(297, 131);
            label8.Name = "label8";
            label8.Size = new Size(131, 20);
            label8.TabIndex = 5;
            label8.Text = "Derived Key (PTK):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 131);
            label7.Name = "label7";
            label7.Size = new Size(131, 20);
            label7.TabIndex = 4;
            label7.Text = "Derived Key (PTK):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(297, 101);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 3;
            label6.Text = "Shared Secret:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 101);
            label5.Name = "label5";
            label5.Size = new Size(103, 20);
            label5.TabIndex = 2;
            label5.Text = "Shared Secret:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 62);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 1;
            label4.Text = "Client Element:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 23);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 0;
            label3.Text = "Client Scalar:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbWPA3);
            groupBox3.Controls.Add(rbWPA2);
            groupBox3.Location = new Point(12, 114);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(145, 102);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "Chế độ xác thực";
            // 
            // rbWPA3
            // 
            rbWPA3.AutoSize = true;
            rbWPA3.Location = new Point(6, 56);
            rbWPA3.Name = "rbWPA3";
            rbWPA3.Size = new Size(101, 24);
            rbWPA3.TabIndex = 1;
            rbWPA3.TabStop = true;
            rbWPA3.Text = "WPA3-SAE";
            rbWPA3.UseVisualStyleBackColor = true;
            // 
            // rbWPA2
            // 
            rbWPA2.AutoSize = true;
            rbWPA2.Location = new Point(6, 26);
            rbWPA2.Name = "rbWPA2";
            rbWPA2.Size = new Size(100, 24);
            rbWPA2.TabIndex = 0;
            rbWPA2.TabStop = true;
            rbWPA2.Text = "WPA2-PSK";
            rbWPA2.UseVisualStyleBackColor = true;
            // 
            // btn_reset
            // 
            btn_reset.Location = new Point(680, 80);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(94, 29);
            btn_reset.TabIndex = 6;
            btn_reset.Text = "Reset";
            btn_reset.UseVisualStyleBackColor = true;
            btn_reset.Click += btn_reset_Click;
            // 
            // btn_attack
            // 
            btn_attack.Location = new Point(488, 81);
            btn_attack.Name = "btn_attack";
            btn_attack.Size = new Size(150, 29);
            btn_attack.TabIndex = 5;
            btn_attack.Text = "Mô phỏng tấn công";
            btn_attack.UseVisualStyleBackColor = true;
            btn_attack.Click += btn_attack_Click;
            // 
            // btn_Auth
            // 
            btn_Auth.Location = new Point(488, 41);
            btn_Auth.Name = "btn_Auth";
            btn_Auth.Size = new Size(150, 29);
            btn_Auth.TabIndex = 4;
            btn_Auth.Text = "Bắt đầu xác thực";
            btn_Auth.UseVisualStyleBackColor = true;
            btn_Auth.Click += btn_Auth_Click;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(91, 81);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(159, 27);
            txtpassword.TabIndex = 3;
            // 
            // txtSSID
            // 
            txtSSID.Location = new Point(91, 41);
            txtSSID.Name = "txtSSID";
            txtSSID.Size = new Size(159, 27);
            txtSSID.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 41);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 0;
            label1.Text = "SSID:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mô phỏng xác thực WPA2 vs WPA3";
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private RadioButton rbWPA3;
        private RadioButton rbWPA2;
        private Button btn_reset;
        private Button btn_attack;
        private Button btn_Auth;
        private TextBox txtpassword;
        private TextBox txtSSID;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblStatus;
        private Label label11;
        private TextBox txtLog;
        private TextBox txtAPPTK;
        private TextBox txtAPSecret;
        private TextBox txtAPElement;
        private TextBox txtAPScalar;
        private TextBox txtClientPTK;
        private TextBox txtClientSecret;
        private TextBox txtClientElement;
        private TextBox txtClientScalar;
    }
}
