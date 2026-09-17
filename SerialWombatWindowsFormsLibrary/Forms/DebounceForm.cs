using SerialWombat;
using SerialWombatWindowsFormsLibrary.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;


namespace SerialWombatWindowsFormsLibrary
{
    public partial class DebounceForm : Form
    {
        public SerialWombatDebouncedInput DebouncedInput;

        ProcessedInputControl ProcessedInputControl;
        SerialWombatChip _serialWombatChip;
        byte _pin;
        UInt16 LastTransitions = 0;
        UInt16 LastStableTime = 0;
        SerialWombatPinStates LastState = SerialWombatPinStates.SW_INPUT;

        private delegate void SafeCallDelegate();
        public DebounceForm(SerialWombatChip serialWombat, byte pin)
        {
            InitializeComponent();
            _serialWombatChip = serialWombat;
            _pin = pin;
            Text = $"Debounce on pin {pin} {serialWombat.description}";
            debouncedInputControl1.begin(serialWombat, _pin);

            if (_serialWombatChip.isSW08() || _serialWombatChip.isSW18())
            {
                SerialWombatAbstractProcessedInput processedInput = new SerialWombatAbstractProcessedInput(_serialWombatChip);
                processedInput.begin(pin, SerialWombatPinModes.PIN_MODE_DEBOUNCED_INPUT);
                ProcessedInputControl = new ProcessedInputControl(processedInput);
                ProcessedInputControl.Left = debouncedInputControl1.Right + 10;
                this.AutoSize = true;
                this.Controls.Add(ProcessedInputControl);
                this.Refresh();

            }
        }


        private void DebounceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            debouncedInputControl1.end();
        }

        private void bRename_Click(object sender, EventArgs e)
        {
            SingleLineTextEntryForm sltef = new SingleLineTextEntryForm("Name Form", "Add a name for this form:");
            sltef.ShowDialog();
            if (sltef.Success)
            {
                debouncedInputControl1.Name = sltef.outputString;
                this.Text = $"{sltef.outputString} Debounced Input on pin {debouncedInputControl1.debouncedInput.pin}";
                if (ProcessedInputControl != null)
                {
                    ProcessedInputControl.Name = sltef.outputString;
                }
            }
        }

        private void debouncedInputControl1_Load(object sender, EventArgs e)
        {

        }

        private void ckbShowInputProcessing_CheckedChanged(object sender, EventArgs e)
        {
            ProcessedInputControl.Visible = ckbShowInputProcessing.Checked;
        }
    }
}
