namespace SerialWombatWindowsFormsLibrary.Forms
{
    partial class SPIForm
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
            spiControl1 = new SerialWombatWindowsFormsLibrary.Controls.SPIControl();
            bRename = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // spiControl1
            // 
            spiControl1.AutoSize = true;
            spiControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            spiControl1.Location = new System.Drawing.Point(12, 12);
            spiControl1.Name = "spiControl1";
            spiControl1.Size = new System.Drawing.Size(351, 332);
            spiControl1.TabIndex = 0;
            // 
            // bRename
            // 
            bRename.Location = new System.Drawing.Point(23, 361);
            bRename.Name = "bRename";
            bRename.Size = new System.Drawing.Size(75, 23);
            bRename.TabIndex = 2;
            bRename.Text = "Rename";
            bRename.UseVisualStyleBackColor = true;
            bRename.Click += bRename_Click;
            // 
            // SPIForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(364, 396);
            Controls.Add(bRename);
            Controls.Add(spiControl1);
            Name = "SPIForm";
            Text = "SPIForm";
            Load += SPIForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.SPIControl spiControl1;
        private System.Windows.Forms.Button bRename;
    }
}