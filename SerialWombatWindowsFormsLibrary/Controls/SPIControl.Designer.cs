namespace SerialWombatWindowsFormsLibrary.Controls
{
    partial class SPIControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new System.Windows.Forms.GroupBox();
            gbTransfer = new System.Windows.Forms.GroupBox();
            ckbCSLow = new System.Windows.Forms.CheckBox();
            label5 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            tbMISO = new System.Windows.Forms.TextBox();
            tbMOSI = new System.Windows.Forms.TextBox();
            bTransfer = new System.Windows.Forms.Button();
            groupBox2 = new System.Windows.Forms.GroupBox();
            groupBox3 = new System.Windows.Forms.GroupBox();
            rbSPIMode3 = new System.Windows.Forms.RadioButton();
            rbSPIMode1 = new System.Windows.Forms.RadioButton();
            rbSPIMode0 = new System.Windows.Forms.RadioButton();
            label1 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            bConfigure = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            swpdMOSI = new SerialWombatPinDropdown();
            swpdChipSelect = new SerialWombatPinDropdown();
            swpdMISO = new SerialWombatPinDropdown();
            groupBox1.SuspendLayout();
            gbTransfer.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gbTransfer);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new System.Drawing.Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(345, 326);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // gbTransfer
            // 
            gbTransfer.Controls.Add(ckbCSLow);
            gbTransfer.Controls.Add(label5);
            gbTransfer.Controls.Add(label4);
            gbTransfer.Controls.Add(tbMISO);
            gbTransfer.Controls.Add(tbMOSI);
            gbTransfer.Controls.Add(bTransfer);
            gbTransfer.Location = new System.Drawing.Point(6, 183);
            gbTransfer.Name = "gbTransfer";
            gbTransfer.Size = new System.Drawing.Size(333, 137);
            gbTransfer.TabIndex = 4;
            gbTransfer.TabStop = false;
            gbTransfer.Text = "Transfer";
            // 
            // ckbCSLow
            // 
            ckbCSLow.AutoSize = true;
            ckbCSLow.Location = new System.Drawing.Point(145, 111);
            ckbCSLow.Name = "ckbCSLow";
            ckbCSLow.Size = new System.Drawing.Size(166, 19);
            ckbCSLow.TabIndex = 3;
            ckbCSLow.Text = "Keep CS Low after Transfer";
            ckbCSLow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            ckbCSLow.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(11, 62);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(39, 15);
            label5.TabIndex = 2;
            label5.Text = "MISO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(15, 19);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(166, 15);
            label4.TabIndex = 2;
            label4.Text = "MOSI (data to send to device):";
            // 
            // tbMISO
            // 
            tbMISO.Location = new System.Drawing.Point(6, 79);
            tbMISO.Name = "tbMISO";
            tbMISO.Size = new System.Drawing.Size(321, 23);
            tbMISO.TabIndex = 1;
            tbMISO.Text = "Received Data Is Here";
            // 
            // tbMOSI
            // 
            tbMOSI.Location = new System.Drawing.Point(6, 36);
            tbMOSI.Name = "tbMOSI";
            tbMOSI.Size = new System.Drawing.Size(321, 23);
            tbMOSI.TabIndex = 1;
            // 
            // bTransfer
            // 
            bTransfer.Location = new System.Drawing.Point(6, 108);
            bTransfer.Name = "bTransfer";
            bTransfer.Size = new System.Drawing.Size(75, 23);
            bTransfer.TabIndex = 0;
            bTransfer.Text = "Transfer";
            bTransfer.UseVisualStyleBackColor = true;
            bTransfer.Click += bTransfer_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(bConfigure);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(swpdMOSI);
            groupBox2.Controls.Add(swpdChipSelect);
            groupBox2.Controls.Add(swpdMISO);
            groupBox2.Location = new System.Drawing.Point(6, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(309, 155);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Configure";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbSPIMode3);
            groupBox3.Controls.Add(rbSPIMode1);
            groupBox3.Controls.Add(rbSPIMode0);
            groupBox3.Location = new System.Drawing.Point(171, 22);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new System.Drawing.Size(75, 91);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "SPI Mode";
            // 
            // rbSPIMode3
            // 
            rbSPIMode3.AutoSize = true;
            rbSPIMode3.Location = new System.Drawing.Point(12, 62);
            rbSPIMode3.Name = "rbSPIMode3";
            rbSPIMode3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            rbSPIMode3.Size = new System.Drawing.Size(31, 19);
            rbSPIMode3.TabIndex = 0;
            rbSPIMode3.Text = "3";
            rbSPIMode3.UseVisualStyleBackColor = true;
            // 
            // rbSPIMode1
            // 
            rbSPIMode1.AutoSize = true;
            rbSPIMode1.Location = new System.Drawing.Point(12, 41);
            rbSPIMode1.Name = "rbSPIMode1";
            rbSPIMode1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            rbSPIMode1.Size = new System.Drawing.Size(31, 19);
            rbSPIMode1.TabIndex = 0;
            rbSPIMode1.Text = "1";
            rbSPIMode1.UseVisualStyleBackColor = true;
            // 
            // rbSPIMode0
            // 
            rbSPIMode0.AutoSize = true;
            rbSPIMode0.Checked = true;
            rbSPIMode0.Location = new System.Drawing.Point(12, 20);
            rbSPIMode0.Name = "rbSPIMode0";
            rbSPIMode0.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            rbSPIMode0.Size = new System.Drawing.Size(31, 19);
            rbSPIMode0.TabIndex = 0;
            rbSPIMode0.TabStop = true;
            rbSPIMode0.Text = "0";
            rbSPIMode0.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(6, 28);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(59, 15);
            label1.TabIndex = 2;
            label1.Text = "MOSI Pin:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(6, 88);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(44, 15);
            label3.TabIndex = 2;
            label3.Text = "CS Pin:";
            // 
            // bConfigure
            // 
            bConfigure.Location = new System.Drawing.Point(6, 119);
            bConfigure.Name = "bConfigure";
            bConfigure.Size = new System.Drawing.Size(75, 23);
            bConfigure.TabIndex = 0;
            bConfigure.Text = "Configure";
            bConfigure.UseVisualStyleBackColor = true;
            bConfigure.Click += bConfigure_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(6, 57);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(59, 15);
            label2.TabIndex = 2;
            label2.Text = "MISO Pin:";
            // 
            // swpdMOSI
            // 
            swpdMOSI.IncludeNAPin = true;
            swpdMOSI.Location = new System.Drawing.Point(71, 26);
            swpdMOSI.Name = "swpdMOSI";
            swpdMOSI.Pin = 255;
            swpdMOSI.PinType = SerialWombat.SerialWombatPinType.OutputPin;
            swpdMOSI.Size = new System.Drawing.Size(65, 25);
            swpdMOSI.TabIndex = 1;
            // 
            // swpdChipSelect
            // 
            swpdChipSelect.IncludeNAPin = true;
            swpdChipSelect.Location = new System.Drawing.Point(71, 88);
            swpdChipSelect.Name = "swpdChipSelect";
            swpdChipSelect.Pin = 255;
            swpdChipSelect.PinType = SerialWombat.SerialWombatPinType.OutputPin;
            swpdChipSelect.Size = new System.Drawing.Size(65, 25);
            swpdChipSelect.TabIndex = 1;
            // 
            // swpdMISO
            // 
            swpdMISO.IncludeNAPin = true;
            swpdMISO.Location = new System.Drawing.Point(71, 57);
            swpdMISO.Name = "swpdMISO";
            swpdMISO.Pin = 255;
            swpdMISO.PinType = SerialWombat.SerialWombatPinType.InputPin;
            swpdMISO.Size = new System.Drawing.Size(65, 25);
            swpdMISO.TabIndex = 1;
            // 
            // SPIControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(groupBox1);
            Name = "SPIControl";
            Size = new System.Drawing.Size(351, 332);
            groupBox1.ResumeLayout(false);
            gbTransfer.ResumeLayout(false);
            gbTransfer.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button bConfigure;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private SerialWombatPinDropdown swpdMOSI;
        private SerialWombatPinDropdown swpdChipSelect;
        private SerialWombatPinDropdown swpdMISO;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rbSPIMode0;
        private System.Windows.Forms.RadioButton rbSPIMode3;
        private System.Windows.Forms.RadioButton rbSPIMode1;
        private System.Windows.Forms.GroupBox gbTransfer;
        private System.Windows.Forms.CheckBox ckbCSLow;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbMISO;
        private System.Windows.Forms.TextBox tbMOSI;
        private System.Windows.Forms.Button bTransfer;
    }
}
