namespace _5_Window
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtH = new System.Windows.Forms.TextBox();
            this.txtW = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();

            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.rbt3 = new System.Windows.Forms.RadioButton();
            this.rbt2 = new System.Windows.Forms.RadioButton();
            this.rbt1 = new System.Windows.Forms.RadioButton();

            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkPod = new System.Windows.Forms.CheckBox();
            this.chkShip = new System.Windows.Forms.CheckBox();

            this.label6 = new System.Windows.Forms.Label();
            this.lblSum = new System.Windows.Forms.Label();
            this.btCalc = new System.Windows.Forms.Button();
            this.btExit = new System.Windows.Forms.Button();

            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();

            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtH);
            this.groupBox1.Controls.Add(this.txtW);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(210, 130);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Розмір вікна:";

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ширина:";

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Висота:";

            // 
            // txtW
            // 
            this.txtW.Location = new System.Drawing.Point(90, 37);
            this.txtW.Name = "txtW";
            this.txtW.Size = new System.Drawing.Size(80, 26);
            this.txtW.TabIndex = 2;

            // 
            // txtH
            // 
            this.txtH.Location = new System.Drawing.Point(90, 77);
            this.txtH.Name = "txtH";
            this.txtH.Size = new System.Drawing.Size(80, 26);
            this.txtH.TabIndex = 3;

            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(175, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "см";

            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(175, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "см";

            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblPrice);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.rbt3);
            this.groupBox2.Controls.Add(this.rbt2);
            this.groupBox2.Controls.Add(this.rbt1);
            this.groupBox2.Location = new System.Drawing.Point(240, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(230, 160);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Склопакет:";

            // 
            // rbt1
            // 
            this.rbt1.AutoSize = true;
            this.rbt1.Checked = true;
            this.rbt1.Location = new System.Drawing.Point(15, 30);
            this.rbt1.Name = "rbt1";
            this.rbt1.Size = new System.Drawing.Size(130, 24);
            this.rbt1.TabIndex = 0;
            this.rbt1.TabStop = true;
            this.rbt1.Text = "Однокамерний";
            this.rbt1.UseVisualStyleBackColor = true;
            this.rbt1.CheckedChanged += new System.EventHandler(this.rbt1_CheckedChanged);

            // 
            // rbt2
            // 
            this.rbt2.AutoSize = true;
            this.rbt2.Location = new System.Drawing.Point(15, 65);
            this.rbt2.Name = "rbt2";
            this.rbt2.Size = new System.Drawing.Size(118, 24);
            this.rbt2.TabIndex = 1;
            this.rbt2.Text = "Двокамерний";
            this.rbt2.UseVisualStyleBackColor = true;
            this.rbt2.CheckedChanged += new System.EventHandler(this.rbt2_CheckedChanged);

            // 
            // rbt3
            // 
            this.rbt3.AutoSize = true;
            this.rbt3.Location = new System.Drawing.Point(15, 100);
            this.rbt3.Name = "rbt3";
            this.rbt3.Size = new System.Drawing.Size(163, 24);
            this.rbt3.TabIndex = 2;
            this.rbt3.Text = "Енергозберігаючий";
            this.rbt3.UseVisualStyleBackColor = true;
            this.rbt3.CheckedChanged += new System.EventHandler(this.rbt3_CheckedChanged);

            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 130);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 20);
            this.label7.TabIndex = 3;
            this.label7.Text = "Ціна за кв. м:";

            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(125, 130);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(67, 20);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "350 грн.";

            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkPod);
            this.groupBox3.Controls.Add(this.chkShip);
            this.groupBox3.Location = new System.Drawing.Point(12, 155);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(210, 120);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;

            // 
            // chkShip
            // 
            this.chkShip.AutoSize = true;
            this.chkShip.Checked = true;
            this.chkShip.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShip.Location = new System.Drawing.Point(15, 30);
            this.chkShip.Name = "chkShip";
            this.chkShip.Size = new System.Drawing.Size(95, 24);
            this.chkShip.TabIndex = 0;
            this.chkShip.Text = "Доставка";
            this.chkShip.UseVisualStyleBackColor = true;

            // 
            // chkPod
            // 
            this.chkPod.AutoSize = false;
            this.chkPod.Checked = true;
            this.chkPod.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPod.Location = new System.Drawing.Point(15, 60);
            this.chkPod.Name = "chkPod";
            this.chkPod.Size = new System.Drawing.Size(180, 50);
            this.chkPod.TabIndex = 1;
            this.chkPod.Text = "Підвіконня\r\n(200 грн. за м)";
            this.chkPod.UseVisualStyleBackColor = true;

            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(240, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "Вартість:";

            // 
            // lblSum
            // 
            this.lblSum.AutoSize = true;
            this.lblSum.Location = new System.Drawing.Point(330, 185);
            this.lblSum.Name = "lblSum";
            this.lblSum.Size = new System.Drawing.Size(18, 20);
            this.lblSum.TabIndex = 4;
            this.lblSum.Text = "_";

            // 
            // btCalc
            // 
            this.btCalc.Location = new System.Drawing.Point(240, 220);
            this.btCalc.Name = "btCalc";
            this.btCalc.Size = new System.Drawing.Size(100, 45);
            this.btCalc.TabIndex = 5;
            this.btCalc.Text = "Розрахунок";
            this.btCalc.UseVisualStyleBackColor = true;
            this.btCalc.Click += new System.EventHandler(this.btCalc_Click);

            // 
            // btExit
            // 
            this.btExit.Location = new System.Drawing.Point(360, 220);
            this.btExit.Name = "btExit";
            this.btExit.Size = new System.Drawing.Size(100, 45);
            this.btExit.TabIndex = 6;
            this.btExit.Text = "Вихід";
            this.btExit.UseVisualStyleBackColor = true;
            this.btExit.Click += new System.EventHandler(this.btExit_Click);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 290);
            this.Controls.Add(this.btExit);
            this.Controls.Add(this.btCalc);
            this.Controls.Add(this.lblSum);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Склопакет";

            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtH;
        private System.Windows.Forms.TextBox txtW;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rbt3;
        private System.Windows.Forms.RadioButton rbt2;
        private System.Windows.Forms.RadioButton rbt1;

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkPod;
        private System.Windows.Forms.CheckBox chkShip;

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblSum;
        private System.Windows.Forms.Button btCalc;
        private System.Windows.Forms.Button btExit;
    }
}