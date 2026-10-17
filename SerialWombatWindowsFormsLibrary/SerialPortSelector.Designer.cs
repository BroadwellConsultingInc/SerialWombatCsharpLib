namespace SerialWombatWindowsFormsLibrary
{
    partial class SerialPortSelector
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
            button1 = new System.Windows.Forms.Button();
            bCancel = new System.Windows.Forms.Button();
            listBox1 = new System.Windows.Forms.ListBox();
            label1 = new System.Windows.Forms.Label();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            cbI2CAddress = new System.Windows.Forms.ComboBox();
            ckbNoAddressing = new System.Windows.Forms.CheckBox();
            toolTip1 = new System.Windows.Forms.ToolTip(components);
            ckbStayInBoot = new System.Windows.Forms.CheckBox();
            linkLabel1 = new System.Windows.Forms.LinkLabel();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(25, 193);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(120, 23);
            button1.TabIndex = 0;
            button1.Text = "XIAO SAMD21";
            toolTip1.SetToolTip(button1, "Use this Button if your UART to I2C Bridge is SAMD21 Based");
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // bCancel
            // 
            bCancel.Location = new System.Drawing.Point(166, 238);
            bCancel.Name = "bCancel";
            bCancel.Size = new System.Drawing.Size(75, 23);
            bCancel.TabIndex = 0;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.HorizontalScrollbar = true;
            listBox1.Location = new System.Drawing.Point(25, 13);
            listBox1.Name = "listBox1";
            listBox1.Size = new System.Drawing.Size(356, 154);
            listBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(25, 170);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(39, 15);
            label1.TabIndex = 2;
            label1.Text = "Open:";
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(25, 222);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(120, 23);
            button3.TabIndex = 3;
            button3.Text = "XIAO ESP32";
            toolTip1.SetToolTip(button3, "Use this Button if your UART to I2C Bridge is ESP32 Based");
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(25, 251);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(120, 45);
            button4.TabIndex = 4;
            button4.Text = "Uno/Pico/Generic/WROOM";
            toolTip1.SetToolTip(button4, "Use this Button for Arduino Uno or Mega, or try it first for boards not listed");
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(166, 193);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(72, 15);
            label2.TabIndex = 12;
            label2.Text = "I2C Address:";
            // 
            // cbI2CAddress
            // 
            cbI2CAddress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbI2CAddress.FormattingEnabled = true;
            cbI2CAddress.Items.AddRange(new object[] { "default", "0x60", "0x61", "0x62", "0x63", "0x64", "0x65", "0x66", "0x67", "0x68", "0x69", "0x6A", "0x6B", "0x6C", "0x6D", "0x6E", "0x6F" });
            cbI2CAddress.Location = new System.Drawing.Point(260, 193);
            cbI2CAddress.Name = "cbI2CAddress";
            cbI2CAddress.Size = new System.Drawing.Size(121, 23);
            cbI2CAddress.TabIndex = 11;
            toolTip1.SetToolTip(cbI2CAddress, "Select the I2C Address of your Serial Wombat chip, or leave blank to have the bridge app find the lowest address chip");
            // 
            // ckbNoAddressing
            // 
            ckbNoAddressing.AutoSize = true;
            ckbNoAddressing.Location = new System.Drawing.Point(166, 277);
            ckbNoAddressing.Name = "ckbNoAddressing";
            ckbNoAddressing.Size = new System.Drawing.Size(104, 19);
            ckbNoAddressing.TabIndex = 13;
            ckbNoAddressing.Text = "No Addressing";
            toolTip1.SetToolTip(ckbNoAddressing, "Check this box if you're using a SW18AB in UART mode or a legacy  non-addressing UART to I2C Bridge");
            ckbNoAddressing.UseVisualStyleBackColor = true;
            ckbNoAddressing.CheckedChanged += ckbNoAddressing_CheckedChanged;
            // 
            // ckbStayInBoot
            // 
            ckbStayInBoot.AutoSize = true;
            ckbStayInBoot.Location = new System.Drawing.Point(292, 277);
            ckbStayInBoot.Name = "ckbStayInBoot";
            ckbStayInBoot.Size = new System.Drawing.Size(89, 19);
            ckbStayInBoot.TabIndex = 13;
            ckbStayInBoot.Text = "Stay In Boot";
            ckbStayInBoot.UseVisualStyleBackColor = true;
            ckbStayInBoot.CheckedChanged += ckbNoAddressing_CheckedChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new System.Drawing.Point(25, 299);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new System.Drawing.Size(223, 15);
            linkLabel1.TabIndex = 14;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Configure a Raspberry Pi Pico as a Bridge";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(12, 327);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(258, 15);
            label3.TabIndex = 15;
            label3.Text = "Pico Bridge: Pin3 -> GND , Pin 4 - GP2 -> VDD,  ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(12, 349);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(193, 15);
            label4.TabIndex = 16;
            label4.Text = "Pin 5 GP3 -> SCL, Pin 6 GP4 -> SDA";
            // 
            // SerialPortSelector
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(415, 373);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(ckbStayInBoot);
            Controls.Add(ckbNoAddressing);
            Controls.Add(label2);
            Controls.Add(cbI2CAddress);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(bCancel);
            Controls.Add(button1);
            Name = "SerialPortSelector";
            Text = "Select Serial Port";
            Load += SerialPortSelector_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbI2CAddress;
        private System.Windows.Forms.CheckBox ckbNoAddressing;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox ckbStayInBoot;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}