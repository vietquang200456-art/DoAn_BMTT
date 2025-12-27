namespace DoAn_BMTT
{
    partial class frmAttackForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            lblResult = new Label();
            btnStop = new Button();
            btnAttack = new Button();
            txtAttackLog = new TextBox();
            txtPasswordList = new TextBox();
            txtrealPassword = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            rbWPA3 = new RadioButton();
            rbWPA2 = new RadioButton();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblResult);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(btnAttack);
            panel1.Controls.Add(txtAttackLog);
            panel1.Controls.Add(txtPasswordList);
            panel1.Controls.Add(txtrealPassword);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(15, 349);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(60, 20);
            lblResult.TabIndex = 7;
            lblResult.Text = "Kết quả";
            // 
            // btnStop
            // 
            btnStop.Location = new Point(229, 302);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(94, 29);
            btnStop.TabIndex = 6;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnAttack
            // 
            btnAttack.Location = new Point(15, 302);
            btnAttack.Name = "btnAttack";
            btnAttack.Size = new Size(94, 29);
            btnAttack.TabIndex = 5;
            btnAttack.Text = "Start Attack";
            btnAttack.UseVisualStyleBackColor = true;
            btnAttack.Click += btnAttack_Click;
            // 
            // txtAttackLog
            // 
            txtAttackLog.Location = new Point(398, 131);
            txtAttackLog.Multiline = true;
            txtAttackLog.Name = "txtAttackLog";
            txtAttackLog.ReadOnly = true;
            txtAttackLog.Size = new Size(381, 165);
            txtAttackLog.TabIndex = 4;
            // 
            // txtPasswordList
            // 
            txtPasswordList.Location = new Point(3, 173);
            txtPasswordList.Multiline = true;
            txtPasswordList.Name = "txtPasswordList";
            txtPasswordList.Size = new Size(335, 123);
            txtPasswordList.TabIndex = 3;
            // 
            // txtrealPassword
            // 
            txtrealPassword.Location = new Point(115, 131);
            txtrealPassword.Name = "txtrealPassword";
            txtrealPassword.Size = new Size(223, 27);
            txtrealPassword.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 131);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 1;
            label1.Text = "Real Password:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbWPA3);
            groupBox1.Controls.Add(rbWPA2);
            groupBox1.Location = new Point(3, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(167, 103);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn chế độ";
            // 
            // rbWPA3
            // 
            rbWPA3.AutoSize = true;
            rbWPA3.Location = new Point(21, 61);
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
            rbWPA2.Location = new Point(21, 29);
            rbWPA2.Name = "rbWPA2";
            rbWPA2.Size = new Size(100, 24);
            rbWPA2.TabIndex = 0;
            rbWPA2.TabStop = true;
            rbWPA2.Text = "WPA2-PSK";
            rbWPA2.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // frmAttackForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "frmAttackForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mô phỏng brute force WPA2 vs WPA3";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtAttackLog;
        private TextBox txtPasswordList;
        private TextBox txtrealPassword;
        private Label label1;
        private GroupBox groupBox1;
        private RadioButton rbWPA3;
        private RadioButton rbWPA2;
        private ContextMenuStrip contextMenuStrip1;
        private Label lblResult;
        private Button btnStop;
        private Button btnAttack;
    }
}