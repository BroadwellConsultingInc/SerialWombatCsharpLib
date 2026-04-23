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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace SerialWombatWindowsFormsLibrary.Controls
{
    public partial class SPIControl : UserControl
    {
        public SerialWombatSPI spi;
        public SerialWombatChip SerialWombatChip;
        public byte Pin;
        public SPIControl()
        {
            InitializeComponent();
        }

        public void begin(SerialWombatChip serialWombatChip, byte pin)
        {
            SerialWombatChip = serialWombatChip;
            Pin = pin;
            groupBox1.Text = $"SPI on pin {pin} (Clock)";
            this.Name = $"Pin{pin}SPI";
            swpdMOSI.begin(serialWombatChip);
            swpdMISO.begin(serialWombatChip);   
            swpdChipSelect.begin(serialWombatChip);
        }

        private void bConfigure_Click(object sender, EventArgs e)
        {
            spi = new SerialWombatSPI(SerialWombatChip);
            byte SPIMode = 0;
            if (rbSPIMode0.Checked) SPIMode = 0;
            else if (rbSPIMode1.Checked) SPIMode = 1;
            else if (rbSPIMode3.Checked) SPIMode = 3;
            Int16 result = spi.begin(Pin, SPIMode, swpdMOSI.Pin, swpdMISO.Pin, swpdChipSelect.Pin);
            if (result < 0)
            {
                               MessageBox.Show($"Error configuring SPI: {SerialWombatChip.getErrorString(result)}");
            }
        }

        private void bTransfer_Click(object sender, EventArgs e)
        {
            byte[] data;
            tbMISO.Text = "Parse Error";
            if (!SerialWombatPacket.ParseStringToByteArray(tbMOSI.Text,out data))
            {
                tbMISO.Text = "";
                spi.transfer(data, data.Count(),ckbCSLow.Checked);
                if (swpdMISO.Pin != 255)
                {

                    for (int i = 0; i < data.Count(); i++)
                    {
                        tbMISO.Text += $"0x{data[i]:X2} ";
                    }
                }
                else
                {
                                       tbMISO.Text = "No MISO Pin";
                }
            }
        }
    }
}
