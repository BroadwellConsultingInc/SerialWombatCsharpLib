namespace SerialWombatWindowsFormsLibrary.Forms
{
    partial class IRTxForm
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
            irTxControl1 = new SerialWombatWindowsFormsLibrary.Controls.IRTxControl();
            bRename = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // irTxControl1
            // 
            irTxControl1.AutoSize = true;
            irTxControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            irTxControl1.Location = new System.Drawing.Point(12, 8);
            irTxControl1.Name = "irTxControl1";
            irTxControl1.Size = new System.Drawing.Size(329, 430);
            irTxControl1.TabIndex = 0;
            // 
            // bRename
            // 
            bRename.Location = new System.Drawing.Point(12, 445);
            bRename.Name = "bRename";
            bRename.Size = new System.Drawing.Size(75, 23);
            bRename.TabIndex = 2;
            bRename.Text = "Rename";
            bRename.UseVisualStyleBackColor = true;
            bRename.Click += bRename_Click;
            // 
            // IRTxForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(358, 480);
            Controls.Add(bRename);
            Controls.Add(irTxControl1);
            Name = "IRTxForm";
            Text = "IRTxForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Controls.IRTxControl irTxControl1;
        private System.Windows.Forms.Button bRename;
    }
}