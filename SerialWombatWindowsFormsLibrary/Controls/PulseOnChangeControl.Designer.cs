namespace SerialWombatWindowsFormsLibrary
{
    partial class PulseOnChangeControl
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
            button1 = new System.Windows.Forms.Button();
            bConfigureEntry = new System.Windows.Forms.Button();
            label6 = new System.Windows.Forms.Label();
            swpdcSecondSource = new SerialWombatPublicDataControl();
            groupBox2 = new System.Windows.Forms.GroupBox();
            groupBox4 = new System.Windows.Forms.GroupBox();
            rbSeconds = new System.Windows.Forms.RadioButton();
            rbmsec = new System.Windows.Forms.RadioButton();
            bGenCode = new System.Windows.Forms.Button();
            bConfigure = new System.Windows.Forms.Button();
            sbsiDutyCycle = new SixteenBitSliderInput();
            sbsiPWMPeriod = new SixteenBitSliderInput();
            label5 = new System.Windows.Forms.Label();
            groupBox3 = new System.Windows.Forms.GroupBox();
            rbLogicalOr = new System.Windows.Forms.RadioButton();
            rbLogicalAnd = new System.Windows.Forms.RadioButton();
            label4 = new System.Windows.Forms.Label();
            edActive = new EnumDropdown();
            sbsiInactiveTime = new SixteenBitSliderInput();
            edInactive = new EnumDropdown();
            sbsiActiveTime = new SixteenBitSliderInput();
            sbsiParam2 = new SixteenBitSliderInput();
            sbsiParam1 = new SixteenBitSliderInput();
            edMode = new EnumDropdown();
            cbEntry = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            swpdcFirstSource = new SerialWombatPublicDataControl();
            swpdInactiveToActiveTargetPin = new SerialWombatPinDropdown();
            label7 = new System.Windows.Forms.Label();
            sbsiInactivetoActivePinValueOutput = new SixteenBitSliderInput();
            label8 = new System.Windows.Forms.Label();
            sbsiActivetoInactivePinValueOutput = new SixteenBitSliderInput();
            label9 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            swpdActivetoInactiveTargetPin = new SerialWombatPinDropdown();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.AutoSize = true;
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(bConfigureEntry);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(swpdcSecondSource);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(sbsiParam2);
            groupBox1.Controls.Add(sbsiParam1);
            groupBox1.Controls.Add(edMode);
            groupBox1.Controls.Add(cbEntry);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(swpdcFirstSource);
            groupBox1.Location = new System.Drawing.Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(973, 730);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // button1
            // 
            button1.BackColor = System.Drawing.Color.MediumPurple;
            button1.Location = new System.Drawing.Point(615, 418);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(45, 47);
            button1.TabIndex = 33;
            button1.TabStop = false;
            button1.Text = "Gen Code";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // bConfigureEntry
            // 
            bConfigureEntry.Location = new System.Drawing.Point(464, 418);
            bConfigureEntry.Name = "bConfigureEntry";
            bConfigureEntry.Size = new System.Drawing.Size(138, 23);
            bConfigureEntry.TabIndex = 9;
            bConfigureEntry.Text = "ConfigureEntry";
            bConfigureEntry.UseVisualStyleBackColor = true;
            bConfigureEntry.Click += bConfigureEntry_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(374, 186);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(88, 15);
            label6.TabIndex = 8;
            label6.Text = "Second Source:";
            // 
            // swpdcSecondSource
            // 
            swpdcSecondSource.DataSourceValue = 0;
            swpdcSecondSource.DropDownToolTip = "";
            swpdcSecondSource.Enabled = false;
            swpdcSecondSource.Location = new System.Drawing.Point(374, 204);
            swpdcSecondSource.Name = "swpdcSecondSource";
            swpdcSecondSource.Size = new System.Drawing.Size(286, 35);
            swpdcSecondSource.TabIndex = 7;
            // 
            // groupBox2
            // 
            groupBox2.AutoSize = true;
            groupBox2.Controls.Add(swpdActivetoInactiveTargetPin);
            groupBox2.Controls.Add(swpdInactiveToActiveTargetPin);
            groupBox2.Controls.Add(groupBox4);
            groupBox2.Controls.Add(bGenCode);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(bConfigure);
            groupBox2.Controls.Add(sbsiDutyCycle);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(sbsiPWMPeriod);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(sbsiActivetoInactivePinValueOutput);
            groupBox2.Controls.Add(sbsiInactivetoActivePinValueOutput);
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(edActive);
            groupBox2.Controls.Add(sbsiInactiveTime);
            groupBox2.Controls.Add(edInactive);
            groupBox2.Controls.Add(sbsiActiveTime);
            groupBox2.Location = new System.Drawing.Point(10, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(358, 686);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Mode Configuration";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(rbSeconds);
            groupBox4.Controls.Add(rbmsec);
            groupBox4.Location = new System.Drawing.Point(6, 92);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new System.Drawing.Size(184, 43);
            groupBox4.TabIndex = 33;
            groupBox4.TabStop = false;
            groupBox4.Text = "Active Time Units";
            // 
            // rbSeconds
            // 
            rbSeconds.AutoSize = true;
            rbSeconds.Location = new System.Drawing.Point(81, 18);
            rbSeconds.Name = "rbSeconds";
            rbSeconds.Size = new System.Drawing.Size(69, 19);
            rbSeconds.TabIndex = 0;
            rbSeconds.Text = "Seconds";
            rbSeconds.UseVisualStyleBackColor = true;
            // 
            // rbmsec
            // 
            rbmsec.AutoSize = true;
            rbmsec.Checked = true;
            rbmsec.Location = new System.Drawing.Point(16, 18);
            rbmsec.Name = "rbmsec";
            rbmsec.Size = new System.Drawing.Size(54, 19);
            rbmsec.TabIndex = 0;
            rbmsec.TabStop = true;
            rbmsec.Text = "mSec";
            rbmsec.UseVisualStyleBackColor = true;
            // 
            // bGenCode
            // 
            bGenCode.BackColor = System.Drawing.Color.MediumPurple;
            bGenCode.Location = new System.Drawing.Point(264, 632);
            bGenCode.Name = "bGenCode";
            bGenCode.Size = new System.Drawing.Size(82, 32);
            bGenCode.TabIndex = 32;
            bGenCode.TabStop = false;
            bGenCode.Text = "Gen Code";
            bGenCode.UseVisualStyleBackColor = false;
            bGenCode.Click += bGenCode_Click;
            // 
            // bConfigure
            // 
            bConfigure.Location = new System.Drawing.Point(10, 632);
            bConfigure.Name = "bConfigure";
            bConfigure.Size = new System.Drawing.Size(75, 23);
            bConfigure.TabIndex = 8;
            bConfigure.Text = "Configure";
            bConfigure.UseVisualStyleBackColor = true;
            bConfigure.Click += bConfigure_Click;
            // 
            // sbsiDutyCycle
            // 
            sbsiDutyCycle.Location = new System.Drawing.Point(169, 358);
            sbsiDutyCycle.Maximum = 65535;
            sbsiDutyCycle.Minimum = 0;
            sbsiDutyCycle.Name = "sbsiDutyCycle";
            sbsiDutyCycle.Size = new System.Drawing.Size(183, 76);
            sbsiDutyCycle.TabIndex = 7;
            sbsiDutyCycle.Text = "DutyCycle";
            sbsiDutyCycle.TextBoxHint = "";
            sbsiDutyCycle.value = (ushort)32768;
            // 
            // sbsiPWMPeriod
            // 
            sbsiPWMPeriod.Location = new System.Drawing.Point(2, 358);
            sbsiPWMPeriod.Maximum = 65535;
            sbsiPWMPeriod.Minimum = 0;
            sbsiPWMPeriod.Name = "sbsiPWMPeriod";
            sbsiPWMPeriod.Size = new System.Drawing.Size(174, 76);
            sbsiPWMPeriod.TabIndex = 7;
            sbsiPWMPeriod.Text = "PWM Period (0 = NO PWM)";
            sbsiPWMPeriod.TextBoxHint = "";
            sbsiPWMPeriod.value = (ushort)0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(151, 17);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(82, 15);
            label5.TabIndex = 3;
            label5.Text = "Inactive Mode";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbLogicalOr);
            groupBox3.Controls.Add(rbLogicalAnd);
            groupBox3.Location = new System.Drawing.Point(0, 295);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new System.Drawing.Size(207, 57);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Entry Combination";
            // 
            // rbLogicalOr
            // 
            rbLogicalOr.AutoSize = true;
            rbLogicalOr.Checked = true;
            rbLogicalOr.Location = new System.Drawing.Point(115, 22);
            rbLogicalOr.Name = "rbLogicalOr";
            rbLogicalOr.Size = new System.Drawing.Size(79, 19);
            rbLogicalOr.TabIndex = 1;
            rbLogicalOr.TabStop = true;
            rbLogicalOr.Text = "Logical Or";
            rbLogicalOr.UseVisualStyleBackColor = true;
            // 
            // rbLogicalAnd
            // 
            rbLogicalAnd.AutoSize = true;
            rbLogicalAnd.Location = new System.Drawing.Point(10, 22);
            rbLogicalAnd.Name = "rbLogicalAnd";
            rbLogicalAnd.Size = new System.Drawing.Size(88, 19);
            rbLogicalAnd.TabIndex = 0;
            rbLogicalAnd.Text = "Logical And";
            rbLogicalAnd.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(6, 17);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(77, 15);
            label4.TabIndex = 1;
            label4.Text = "Active Mode:";
            // 
            // edActive
            // 
            edActive.DropDownToolTip = "";
            edActive.dropdowntype = "SerialWombatClassLibrary.SerialWombat.SerialWombatPinStates";
            edActive.Location = new System.Drawing.Point(6, 35);
            edActive.Name = "edActive";
            edActive.Size = new System.Drawing.Size(122, 35);
            edActive.TabIndex = 0;
            edActive.Value = 0;
            // 
            // sbsiInactiveTime
            // 
            sbsiInactiveTime.Location = new System.Drawing.Point(0, 223);
            sbsiInactiveTime.Maximum = 65535;
            sbsiInactiveTime.Minimum = 0;
            sbsiInactiveTime.Name = "sbsiInactiveTime";
            sbsiInactiveTime.Size = new System.Drawing.Size(328, 76);
            sbsiInactiveTime.TabIndex = 5;
            sbsiInactiveTime.Text = "Inactive Time (mS)";
            sbsiInactiveTime.TextBoxHint = "";
            sbsiInactiveTime.value = (ushort)200;
            // 
            // edInactive
            // 
            edInactive.DropDownToolTip = "";
            edInactive.dropdowntype = "SerialWombatClassLibrary.SerialWombat.SerialWombatPinStates";
            edInactive.Location = new System.Drawing.Point(151, 35);
            edInactive.Name = "edInactive";
            edInactive.Size = new System.Drawing.Size(122, 35);
            edInactive.TabIndex = 2;
            edInactive.Value = 0;
            // 
            // sbsiActiveTime
            // 
            sbsiActiveTime.Location = new System.Drawing.Point(0, 141);
            sbsiActiveTime.Maximum = 65535;
            sbsiActiveTime.Minimum = 0;
            sbsiActiveTime.Name = "sbsiActiveTime";
            sbsiActiveTime.Size = new System.Drawing.Size(328, 76);
            sbsiActiveTime.TabIndex = 5;
            sbsiActiveTime.Text = "Active Time";
            sbsiActiveTime.TextBoxHint = "";
            sbsiActiveTime.value = (ushort)100;
            // 
            // sbsiParam2
            // 
            sbsiParam2.Enabled = false;
            sbsiParam2.Location = new System.Drawing.Point(374, 336);
            sbsiParam2.Maximum = 65535;
            sbsiParam2.Minimum = 0;
            sbsiParam2.Name = "sbsiParam2";
            sbsiParam2.Size = new System.Drawing.Size(328, 76);
            sbsiParam2.TabIndex = 5;
            sbsiParam2.Text = "Param 2";
            sbsiParam2.TextBoxHint = "";
            sbsiParam2.value = (ushort)0;
            // 
            // sbsiParam1
            // 
            sbsiParam1.Enabled = false;
            sbsiParam1.Location = new System.Drawing.Point(374, 254);
            sbsiParam1.Maximum = 65535;
            sbsiParam1.Minimum = 0;
            sbsiParam1.Name = "sbsiParam1";
            sbsiParam1.Size = new System.Drawing.Size(328, 76);
            sbsiParam1.TabIndex = 5;
            sbsiParam1.Text = "Param 1";
            sbsiParam1.TextBoxHint = "";
            sbsiParam1.value = (ushort)0;
            // 
            // edMode
            // 
            edMode.DropDownToolTip = "";
            edMode.dropdowntype = "SerialWombatClassLibrary.SerialWombat.PulseOnChangeModes";
            edMode.Location = new System.Drawing.Point(374, 150);
            edMode.Name = "edMode";
            edMode.Size = new System.Drawing.Size(274, 35);
            edMode.TabIndex = 4;
            edMode.Value = 0;
            edMode.SelectedEnumChanged += edMode_SelectedEnumChanged;
            // 
            // cbEntry
            // 
            cbEntry.FormattingEnabled = true;
            cbEntry.Items.AddRange(new object[] { "0", "1", "2", "3" });
            cbEntry.Location = new System.Drawing.Point(418, 31);
            cbEntry.Name = "cbEntry";
            cbEntry.Size = new System.Drawing.Size(121, 23);
            cbEntry.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(374, 132);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(41, 15);
            label3.TabIndex = 1;
            label3.Text = "Mode:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(374, 72);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "Data Source:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(374, 34);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(37, 15);
            label1.TabIndex = 1;
            label1.Text = "Entry:";
            // 
            // swpdcFirstSource
            // 
            swpdcFirstSource.DataSourceValue = 0;
            swpdcFirstSource.DropDownToolTip = "";
            swpdcFirstSource.Location = new System.Drawing.Point(374, 90);
            swpdcFirstSource.Name = "swpdcFirstSource";
            swpdcFirstSource.Size = new System.Drawing.Size(286, 35);
            swpdcFirstSource.TabIndex = 0;
            // 
            // swpdInactiveToActiveTargetPin
            // 
            swpdInactiveToActiveTargetPin.IncludeNAPin = true;
            swpdInactiveToActiveTargetPin.Location = new System.Drawing.Point(10, 476);
            swpdInactiveToActiveTargetPin.Name = "swpdInactiveToActiveTargetPin";
            swpdInactiveToActiveTargetPin.Pin = 255;
            swpdInactiveToActiveTargetPin.PinType = SerialWombat.SerialWombatPinType.SerialWombatPin;
            swpdInactiveToActiveTargetPin.Size = new System.Drawing.Size(65, 25);
            swpdInactiveToActiveTargetPin.TabIndex = 36;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(10, 432);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(152, 15);
            label7.TabIndex = 35;
            label7.Text = "Inactive to Active Pin Write:";
            // 
            // sbsiInactivetoActivePinValueOutput
            // 
            sbsiInactivetoActivePinValueOutput.Location = new System.Drawing.Point(87, 450);
            sbsiInactivetoActivePinValueOutput.Maximum = 65535;
            sbsiInactivetoActivePinValueOutput.Minimum = 0;
            sbsiInactivetoActivePinValueOutput.Name = "sbsiInactivetoActivePinValueOutput";
            sbsiInactivetoActivePinValueOutput.Size = new System.Drawing.Size(241, 76);
            sbsiInactivetoActivePinValueOutput.TabIndex = 34;
            sbsiInactivetoActivePinValueOutput.Text = "PinSetValue";
            sbsiInactivetoActivePinValueOutput.TextBoxHint = "";
            sbsiInactivetoActivePinValueOutput.value = (ushort)0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(10, 458);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(27, 15);
            label8.TabIndex = 35;
            label8.Text = "Pin:";
            // 
            // sbsiActivetoInactivePinValueOutput
            // 
            sbsiActivetoInactivePinValueOutput.Location = new System.Drawing.Point(87, 550);
            sbsiActivetoInactivePinValueOutput.Maximum = 65535;
            sbsiActivetoInactivePinValueOutput.Minimum = 0;
            sbsiActivetoInactivePinValueOutput.Name = "sbsiActivetoInactivePinValueOutput";
            sbsiActivetoInactivePinValueOutput.Size = new System.Drawing.Size(241, 76);
            sbsiActivetoInactivePinValueOutput.TabIndex = 34;
            sbsiActivetoInactivePinValueOutput.Text = "PinSetValue";
            sbsiActivetoInactivePinValueOutput.TextBoxHint = "";
            sbsiActivetoInactivePinValueOutput.value = (ushort)0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(10, 532);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(152, 15);
            label9.TabIndex = 35;
            label9.Text = "Active to Inactive Pin Write:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(10, 558);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(27, 15);
            label10.TabIndex = 35;
            label10.Text = "Pin:";
            // 
            // swpdActivetoInactiveTargetPin
            // 
            swpdActivetoInactiveTargetPin.IncludeNAPin = true;
            swpdActivetoInactiveTargetPin.Location = new System.Drawing.Point(10, 576);
            swpdActivetoInactiveTargetPin.Name = "swpdActivetoInactiveTargetPin";
            swpdActivetoInactiveTargetPin.Pin = 255;
            swpdActivetoInactiveTargetPin.PinType = SerialWombat.SerialWombatPinType.SerialWombatPin;
            swpdActivetoInactiveTargetPin.Size = new System.Drawing.Size(65, 25);
            swpdActivetoInactiveTargetPin.TabIndex = 36;
            // 
            // PulseOnChangeControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(groupBox1);
            Name = "PulseOnChangeControl";
            Size = new System.Drawing.Size(979, 736);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private EnumDropdown edMode;
        private System.Windows.Forms.ComboBox cbEntry;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private SerialWombatPublicDataControl swpdcFirstSource;
        private System.Windows.Forms.GroupBox groupBox2;
        private SixteenBitSliderInput sbsiParam2;
        private SixteenBitSliderInput sbsiParam1;
        private EnumDropdown edActive;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bConfigure;
        private SixteenBitSliderInput sbsiDutyCycle;
        private SixteenBitSliderInput sbsiPWMPeriod;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rbLogicalOr;
        private System.Windows.Forms.RadioButton rbLogicalAnd;
        private SixteenBitSliderInput sbsiInactiveTime;
        private EnumDropdown edInactive;
        private SixteenBitSliderInput sbsiActiveTime;
        private System.Windows.Forms.Label label6;
        private SerialWombatPublicDataControl swpdcSecondSource;
        private System.Windows.Forms.Button bConfigureEntry;
        private System.Windows.Forms.Button bGenCode;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rbSeconds;
        private System.Windows.Forms.RadioButton rbmsec;
        private SerialWombatPinDropdown swpdInactiveToActiveTargetPin;
        private System.Windows.Forms.Label label7;
        private SixteenBitSliderInput sbsiInactivetoActivePinValueOutput;
        private System.Windows.Forms.Label label8;
        private SerialWombatPinDropdown swpdActivetoInactiveTargetPin;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private SixteenBitSliderInput sbsiActivetoInactivePinValueOutput;
    }
}
