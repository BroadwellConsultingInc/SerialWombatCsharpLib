namespace SerialWombatWindowsFormsLibrary
{
    partial class DebounceForm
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
            bRename = new System.Windows.Forms.Button();
            debouncedInputControl1 = new SerialWombatWindowsFormsLibrary.Controls.DebouncedInputControl();
            ckbShowInputProcessing = new System.Windows.Forms.CheckBox();
            SuspendLayout();
            // 
            // bRename
            // 
            bRename.Location = new System.Drawing.Point(176, 403);
            bRename.Name = "bRename";
            bRename.Size = new System.Drawing.Size(75, 23);
            bRename.TabIndex = 1;
            bRename.Text = "Rename";
            bRename.UseVisualStyleBackColor = true;
            bRename.Click += bRename_Click;
            // 
            // debouncedInputControl1
            // 
            debouncedInputControl1.AutoSize = true;
            debouncedInputControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            debouncedInputControl1.Location = new System.Drawing.Point(12, 3);
            debouncedInputControl1.Name = "debouncedInputControl1";
            debouncedInputControl1.Size = new System.Drawing.Size(466, 261);
            debouncedInputControl1.TabIndex = 2;
            debouncedInputControl1.Load += debouncedInputControl1_Load;
            // 
            // ckbShowInputProcessing
            // 
            ckbShowInputProcessing.AutoSize = true;
            ckbShowInputProcessing.Checked = true;
            ckbShowInputProcessing.CheckState = System.Windows.Forms.CheckState.Checked;
            ckbShowInputProcessing.Location = new System.Drawing.Point(18, 403);
            ckbShowInputProcessing.Name = "ckbShowInputProcessing";
            ckbShowInputProcessing.Size = new System.Drawing.Size(146, 19);
            ckbShowInputProcessing.TabIndex = 3;
            ckbShowInputProcessing.Text = "Show Input Processing";
            ckbShowInputProcessing.UseVisualStyleBackColor = true;
            ckbShowInputProcessing.CheckedChanged += ckbShowInputProcessing_CheckedChanged;
            // 
            // DebounceForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(625, 438);
            Controls.Add(ckbShowInputProcessing);
            Controls.Add(debouncedInputControl1);
            Controls.Add(bRename);
            Name = "DebounceForm";
            Text = "DebounceForm";
            FormClosing += DebounceForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bRename;
        private Controls.DebouncedInputControl debouncedInputControl1;
        private System.Windows.Forms.CheckBox ckbShowInputProcessing;
    }
}