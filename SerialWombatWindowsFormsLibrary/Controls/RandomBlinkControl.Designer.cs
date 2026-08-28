namespace SerialWombatWindowsFormsLibrary.Controls
{
    partial class RandomBlinkControl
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
            components = new System.ComponentModel.Container();
            groupBox1 = new System.Windows.Forms.GroupBox();
            groupBox2 = new System.Windows.Forms.GroupBox();
            sbsiOffTimeMax = new SixteenBitSliderInput();
            sbsiOnTimeMax = new SixteenBitSliderInput();
            groupBox3 = new System.Windows.Forms.GroupBox();
            sbsiOffPWMMax = new SixteenBitSliderInput();
            sbsiOffPWMMin = new SixteenBitSliderInput();
            sbsiOnPWMMax = new SixteenBitSliderInput();
            sbsiOnPWMMin = new SixteenBitSliderInput();
            groupBox4 = new System.Windows.Forms.GroupBox();
            button4 = new System.Windows.Forms.Button();
            bConfigure = new System.Windows.Forms.Button();
            sbsiOffTimeMin = new SixteenBitSliderInput();
            sbsiOnTimeMin = new SixteenBitSliderInput();
            toolTip1 = new System.Windows.Forms.ToolTip(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new System.Drawing.Point(8, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(672, 389);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            toolTip1.SetToolTip(groupBox1, "Configures the Serial Wombat Random Blink pin mode for this pin. Random Blink alternates between on and off states using randomized durations and PWM levels.");
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(sbsiOffTimeMin);
            groupBox2.Controls.Add(sbsiOnTimeMin);
            groupBox2.Controls.Add(sbsiOffTimeMax);
            groupBox2.Controls.Add(sbsiOnTimeMax);
            groupBox2.Location = new System.Drawing.Point(10, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(326, 319);
            groupBox2.TabIndex = 31;
            groupBox2.TabStop = false;
            groupBox2.Text = "Times";
            toolTip1.SetToolTip(groupBox2, "Time limits for the random on and off intervals. The firmware randomly chooses each interval between the configured minimum and maximum values.");
            // 
            // sbsiOffTimeMax
            // 
            sbsiOffTimeMax.Location = new System.Drawing.Point(14, 166);
            sbsiOffTimeMax.Maximum = 65535;
            sbsiOffTimeMax.Minimum = 0;
            sbsiOffTimeMax.Name = "sbsiOffTimeMax";
            sbsiOffTimeMax.Size = new System.Drawing.Size(283, 76);
            sbsiOffTimeMax.TabIndex = 1;
            sbsiOffTimeMax.Text = "Off Time Max";
            sbsiOffTimeMax.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOffTimeMax, "Maximum off-state duration in milliseconds. Each off interval is randomly selected between Off Time Min and Off Time Max.");
            sbsiOffTimeMax.value = (ushort)2000;
            // 
            // sbsiOnTimeMax
            // 
            sbsiOnTimeMax.Location = new System.Drawing.Point(14, 22);
            sbsiOnTimeMax.Maximum = 65535;
            sbsiOnTimeMax.Minimum = 0;
            sbsiOnTimeMax.Name = "sbsiOnTimeMax";
            sbsiOnTimeMax.Size = new System.Drawing.Size(283, 76);
            sbsiOnTimeMax.TabIndex = 0;
            sbsiOnTimeMax.Text = "On Time Max";
            sbsiOnTimeMax.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOnTimeMax, "Maximum on-state duration in milliseconds. Each on interval is randomly selected between On Time Min and On Time Max.");
            sbsiOnTimeMax.value = (ushort)2000;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(sbsiOffPWMMax);
            groupBox3.Controls.Add(sbsiOffPWMMin);
            groupBox3.Controls.Add(sbsiOnPWMMax);
            groupBox3.Controls.Add(sbsiOnPWMMin);
            groupBox3.Location = new System.Drawing.Point(342, 22);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new System.Drawing.Size(326, 319);
            groupBox3.TabIndex = 32;
            groupBox3.TabStop = false;
            groupBox3.Text = "PWM Values";
            toolTip1.SetToolTip(groupBox3, "PWM limits for the random on and off brightness values. PWM is 16-bit: 0 is fully off and 65535 is fully on.");
            // 
            // sbsiOffPWMMax
            // 
            sbsiOffPWMMax.Location = new System.Drawing.Point(14, 238);
            sbsiOffPWMMax.Maximum = 65535;
            sbsiOffPWMMax.Minimum = 0;
            sbsiOffPWMMax.Name = "sbsiOffPWMMax";
            sbsiOffPWMMax.Size = new System.Drawing.Size(283, 76);
            sbsiOffPWMMax.TabIndex = 3;
            sbsiOffPWMMax.Text = "Off PWM Max";
            sbsiOffPWMMax.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOffPWMMax, "Maximum 16-bit PWM value used while the output is in the off state. Use values above 0 for a dim 'off' level or idle glow.");
            sbsiOffPWMMax.value = (ushort)0;
            // 
            // sbsiOffPWMMin
            // 
            sbsiOffPWMMin.Location = new System.Drawing.Point(14, 166);
            sbsiOffPWMMin.Maximum = 65535;
            sbsiOffPWMMin.Minimum = 0;
            sbsiOffPWMMin.Name = "sbsiOffPWMMin";
            sbsiOffPWMMin.Size = new System.Drawing.Size(283, 76);
            sbsiOffPWMMin.TabIndex = 2;
            sbsiOffPWMMin.Text = "Off PWM Min";
            sbsiOffPWMMin.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOffPWMMin, "Minimum 16-bit PWM value used while the output is in the off state. Set both Off PWM Min and Max to 0 for fully off.");
            sbsiOffPWMMin.value = (ushort)0;
            // 
            // sbsiOnPWMMax
            // 
            sbsiOnPWMMax.Location = new System.Drawing.Point(14, 94);
            sbsiOnPWMMax.Maximum = 65535;
            sbsiOnPWMMax.Minimum = 0;
            sbsiOnPWMMax.Name = "sbsiOnPWMMax";
            sbsiOnPWMMax.Size = new System.Drawing.Size(283, 76);
            sbsiOnPWMMax.TabIndex = 1;
            sbsiOnPWMMax.Text = "On PWM Max";
            sbsiOnPWMMax.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOnPWMMax, "Maximum 16-bit PWM value used while the output is in the on state. 65535 is fully on.");
            sbsiOnPWMMax.value = ushort.MaxValue;
            // 
            // sbsiOnPWMMin
            // 
            sbsiOnPWMMin.Location = new System.Drawing.Point(14, 22);
            sbsiOnPWMMin.Maximum = 65535;
            sbsiOnPWMMin.Minimum = 0;
            sbsiOnPWMMin.Name = "sbsiOnPWMMin";
            sbsiOnPWMMin.Size = new System.Drawing.Size(283, 76);
            sbsiOnPWMMin.TabIndex = 0;
            sbsiOnPWMMin.Text = "On PWM Min";
            sbsiOnPWMMin.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOnPWMMin, "Minimum 16-bit PWM value used while the output is in the on state. Set On PWM Min lower than On PWM Max for randomized brightness.");
            sbsiOnPWMMin.value = ushort.MaxValue;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button4);
            groupBox4.Controls.Add(bConfigure);
            groupBox4.Location = new System.Drawing.Point(10, 342);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new System.Drawing.Size(658, 41);
            groupBox4.TabIndex = 33;
            groupBox4.TabStop = false;
            toolTip1.SetToolTip(groupBox4, "Configure the pin or generate matching Arduino example code for the current settings.");
            // 
            // button4
            // 
            button4.BackColor = System.Drawing.Color.MediumPurple;
            button4.Location = new System.Drawing.Point(592, 12);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(60, 23);
            button4.TabIndex = 30;
            button4.Text = "Gen Code";
            toolTip1.SetToolTip(button4, "Copy Arduino code to the clipboard that recreates the current Random Blink configuration.");
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // bConfigure
            // 
            bConfigure.Location = new System.Drawing.Point(6, 12);
            bConfigure.Name = "bConfigure";
            bConfigure.Size = new System.Drawing.Size(75, 23);
            bConfigure.TabIndex = 3;
            bConfigure.Text = "Configure";
            toolTip1.SetToolTip(bConfigure, "Enable Random Blink mode on this pin and send the selected time and PWM ranges to the Serial Wombat chip.");
            bConfigure.UseVisualStyleBackColor = true;
            bConfigure.Click += bConfigure_Click;
            // 
            // sbsiOffTimeMin
            // 
            sbsiOffTimeMin.Location = new System.Drawing.Point(14, 238);
            sbsiOffTimeMin.Maximum = 65535;
            sbsiOffTimeMin.Minimum = 0;
            sbsiOffTimeMin.Name = "sbsiOffTimeMin";
            sbsiOffTimeMin.Size = new System.Drawing.Size(283, 76);
            sbsiOffTimeMin.TabIndex = 3;
            sbsiOffTimeMin.Text = "Off Time Min";
            sbsiOffTimeMin.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOffTimeMin, "Minimum off-state duration in milliseconds. Set to 0 to allow very short off intervals.");
            sbsiOffTimeMin.value = (ushort)0;
            // 
            // sbsiOnTimeMin
            // 
            sbsiOnTimeMin.Location = new System.Drawing.Point(14, 94);
            sbsiOnTimeMin.Maximum = 65535;
            sbsiOnTimeMin.Minimum = 0;
            sbsiOnTimeMin.Name = "sbsiOnTimeMin";
            sbsiOnTimeMin.Size = new System.Drawing.Size(283, 76);
            sbsiOnTimeMin.TabIndex = 2;
            sbsiOnTimeMin.Text = "On Time Min";
            sbsiOnTimeMin.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiOnTimeMin, "Minimum on-state duration in milliseconds. Set to 0 to allow very short flashes.");
            sbsiOnTimeMin.value = (ushort)0;
            // 
            // RandomBlinkControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(groupBox1);
            Name = "RandomBlinkControl";
            Size = new System.Drawing.Size(683, 398);
            toolTip1.SetToolTip(this, "Random Blink output control. Configure randomized on/off times and randomized PWM brightness ranges for decorative blink effects.");
            Load += RandomBlinkControl_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private SixteenBitSliderInput sbsiOnTimeMax;
        private SixteenBitSliderInput sbsiOffTimeMax;
        private System.Windows.Forms.GroupBox groupBox3;
        private SixteenBitSliderInput sbsiOnPWMMin;
        private SixteenBitSliderInput sbsiOnPWMMax;
        private SixteenBitSliderInput sbsiOffPWMMin;
        private SixteenBitSliderInput sbsiOffPWMMax;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button bConfigure;
        private SixteenBitSliderInput sbsiOnTimeMin;
        private SixteenBitSliderInput sbsiOffTimeMin;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
