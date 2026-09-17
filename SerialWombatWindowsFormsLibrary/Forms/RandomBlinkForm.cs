using SerialWombat;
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

namespace SerialWombatWindowsFormsLibrary.Forms
{
    public partial class RandomBlinkForm : Form
    {
        public SerialWombatRandomBlink rb;
        public byte Pin = 0;
        public SerialWombatChip serialWombatChip;
        public SerialWombatAbstractScaledOutput scaledOutput;
        public ScaledOutputControl scaledOutputControl;
        public RandomBlinkForm(SerialWombatChip serialWombatChip, byte pin)
        {
            InitializeComponent();
            Pin = pin;
            this.serialWombatChip = serialWombatChip;

            Text = $"Random Blink on pin {pin} {serialWombatChip.description}";
            randomBlinkControl1.begin(serialWombatChip, pin);


            if (serialWombatChip.isSW18() || serialWombatChip.isSW08B())
            {

                this.AutoSize = true;
                scaledOutput = new SerialWombatAbstractScaledOutput(serialWombatChip);
                scaledOutput.begin(pin, SerialWombatPinModes.PIN_MODE_RANDOM_BLINK);
                scaledOutputControl = new ScaledOutputControl(scaledOutput);
                scaledOutputControl.Left = randomBlinkControl1.Right + 10;
                this.Controls.Add(scaledOutputControl);
                ckbOutputScalingVisible.Visible = true;
                ckbOutputScalingVisible.Checked = true;
                scaledOutputControl.Name = $"Pin{Pin}RandomBlink";
                this.Refresh();
            }

        }

        private void bRename_Click(object sender, EventArgs e)
        {
            SingleLineTextEntryForm sltef = new SingleLineTextEntryForm("Name Form", "Add a name for this form:");
            sltef.ShowDialog();
            if (sltef.Success)
            {
                this.Text = $"{sltef.outputString} RandomBlink on pin {Pin}";
                randomBlinkControl1.Name = sltef.outputString;
                if (scaledOutputControl != null)
                {
                    scaledOutputControl.PinName = sltef.outputString;
                }
            }
        }

        private void ckbOutputScalingVisible_CheckedChanged(object sender, EventArgs e)
        {
            scaledOutputControl.Visible = ckbOutputScalingVisible.Checked;
            this.Refresh();
        }
    }
}
