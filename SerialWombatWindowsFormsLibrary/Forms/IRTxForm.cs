using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SerialWombat;
using SerialWombatClassLibrary;

namespace SerialWombatWindowsFormsLibrary.Forms
{
    public partial class IRTxForm : Form
    {
        public IRTxForm()
        {
            InitializeComponent();
        }

        public IRTxForm(SerialWombatChip serialWombatChip, byte pin)
        {
            InitializeComponent();
            SerialWombatChip SerialWombatChip = serialWombatChip;
            Text = $"Pin {pin} IR TX {serialWombatChip.description}";
            irTxControl1.begin(SerialWombatChip, pin);
            irTxControl1.Name = $"Pin{pin}_IRTx";
        }

        private void bRename_Click(object sender, EventArgs e)
        {
            SingleLineTextEntryForm sltef = new SingleLineTextEntryForm("Name Form", "Add a name for this form:");
            sltef.ShowDialog();
            if (sltef.Success)
            {
                this.Text = $"{sltef.outputString} IR Tx on pin {irTxControl1.Pin}";
                irTxControl1.Name = sltef.outputString;

            }
        }
    }
}
