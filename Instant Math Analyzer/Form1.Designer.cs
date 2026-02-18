namespace Instant_Math_Analyzer
{
    partial class Form1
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
            this.txt1 = new System.Windows.Forms.TextBox();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.txt3 = new System.Windows.Forms.TextBox();
            this.txt4 = new System.Windows.Forms.TextBox();
            this.txt5 = new System.Windows.Forms.TextBox();
            this.lblnum1 = new System.Windows.Forms.Label();
            this.lblnum2 = new System.Windows.Forms.Label();
            this.lblnum3 = new System.Windows.Forms.Label();
            this.lblnum4 = new System.Windows.Forms.Label();
            this.lblnum5 = new System.Windows.Forms.Label();
            this.btnSub = new System.Windows.Forms.Button();
            this.btnClr = new System.Windows.Forms.Button();
            this.btnExt = new System.Windows.Forms.Button();
            this.lblRes = new System.Windows.Forms.Label();
            this.lblAV = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txt1
            // 
            this.txt1.Location = new System.Drawing.Point(112, 58);
            this.txt1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(164, 25);
            this.txt1.TabIndex = 0;
            this.txt1.TextChanged += new System.EventHandler(this.txt1_TextChanged);
            // 
            // txt2
            // 
            this.txt2.Location = new System.Drawing.Point(112, 91);
            this.txt2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt2.Name = "txt2";
            this.txt2.Size = new System.Drawing.Size(164, 25);
            this.txt2.TabIndex = 0;
            this.txt2.TextChanged += new System.EventHandler(this.txt2_TextChanged);
            // 
            // txt3
            // 
            this.txt3.Location = new System.Drawing.Point(112, 124);
            this.txt3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt3.Name = "txt3";
            this.txt3.Size = new System.Drawing.Size(164, 25);
            this.txt3.TabIndex = 0;
            this.txt3.TextChanged += new System.EventHandler(this.txt3_TextChanged);
            // 
            // txt4
            // 
            this.txt4.Location = new System.Drawing.Point(112, 157);
            this.txt4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt4.Name = "txt4";
            this.txt4.Size = new System.Drawing.Size(164, 25);
            this.txt4.TabIndex = 0;
            this.txt4.TextChanged += new System.EventHandler(this.txt4_TextChanged);
            // 
            // txt5
            // 
            this.txt5.Location = new System.Drawing.Point(112, 190);
            this.txt5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt5.Name = "txt5";
            this.txt5.Size = new System.Drawing.Size(164, 25);
            this.txt5.TabIndex = 0;
            this.txt5.TextChanged += new System.EventHandler(this.txt5_TextChanged);
            // 
            // lblnum1
            // 
            this.lblnum1.AutoSize = true;
            this.lblnum1.Location = new System.Drawing.Point(24, 61);
            this.lblnum1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnum1.Name = "lblnum1";
            this.lblnum1.Size = new System.Drawing.Size(80, 17);
            this.lblnum1.TabIndex = 1;
            this.lblnum1.Text = "1st Number:";
            // 
            // lblnum2
            // 
            this.lblnum2.AutoSize = true;
            this.lblnum2.Location = new System.Drawing.Point(19, 94);
            this.lblnum2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnum2.Name = "lblnum2";
            this.lblnum2.Size = new System.Drawing.Size(85, 17);
            this.lblnum2.TabIndex = 1;
            this.lblnum2.Text = "2nd Number:";
            // 
            // lblnum3
            // 
            this.lblnum3.AutoSize = true;
            this.lblnum3.Location = new System.Drawing.Point(21, 127);
            this.lblnum3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnum3.Name = "lblnum3";
            this.lblnum3.Size = new System.Drawing.Size(83, 17);
            this.lblnum3.TabIndex = 1;
            this.lblnum3.Text = "3rd Number:";
            // 
            // lblnum4
            // 
            this.lblnum4.AutoSize = true;
            this.lblnum4.Location = new System.Drawing.Point(23, 160);
            this.lblnum4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnum4.Name = "lblnum4";
            this.lblnum4.Size = new System.Drawing.Size(81, 17);
            this.lblnum4.TabIndex = 1;
            this.lblnum4.Text = "4th Number:";
            // 
            // lblnum5
            // 
            this.lblnum5.AutoSize = true;
            this.lblnum5.Location = new System.Drawing.Point(23, 193);
            this.lblnum5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblnum5.Name = "lblnum5";
            this.lblnum5.Size = new System.Drawing.Size(81, 17);
            this.lblnum5.TabIndex = 1;
            this.lblnum5.Text = "5th Number:";
            // 
            // btnSub
            // 
            this.btnSub.Location = new System.Drawing.Point(24, 257);
            this.btnSub.Name = "btnSub";
            this.btnSub.Size = new System.Drawing.Size(147, 53);
            this.btnSub.TabIndex = 2;
            this.btnSub.Text = "Submit";
            this.btnSub.UseVisualStyleBackColor = true;
            this.btnSub.Click += new System.EventHandler(this.btnSub_Click);
            // 
            // btnClr
            // 
            this.btnClr.Location = new System.Drawing.Point(219, 257);
            this.btnClr.Name = "btnClr";
            this.btnClr.Size = new System.Drawing.Size(147, 53);
            this.btnClr.TabIndex = 2;
            this.btnClr.Text = "Clear";
            this.btnClr.UseVisualStyleBackColor = true;
            this.btnClr.Click += new System.EventHandler(this.btnClr_Click);
            // 
            // btnExt
            // 
            this.btnExt.Location = new System.Drawing.Point(413, 257);
            this.btnExt.Name = "btnExt";
            this.btnExt.Size = new System.Drawing.Size(147, 53);
            this.btnExt.TabIndex = 2;
            this.btnExt.Text = "Exit";
            this.btnExt.UseVisualStyleBackColor = true;
            this.btnExt.Click += new System.EventHandler(this.btnExt_Click);
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Location = new System.Drawing.Point(414, 9);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(43, 17);
            this.lblRes.TabIndex = 3;
            this.lblRes.Text = "Result";
            // 
            // lblAV
            // 
            this.lblAV.AutoSize = true;
            this.lblAV.Location = new System.Drawing.Point(323, 61);
            this.lblAV.Name = "lblAV";
            this.lblAV.Size = new System.Drawing.Size(66, 17);
            this.lblAV.TabIndex = 4;
            this.lblAV.Text = "All Values:";
            this.lblAV.Click += new System.EventHandler(this.label1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 340);
            this.Controls.Add(this.lblAV);
            this.Controls.Add(this.lblRes);
            this.Controls.Add(this.btnExt);
            this.Controls.Add(this.btnClr);
            this.Controls.Add(this.btnSub);
            this.Controls.Add(this.lblnum5);
            this.Controls.Add(this.lblnum4);
            this.Controls.Add(this.lblnum3);
            this.Controls.Add(this.lblnum2);
            this.Controls.Add(this.lblnum1);
            this.Controls.Add(this.txt5);
            this.Controls.Add(this.txt4);
            this.Controls.Add(this.txt3);
            this.Controls.Add(this.txt2);
            this.Controls.Add(this.txt1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.TextBox txt3;
        private System.Windows.Forms.TextBox txt4;
        private System.Windows.Forms.TextBox txt5;
        private System.Windows.Forms.Label lblnum1;
        private System.Windows.Forms.Label lblnum2;
        private System.Windows.Forms.Label lblnum3;
        private System.Windows.Forms.Label lblnum4;
        private System.Windows.Forms.Label lblnum5;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btnClr;
        private System.Windows.Forms.Button btnExt;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.Label lblAV;
    }
}

