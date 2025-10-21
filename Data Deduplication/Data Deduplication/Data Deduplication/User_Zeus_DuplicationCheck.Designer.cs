namespace Data_Deduplication
{
    partial class User_Zeus_DuplicationCheck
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
            this.newhash = new System.Windows.Forms.ListBox();
            this.duplicate = new System.Windows.Forms.ListBox();
            this.button3 = new System.Windows.Forms.Button();
            this.target = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.sha256 = new System.Windows.Forms.ListBox();
            this.lb2 = new System.Windows.Forms.Label();
            this.lb = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // newhash
            // 
            this.newhash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.newhash.FormattingEnabled = true;
            this.newhash.ItemHeight = 16;
            this.newhash.Location = new System.Drawing.Point(493, 442);
            this.newhash.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.newhash.Name = "newhash";
            this.newhash.Size = new System.Drawing.Size(73, 52);
            this.newhash.TabIndex = 44;
            // 
            // duplicate
            // 
            this.duplicate.ForeColor = System.Drawing.Color.Red;
            this.duplicate.FormattingEnabled = true;
            this.duplicate.ItemHeight = 16;
            this.duplicate.Location = new System.Drawing.Point(408, 442);
            this.duplicate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.duplicate.Name = "duplicate";
            this.duplicate.Size = new System.Drawing.Size(79, 52);
            this.duplicate.TabIndex = 43;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Segoe UI Light", 10.2F);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(24, 127);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(204, 70);
            this.button3.TabIndex = 42;
            this.button3.Text = "Load Sha 256 codes";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // target
            // 
            this.target.ForeColor = System.Drawing.Color.Maroon;
            this.target.FormattingEnabled = true;
            this.target.ItemHeight = 16;
            this.target.Location = new System.Drawing.Point(324, 442);
            this.target.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.target.Name = "target";
            this.target.Size = new System.Drawing.Size(79, 52);
            this.target.TabIndex = 41;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button1.Enabled = false;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Segoe UI Light", 10.2F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(245, 127);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(204, 70);
            this.button1.TabIndex = 40;
            this.button1.Text = "Find Matching";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // sha256
            // 
            this.sha256.ForeColor = System.Drawing.Color.Green;
            this.sha256.FormattingEnabled = true;
            this.sha256.ItemHeight = 16;
            this.sha256.Location = new System.Drawing.Point(245, 442);
            this.sha256.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sha256.Name = "sha256";
            this.sha256.Size = new System.Drawing.Size(72, 52);
            this.sha256.TabIndex = 39;
            // 
            // lb2
            // 
            this.lb2.AutoSize = true;
            this.lb2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F);
            this.lb2.ForeColor = System.Drawing.Color.White;
            this.lb2.Location = new System.Drawing.Point(20, 274);
            this.lb2.Name = "lb2";
            this.lb2.Size = new System.Drawing.Size(29, 20);
            this.lb2.TabIndex = 46;
            this.lb2.Text = ".....";
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F);
            this.lb.ForeColor = System.Drawing.Color.Red;
            this.lb.Location = new System.Drawing.Point(20, 226);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(29, 20);
            this.lb.TabIndex = 45;
            this.lb.Text = ".....";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button2.Enabled = false;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Segoe UI Light", 10.2F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(475, 127);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(204, 70);
            this.button2.TabIndex = 47;
            this.button2.Text = "Proceed";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(230)))), ((int)(((byte)(194)))));
            this.label3.Location = new System.Drawing.Point(15, -7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(560, 106);
            this.label3.TabIndex = 48;
            this.label3.Text = "ZEUS Method";
            // 
            // User_Zeus_DuplicationCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.ClientSize = new System.Drawing.Size(841, 329);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.lb2);
            this.Controls.Add(this.lb);
            this.Controls.Add(this.newhash);
            this.Controls.Add(this.duplicate);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.target);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.sha256);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "User_Zeus_DuplicationCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User_Zeus_DuplicationCheck";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox newhash;
        private System.Windows.Forms.ListBox duplicate;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ListBox target;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox sha256;
        private System.Windows.Forms.Label lb2;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
    }
}