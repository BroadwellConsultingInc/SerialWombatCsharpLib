using SerialWombat;
using SerialWombatWindowsFormsLibrary;
using SerialWombatWindowsFormsLibrary.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SerialWombatWindowsFormsLibrary
{
    public partial class TM1637Form : Form
    {
        SerialWombatChip SerialWombatChip;
        byte Pin;
        CodeGenerationDelegate CodeGenerationDelegate;
        public SerialWombatAbstractScaledOutput scaledOutput;
        public ScaledOutputControl scaledOutputControl;

        public TM1637Form(SerialWombatChip serialWombatChip, byte pin, CodeGenerationDelegate codeGenerationDelegate = null)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            this.SerialWombatChip = serialWombatChip;
            this.Pin = pin;
            this.Text = $"Pin {pin} TM1637 {serialWombatChip.description}";
            CodeGenerationDelegate = codeGenerationDelegate;
            tM1637Control1.CodeGeneration += TM1637Control1_CodeGeneration;

            if (serialWombatChip.isSW08() || serialWombatChip.isSW18())
            {

                this.AutoSize = true;
                scaledOutput = new SerialWombatAbstractScaledOutput(serialWombatChip);
                scaledOutput.begin(pin, SerialWombatPinModes.PIN_MODE_TM1637);
                scaledOutputControl = new ScaledOutputControl(scaledOutput);
                scaledOutputControl.Left = tM1637Control1.Right + 10;
                this.Controls.Add(scaledOutputControl);
                ckbOutputScalingVisible.Visible = true;
                ckbOutputScalingVisible.Checked = true;
                scaledOutputControl.Name = $"Pin{Pin}TM1637Output";
                this.Refresh();
            }
        }

        private void TM1637Control1_CodeGeneration(object sender, EventArgs e)
        {
            if (CodeGenerationDelegate != null)
            {
                CodeGenerationDelegate((CodeGeneratedEventArgs)e);
            }
        }

        private void TM1637Form_Load(object sender, EventArgs e)
        {
            tM1637Control1.begin(SerialWombatChip, Pin);
        }

        private void tM1637Control1_Load(object sender, EventArgs e)
        {

        }
    }
}
