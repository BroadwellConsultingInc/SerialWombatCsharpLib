using SerialWombat;
namespace SerialWombatWindowsFormsLibrary.Controls
{
    partial class HSCounterControl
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
            sbsiFramesBetweenUpdates = new SixteenBitSliderInput();
            sbsiPublicDataDivisor = new SixteenBitSliderInput();
            enumDropdown1 = new EnumDropdown();
            bConfigure = new System.Windows.Forms.Button();
            bSample = new System.Windows.Forms.Button();
            ckbAutosample = new System.Windows.Forms.CheckBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            bGenCode = new System.Windows.Forms.Button();
            lFreq = new System.Windows.Forms.Label();
            lCounts = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            bOpenPublicDataViewer = new System.Windows.Forms.Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // sbsiFramesBetweenUpdates
            // 
            sbsiFramesBetweenUpdates.Location = new System.Drawing.Point(6, 101);
            sbsiFramesBetweenUpdates.Maximum = 65535;
            sbsiFramesBetweenUpdates.Minimum = 0;
            sbsiFramesBetweenUpdates.Name = "sbsiFramesBetweenUpdates";
            sbsiFramesBetweenUpdates.Size = new System.Drawing.Size(328, 76);
            sbsiFramesBetweenUpdates.TabIndex = 3;
            sbsiFramesBetweenUpdates.Text = "Frames Between Updates";
            sbsiFramesBetweenUpdates.TextBoxHint = "";
            sbsiFramesBetweenUpdates.value = (ushort)100;
            // 
            // sbsiPublicDataDivisor
            // 
            sbsiPublicDataDivisor.Location = new System.Drawing.Point(6, 183);
            sbsiPublicDataDivisor.Maximum = 65535;
            sbsiPublicDataDivisor.Minimum = 0;
            sbsiPublicDataDivisor.Name = "sbsiPublicDataDivisor";
            sbsiPublicDataDivisor.Size = new System.Drawing.Size(328, 76);
            sbsiPublicDataDivisor.TabIndex = 4;
            sbsiPublicDataDivisor.Text = "Public Data Divisor";
            sbsiPublicDataDivisor.TextBoxHint = "";
            sbsiPublicDataDivisor.value = (ushort)100;
            // 
            // enumDropdown1
            // 
            enumDropdown1.DropDownToolTip = "";
            enumDropdown1.dropdowntype = "SerialWombat.SerialWombatHSCounterPublicData";
            enumDropdown1.Location = new System.Drawing.Point(6, 265);
            enumDropdown1.Name = "enumDropdown1";
            enumDropdown1.Size = new System.Drawing.Size(274, 35);
            enumDropdown1.TabIndex = 5;
            enumDropdown1.Value = -1;
            // 
            // bConfigure
            // 
            bConfigure.Location = new System.Drawing.Point(6, 22);
            bConfigure.Name = "bConfigure";
            bConfigure.Size = new System.Drawing.Size(75, 23);
            bConfigure.TabIndex = 0;
            bConfigure.Text = "Configure";
            bConfigure.UseVisualStyleBackColor = true;
            bConfigure.Click += bConfigure_Click_1;
            // 
            // bSample
            // 
            bSample.Location = new System.Drawing.Point(125, 22);
            bSample.Name = "bSample";
            bSample.Size = new System.Drawing.Size(75, 23);
            bSample.TabIndex = 1;
            bSample.Text = "Sample";
            bSample.UseVisualStyleBackColor = true;
            bSample.Click += bSample_Click;
            // 
            // ckbAutosample
            // 
            ckbAutosample.AutoSize = true;
            ckbAutosample.Location = new System.Drawing.Point(241, 28);
            ckbAutosample.Name = "ckbAutosample";
            ckbAutosample.Size = new System.Drawing.Size(90, 19);
            ckbAutosample.TabIndex = 2;
            ckbAutosample.Text = "Autosample";
            ckbAutosample.UseVisualStyleBackColor = true;
            ckbAutosample.CheckedChanged += ckbAutosample_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.AutoSize = true;
            groupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            groupBox1.Controls.Add(bOpenPublicDataViewer);
            groupBox1.Controls.Add(bGenCode);
            groupBox1.Controls.Add(lFreq);
            groupBox1.Controls.Add(lCounts);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(bConfigure);
            groupBox1.Controls.Add(sbsiFramesBetweenUpdates);
            groupBox1.Controls.Add(ckbAutosample);
            groupBox1.Controls.Add(sbsiPublicDataDivisor);
            groupBox1.Controls.Add(bSample);
            groupBox1.Controls.Add(enumDropdown1);
            groupBox1.Location = new System.Drawing.Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(391, 351);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // bGenCode
            // 
            bGenCode.BackColor = System.Drawing.Color.MediumPurple;
            bGenCode.Location = new System.Drawing.Point(340, 265);
            bGenCode.Name = "bGenCode";
            bGenCode.Size = new System.Drawing.Size(45, 47);
            bGenCode.TabIndex = 31;
            bGenCode.TabStop = false;
            bGenCode.Text = "Gen Code";
            bGenCode.UseVisualStyleBackColor = false;
            bGenCode.Click += bGenCode_Click;
            // 
            // lFreq
            // 
            lFreq.AutoSize = true;
            lFreq.Location = new System.Drawing.Point(286, 83);
            lFreq.Name = "lFreq";
            lFreq.Size = new System.Drawing.Size(13, 15);
            lFreq.TabIndex = 8;
            lFreq.Text = "0";
            // 
            // lCounts
            // 
            lCounts.AutoSize = true;
            lCounts.Location = new System.Drawing.Point(78, 75);
            lCounts.Name = "lCounts";
            lCounts.Size = new System.Drawing.Size(13, 15);
            lCounts.TabIndex = 8;
            lCounts.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(232, 82);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(30, 15);
            label2.TabIndex = 7;
            label2.Text = "Freq";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(24, 75);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(48, 15);
            label1.TabIndex = 7;
            label1.Text = "Counts:";
            // 
            // bOpenPublicDataViewer
            // 
            bOpenPublicDataViewer.Location = new System.Drawing.Point(6, 306);
            bOpenPublicDataViewer.Name = "bOpenPublicDataViewer";
            bOpenPublicDataViewer.Size = new System.Drawing.Size(197, 23);
            bOpenPublicDataViewer.TabIndex = 41;
            bOpenPublicDataViewer.Text = "Open Public Data Viewer";
            bOpenPublicDataViewer.UseVisualStyleBackColor = true;
            bOpenPublicDataViewer.Click += bOpenPublicDataViewer_Click;
            // 
            // HSCounterControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(groupBox1);
            Name = "HSCounterControl";
            Size = new System.Drawing.Size(394, 354);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private SixteenBitSliderInput sbsiFramesBetweenUpdates;
        private SixteenBitSliderInput sbsiPublicDataDivisor;
        private EnumDropdown enumDropdown1;
        private System.Windows.Forms.Button bConfigure;
        private System.Windows.Forms.Button bSample;
        private System.Windows.Forms.CheckBox ckbAutosample;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lFreq;
        private System.Windows.Forms.Label lCounts;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bGenCode;
        private System.Windows.Forms.Button bOpenPublicDataViewer;
    }
}
