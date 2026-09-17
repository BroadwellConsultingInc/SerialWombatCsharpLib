using SerialWombat;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SerialWombatWindowsFormsLibrary.Controls
{
    public partial class IRTxControl : UserControl
    {
        public SerialWombatIRTx irTx;
        public SerialWombatChip SerialWombatChip;
        public byte Pin;

        public IRTxControl()
        {
            InitializeComponent();
        }
        public void begin(SerialWombatChip serialWombatChip, byte pin)
        {
            SerialWombatChip = serialWombatChip;
            Pin = pin;
            groupBox1.Text = $"IR Tx on pin {pin} (Clock)";
            this.Name = $"Pin{pin}IRTx";
            button1.Enabled = SerialWombatChip.isSW08B();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (SerialWombatChip.isSW08B())
            {
                irTx.enableSW8b38KHzWP6();
            }
            else
            {
                MessageBox.Show("38kHz carrier can only be enabled on the Serial Wombat 8B chip.  Use the frequency output function on the SW18AB to generate a carrier.");
            }
        }

        private void bConfigure_Click(object sender, EventArgs e)
        {
            irTx = new SerialWombatIRTx(SerialWombatChip);
            int result  = irTx.begin(Pin, 0);
            if (result < 0)
            {
                MessageBox.Show($"Error configuring pin {Pin} as IR Tx.  {SerialWombatChip.getErrorString(result)}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            irTx.SendMessage((byte)nudData0.Value, (byte)nudRepeat0.Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            irTx.SendMessage((byte)nudData1.Value, (byte)nudRepeat1.Value);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            irTx.SendMessage((byte)nudData2.Value, (byte)nudRepeat2.Value);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            irTx.SendMessage((byte)nudData3.Value, (byte)nudRepeat3.Value);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            irTx.SendMessage((byte)nudData4.Value, (byte)nudRepeat4.Value);
        }
    }
}
