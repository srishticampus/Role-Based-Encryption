namespace Data_Deduplication
{
    partial class User_DuplicationCheck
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.sha256 = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.target = new System.Windows.Forms.ListBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.duplicate = new System.Windows.Forms.ListBox();
            this.newhash = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lb = new System.Windows.Forms.Label();
            this.lb2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(24, 369);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(575, 34);
            this.button1.TabIndex = 32;
            this.button1.Text = "Find Matching";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(21, 156);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 21);
            this.label1.TabIndex = 31;
            this.label1.Text = "SHA 256 Codes";
            // 
            // sha256
            // 
            this.sha256.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.sha256.Font = new System.Drawing.Font("Courier New", 8.8F);
            this.sha256.ForeColor = System.Drawing.Color.Yellow;
            this.sha256.FormattingEnabled = true;
            this.sha256.ItemHeight = 17;
            this.sha256.Location = new System.Drawing.Point(24, 184);
            this.sha256.Name = "sha256";
            this.sha256.Size = new System.Drawing.Size(575, 157);
            this.sha256.TabIndex = 30;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(19, 419);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(285, 21);
            this.label2.TabIndex = 34;
            this.label2.Text = "Available Hash Directory\'";
            // 
            // target
            // 
            this.target.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.target.Font = new System.Drawing.Font("Courier New", 8.8F);
            this.target.ForeColor = System.Drawing.Color.Lime;
            this.target.FormattingEnabled = true;
            this.target.ItemHeight = 17;
            this.target.Location = new System.Drawing.Point(24, 447);
            this.target.Name = "target";
            this.target.Size = new System.Drawing.Size(575, 174);
            this.target.TabIndex = 33;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(626, 653);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(394, 34);
            this.button2.TabIndex = 35;
            this.button2.Text = "Proceed";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(26, 119);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(575, 34);
            this.button3.TabIndex = 36;
            this.button3.Text = "Load Sha 256 codes";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // duplicate
            // 
            this.duplicate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.duplicate.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.duplicate.ForeColor = System.Drawing.Color.Red;
            this.duplicate.FormattingEnabled = true;
            this.duplicate.ItemHeight = 20;
            this.duplicate.Location = new System.Drawing.Point(626, 184);
            this.duplicate.Name = "duplicate";
            this.duplicate.Size = new System.Drawing.Size(394, 164);
            this.duplicate.TabIndex = 37;
            // 
            // newhash
            // 
            this.newhash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(43)))), ((int)(((byte)(38)))));
            this.newhash.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.newhash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.newhash.FormattingEnabled = true;
            this.newhash.ItemHeight = 20;
            this.newhash.Location = new System.Drawing.Point(626, 447);
            this.newhash.Name = "newhash";
            this.newhash.Size = new System.Drawing.Size(397, 164);
            this.newhash.TabIndex = 38;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(623, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 21);
            this.label3.TabIndex = 39;
            this.label3.Text = "Duplicated Items";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(623, 427);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 17);
            this.label4.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Courier New", 10.8F);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(629, 419);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(428, 21);
            this.label5.TabIndex = 41;
            this.label5.Text = "New Hash to be added to Hash Directory";
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Font = new System.Drawing.Font("Courier New", 11.8F);
            this.lb.ForeColor = System.Drawing.Color.Tomato;
            this.lb.Location = new System.Drawing.Point(23, 653);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(82, 22);
            this.lb.TabIndex = 42;
            this.lb.Text = "......";
            // 
            // lb2
            // 
            this.lb2.AutoSize = true;
            this.lb2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lb2.Location = new System.Drawing.Point(23, 701);
            this.lb2.Name = "lb2";
            this.lb2.Size = new System.Drawing.Size(36, 25);
            this.lb2.TabIndex = 43;
            this.lb2.Text = "......";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Courier New", 48F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(230)))), ((int)(((byte)(194)))));
            this.label6.Location = new System.Drawing.Point(176, -1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(902, 90);
            this.label6.TabIndex = 44;
            this.label6.Text = "Duplication Check ";
            // 
            // User_DuplicationCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.ClientSize = new System.Drawing.Size(1060, 734);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lb2);
            this.Controls.Add(this.lb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.newhash);
            this.Controls.Add(this.duplicate);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.target);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.sha256);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "User_DuplicationCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User_DuplicationCheck";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox sha256;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox target;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ListBox duplicate;
        private System.Windows.Forms.ListBox newhash;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lb;
        private System.Windows.Forms.Label lb2;
        private System.Windows.Forms.Label label6;
    }
}