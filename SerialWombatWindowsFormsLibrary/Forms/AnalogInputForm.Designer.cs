namespace SerialWombatWindowsFormsLibrary
{
    partial class AnalogInputForm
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
            label6 = new System.Windows.Forms.Label();
            analogInputControl1 = new AnalogInputControl();
            bRename = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // label6
            // 
            label6.Location = new System.Drawing.Point(19, 488);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(494, 34);
            label6.TabIndex = 1;
            label6.Text = "Real time chart created with Scott Hardin's excellent  ScottPlot Library (https://swharden.com/scottplot/)";
            label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // analogInputControl1
            // 
            analogInputControl1.AutoSize = true;
            analogInputControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            analogInputControl1.Location = new System.Drawing.Point(12, 12);
            analogInputControl1.Name = "analogInputControl1";
            analogInputControl1.Size = new System.Drawing.Size(533, 287);
            analogInputControl1.TabIndex = 2;
            // 
            // bRename
            // 
            bRename.Location = new System.Drawing.Point(12, 535);
            bRename.Name = "bRename";
            bRename.Size = new System.Drawing.Size(75, 23);
            bRename.TabIndex = 3;
            bRename.Text = "Rename";
            bRename.UseVisualStyleBackColor = true;
            bRename.Click += bRename_Click;
            // 
            // AnalogInputForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(568, 570);
            Controls.Add(bRename);
            Controls.Add(analogInputControl1);
            Controls.Add(label6);
            Name = "AnalogInputForm";
            Text = "AnalogInputForm";
            FormClosing += AnalogInputForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label6;
        private AnalogInputControl analogInputControl1;
        private System.Windows.Forms.Button bRename;
    }
}