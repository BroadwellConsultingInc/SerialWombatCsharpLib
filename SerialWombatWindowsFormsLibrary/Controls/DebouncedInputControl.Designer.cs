namespace SerialWombatWindowsFormsLibrary.Controls
{
    partial class DebouncedInputControl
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
            gbSW18AB = new System.Windows.Forms.GroupBox();
            swpdTargetPin = new SerialWombatPinDropdown();
            label4 = new System.Windows.Forms.Label();
            sbsiDoubleClickValue = new SixteenBitSliderInput();
            sbsiPinValueOutput = new SixteenBitSliderInput();
            sbsiDoubleClickTime = new SixteenBitSliderInput();
            ckbToggleSimulation = new System.Windows.Forms.CheckBox();
            bOpenPublicDataViewer = new System.Windows.Forms.Button();
            linkLabel2 = new System.Windows.Forms.LinkLabel();
            linkLabel1 = new System.Windows.Forms.LinkLabel();
            lTransitions = new System.Windows.Forms.Label();
            lDoubleClicks = new System.Windows.Forms.Label();
            lTimePressed = new System.Windows.Forms.Label();
            ckbInvert = new System.Windows.Forms.CheckBox();
            sbsiDebouncePeriod = new SixteenBitSliderInput();
            bGenCode = new System.Windows.Forms.Button();
            ckbPullUp = new System.Windows.Forms.CheckBox();
            lFrequency = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ckbAutosample = new System.Windows.Forms.CheckBox();
            bSample = new System.Windows.Forms.Button();
            bConfigure = new System.Windows.Forms.Button();
            toolTip1 = new System.Windows.Forms.ToolTip(components);
            groupBox1.SuspendLayout();
            gbSW18AB.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gbSW18AB);
            groupBox1.Controls.Add(bOpenPublicDataViewer);
            groupBox1.Controls.Add(linkLabel2);
            groupBox1.Controls.Add(linkLabel1);
            groupBox1.Controls.Add(lTransitions);
            groupBox1.Controls.Add(lDoubleClicks);
            groupBox1.Controls.Add(lTimePressed);
            groupBox1.Controls.Add(ckbInvert);
            groupBox1.Controls.Add(sbsiDebouncePeriod);
            groupBox1.Controls.Add(bGenCode);
            groupBox1.Controls.Add(ckbPullUp);
            groupBox1.Controls.Add(lFrequency);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(ckbAutosample);
            groupBox1.Controls.Add(bSample);
            groupBox1.Controls.Add(bConfigure);
            groupBox1.Location = new System.Drawing.Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(460, 503);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // gbSW18AB
            // 
            gbSW18AB.Controls.Add(swpdTargetPin);
            gbSW18AB.Controls.Add(label4);
            gbSW18AB.Controls.Add(sbsiDoubleClickValue);
            gbSW18AB.Controls.Add(sbsiPinValueOutput);
            gbSW18AB.Controls.Add(sbsiDoubleClickTime);
            gbSW18AB.Controls.Add(ckbToggleSimulation);
            gbSW18AB.Location = new System.Drawing.Point(25, 173);
            gbSW18AB.Name = "gbSW18AB";
            gbSW18AB.Size = new System.Drawing.Size(401, 204);
            gbSW18AB.TabIndex = 40;
            gbSW18AB.TabStop = false;
            gbSW18AB.Text = "8B / 18AB";
            // 
            // swpdTargetPin
            // 
            swpdTargetPin.IncludeNAPin = true;
            swpdTargetPin.Location = new System.Drawing.Point(23, 83);
            swpdTargetPin.Name = "swpdTargetPin";
            swpdTargetPin.Pin = 255;
            swpdTargetPin.PinType = SerialWombat.SerialWombatPinType.SerialWombatPin;
            swpdTargetPin.Size = new System.Drawing.Size(65, 25);
            swpdTargetPin.TabIndex = 3;
            toolTip1.SetToolTip(swpdTargetPin, "Set this pin's public data to a value on press / doubleclick");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(23, 65);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(63, 15);
            label4.TabIndex = 2;
            label4.Text = "Target Pin:";
            // 
            // sbsiDoubleClickValue
            // 
            sbsiDoubleClickValue.Location = new System.Drawing.Point(203, 114);
            sbsiDoubleClickValue.Maximum = 65535;
            sbsiDoubleClickValue.Minimum = 0;
            sbsiDoubleClickValue.Name = "sbsiDoubleClickValue";
            sbsiDoubleClickValue.Size = new System.Drawing.Size(188, 76);
            sbsiDoubleClickValue.TabIndex = 1;
            sbsiDoubleClickValue.Text = "Double Click Value";
            sbsiDoubleClickValue.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiDoubleClickValue, "Value to set target pin to on double click");
            sbsiDoubleClickValue.value = (ushort)0;
            sbsiDoubleClickValue.Load += sixteenBitSliderInput1_Load;
            // 
            // sbsiPinValueOutput
            // 
            sbsiPinValueOutput.Location = new System.Drawing.Point(9, 114);
            sbsiPinValueOutput.Maximum = 65535;
            sbsiPinValueOutput.Minimum = 0;
            sbsiPinValueOutput.Name = "sbsiPinValueOutput";
            sbsiPinValueOutput.Size = new System.Drawing.Size(188, 76);
            sbsiPinValueOutput.TabIndex = 1;
            sbsiPinValueOutput.Text = "PinSetValue";
            sbsiPinValueOutput.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiPinValueOutput, "Value to set the target pin to on press");
            sbsiPinValueOutput.value = (ushort)0;
            sbsiPinValueOutput.Load += sixteenBitSliderInput1_Load;
            // 
            // sbsiDoubleClickTime
            // 
            sbsiDoubleClickTime.Location = new System.Drawing.Point(160, 18);
            sbsiDoubleClickTime.Maximum = 65535;
            sbsiDoubleClickTime.Minimum = 0;
            sbsiDoubleClickTime.Name = "sbsiDoubleClickTime";
            sbsiDoubleClickTime.Size = new System.Drawing.Size(235, 76);
            sbsiDoubleClickTime.TabIndex = 1;
            sbsiDoubleClickTime.Text = "Double Click time (mS)";
            sbsiDoubleClickTime.TextBoxHint = "";
            toolTip1.SetToolTip(sbsiDoubleClickTime, "Two button presses in this number of mS is interpreted as a double click");
            sbsiDoubleClickTime.value = (ushort)0;
            sbsiDoubleClickTime.Load += sixteenBitSliderInput1_Load;
            // 
            // ckbToggleSimulation
            // 
            ckbToggleSimulation.AutoSize = true;
            ckbToggleSimulation.Location = new System.Drawing.Point(23, 30);
            ckbToggleSimulation.Name = "ckbToggleSimulation";
            ckbToggleSimulation.Size = new System.Drawing.Size(122, 19);
            ckbToggleSimulation.TabIndex = 0;
            ckbToggleSimulation.Text = "Toggle Simulation";
            toolTip1.SetToolTip(ckbToggleSimulation, "Switch the pin public data between 0 and 65535 on each set of transitions");
            ckbToggleSimulation.UseVisualStyleBackColor = true;
            // 
            // bOpenPublicDataViewer
            // 
            bOpenPublicDataViewer.Location = new System.Drawing.Point(25, 130);
            bOpenPublicDataViewer.Name = "bOpenPublicDataViewer";
            bOpenPublicDataViewer.Size = new System.Drawing.Size(197, 23);
            bOpenPublicDataViewer.TabIndex = 39;
            bOpenPublicDataViewer.Text = "Open Public Data Viewer";
            bOpenPublicDataViewer.UseVisualStyleBackColor = true;
            bOpenPublicDataViewer.Click += bOpenPublicDataViewer_Click;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Location = new System.Drawing.Point(24, 475);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new System.Drawing.Size(81, 15);
            linkLabel2.TabIndex = 38;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Tutorial Video";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new System.Drawing.Point(196, 475);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new System.Drawing.Size(120, 15);
            linkLabel1.TabIndex = 37;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Class Documentation";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // lTransitions
            // 
            lTransitions.AutoSize = true;
            lTransitions.Location = new System.Drawing.Point(344, 424);
            lTransitions.Name = "lTransitions";
            lTransitions.Size = new System.Drawing.Size(12, 15);
            lTransitions.TabIndex = 36;
            lTransitions.Text = "-";
            // 
            // lDoubleClicks
            // 
            lDoubleClicks.AutoSize = true;
            lDoubleClicks.Location = new System.Drawing.Point(158, 453);
            lDoubleClicks.Name = "lDoubleClicks";
            lDoubleClicks.Size = new System.Drawing.Size(12, 15);
            lDoubleClicks.TabIndex = 36;
            lDoubleClicks.Text = "-";
            // 
            // lTimePressed
            // 
            lTimePressed.AutoSize = true;
            lTimePressed.Location = new System.Drawing.Point(158, 423);
            lTimePressed.Name = "lTimePressed";
            lTimePressed.Size = new System.Drawing.Size(12, 15);
            lTimePressed.TabIndex = 36;
            lTimePressed.Text = "-";
            // 
            // ckbInvert
            // 
            ckbInvert.AutoSize = true;
            ckbInvert.Checked = true;
            ckbInvert.CheckState = System.Windows.Forms.CheckState.Checked;
            ckbInvert.Location = new System.Drawing.Point(25, 61);
            ckbInvert.Name = "ckbInvert";
            ckbInvert.Size = new System.Drawing.Size(56, 19);
            ckbInvert.TabIndex = 35;
            ckbInvert.Text = "Invert";
            toolTip1.SetToolTip(ckbInvert, "When checked low voltage (button to ground) causes 65535 public data");
            ckbInvert.UseVisualStyleBackColor = true;
            // 
            // sbsiDebouncePeriod
            // 
            sbsiDebouncePeriod.Location = new System.Drawing.Point(95, 19);
            sbsiDebouncePeriod.Maximum = 65535;
            sbsiDebouncePeriod.Minimum = 0;
            sbsiDebouncePeriod.Name = "sbsiDebouncePeriod";
            sbsiDebouncePeriod.Size = new System.Drawing.Size(290, 76);
            sbsiDebouncePeriod.TabIndex = 34;
            sbsiDebouncePeriod.Text = "Debounce Period (mS)";
            sbsiDebouncePeriod.TextBoxHint = "";
            sbsiDebouncePeriod.value = (ushort)20;
            // 
            // bGenCode
            // 
            bGenCode.BackColor = System.Drawing.Color.MediumPurple;
            bGenCode.Location = new System.Drawing.Point(402, 77);
            bGenCode.Name = "bGenCode";
            bGenCode.Size = new System.Drawing.Size(45, 47);
            bGenCode.TabIndex = 32;
            bGenCode.Text = "Gen Code";
            toolTip1.SetToolTip(bGenCode, "Generate Debounced Input Arduino Initialization code");
            bGenCode.UseVisualStyleBackColor = false;
            bGenCode.Click += bGenCode_Click;
            // 
            // ckbPullUp
            // 
            ckbPullUp.AutoSize = true;
            ckbPullUp.Checked = true;
            ckbPullUp.CheckState = System.Windows.Forms.CheckState.Checked;
            ckbPullUp.Location = new System.Drawing.Point(25, 36);
            ckbPullUp.Name = "ckbPullUp";
            ckbPullUp.Size = new System.Drawing.Size(64, 19);
            ckbPullUp.TabIndex = 13;
            ckbPullUp.Text = "Pull Up";
            toolTip1.SetToolTip(ckbPullUp, "Enable Serial Wombat Chip's internal pull up resistor");
            ckbPullUp.UseVisualStyleBackColor = true;
            // 
            // lFrequency
            // 
            lFrequency.AutoSize = true;
            lFrequency.Location = new System.Drawing.Point(211, 173);
            lFrequency.Name = "lFrequency";
            lFrequency.Size = new System.Drawing.Size(0, 15);
            lFrequency.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(213, 423);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(67, 15);
            label2.TabIndex = 5;
            label2.Text = "Transitions:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(27, 452);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(79, 15);
            label3.TabIndex = 5;
            label3.Text = "Double Clicks";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(27, 422);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(105, 15);
            label1.TabIndex = 5;
            label1.Text = "Time Pressed (mS)";
            // 
            // ckbAutosample
            // 
            ckbAutosample.AutoSize = true;
            ckbAutosample.Location = new System.Drawing.Point(305, 101);
            ckbAutosample.Name = "ckbAutosample";
            ckbAutosample.Size = new System.Drawing.Size(91, 19);
            ckbAutosample.TabIndex = 2;
            ckbAutosample.Text = "AutoSample";
            toolTip1.SetToolTip(ckbAutosample, "Continuously read the Pin's public data and graph (asynchronous)");
            ckbAutosample.UseVisualStyleBackColor = true;
            ckbAutosample.CheckedChanged += ckbAutosample_CheckedChanged;
            // 
            // bSample
            // 
            bSample.Location = new System.Drawing.Point(224, 101);
            bSample.Name = "bSample";
            bSample.Size = new System.Drawing.Size(75, 23);
            bSample.TabIndex = 1;
            bSample.Text = "Sample";
            toolTip1.SetToolTip(bSample, "Read the pin's public data and graph");
            bSample.UseVisualStyleBackColor = true;
            bSample.Click += bSample_Click;
            // 
            // bConfigure
            // 
            bConfigure.Location = new System.Drawing.Point(25, 101);
            bConfigure.Name = "bConfigure";
            bConfigure.Size = new System.Drawing.Size(75, 23);
            bConfigure.TabIndex = 0;
            bConfigure.Text = "Configure";
            toolTip1.SetToolTip(bConfigure, "Set pin mode, Send Pull up, Invert, and debounce time to Serial Wombat Chip");
            bConfigure.UseVisualStyleBackColor = true;
            bConfigure.Click += bConfigure_Click;
            // 
            // DebouncedInputControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(groupBox1);
            Name = "DebouncedInputControl";
            Size = new System.Drawing.Size(466, 509);
            Load += DebouncedInputControl_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            gbSW18AB.ResumeLayout(false);
            gbSW18AB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button bGenCode;
        private System.Windows.Forms.CheckBox ckbPullUp;
        private System.Windows.Forms.Label lFrequency;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox ckbAutosample;
        private System.Windows.Forms.Button bSample;
        private System.Windows.Forms.Button bConfigure;
        private System.Windows.Forms.CheckBox ckbInvert;
        private SixteenBitSliderInput sbsiDebouncePeriod;
        private System.Windows.Forms.Label lTimePressed;
        private System.Windows.Forms.Label lTransitions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button bOpenPublicDataViewer;
        private System.Windows.Forms.Label lDoubleClicks;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbSW18AB;
        private SixteenBitSliderInput sbsiDoubleClickTime;
        private System.Windows.Forms.CheckBox ckbToggleSimulation;
        private SixteenBitSliderInput sbsiPinValueOutput;
        private System.Windows.Forms.Label label4;
        private SerialWombatPinDropdown swpdTargetPin;
        private SixteenBitSliderInput sbsiDoubleClickValue;
    }
}
