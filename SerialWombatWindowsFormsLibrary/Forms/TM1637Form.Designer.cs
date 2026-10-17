namespace SerialWombatWindowsFormsLibrary
{
    partial class TM1637Form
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
            tM1637Control1 = new TM1637Control();
            ckbOutputScalingVisible = new System.Windows.Forms.CheckBox();
            SuspendLayout();
            // 
            // tM1637Control1
            // 
            tM1637Control1.AutoSize = true;
            tM1637Control1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tM1637Control1.Location = new System.Drawing.Point(12, 12);
            tM1637Control1.Name = "tM1637Control1";
            tM1637Control1.Size = new System.Drawing.Size(461, 636);
            tM1637Control1.TabIndex = 0;
            tM1637Control1.Load += tM1637Control1_Load;
            // 
            // ckbOutputScalingVisible
            // 
            ckbOutputScalingVisible.AutoSize = true;
            ckbOutputScalingVisible.Checked = true;
            ckbOutputScalingVisible.CheckState = System.Windows.Forms.CheckState.Checked;
            ckbOutputScalingVisible.Location = new System.Drawing.Point(266, 614);
            ckbOutputScalingVisible.Name = "ckbOutputScalingVisible";
            ckbOutputScalingVisible.Size = new System.Drawing.Size(182, 19);
            ckbOutputScalingVisible.TabIndex = 6;
            ckbOutputScalingVisible.Text = "Show Output Scaling Options";
            ckbOutputScalingVisible.UseVisualStyleBackColor = true;
            ckbOutputScalingVisible.Visible = false;
            // 
            // TM1637Form
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(800, 662);
            Controls.Add(ckbOutputScalingVisible);
            Controls.Add(tM1637Control1);
            Name = "TM1637Form";
            Text = "TM1637Form";
            Load += TM1637Form_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private TM1637Control tM1637Control1;
        private System.Windows.Forms.CheckBox ckbOutputScalingVisible;
    }
}