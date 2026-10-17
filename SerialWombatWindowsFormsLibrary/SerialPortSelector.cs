using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Text;
using System.Windows.Forms;
using SerialWombat;

namespace SerialWombatWindowsFormsLibrary
{
    public partial class SerialPortSelector : Form
    {
        public SerialPortSelector()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
        }
        public string SelectedPort = null;
        public bool noAddressing = false;
        public string I2CAddress = "Default";
        public SerialWombatClassLibrary.SerialPortChipType SelectedPortType = SerialWombatClassLibrary.SerialPortChipType.GENERIC;
        private void SerialPortSelector_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(SerialPortList.GetPorts().Cast<object>().ToArray());
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_SAMD21);
            closeProcessing();




        }

        private void closeProcessing()
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
            }
            else
            {
                MessageBox.Show("Please select a port.");
                return;
            }
            if (!ckbNoAddressing.Checked)

            {
                if (cbI2CAddress.SelectedIndex > 0)
                {
                    I2CAddress = (string)cbI2CAddress.SelectedItem;
                }
                else
                {

                    MessageBox.Show("Please select an I2C address or check the 'No Addressing' box for Serial Wombat 18AB in UART mode.");
                    return;

                }
            }
            this.Close();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            SelectedPort = null;
            this.Close();
        }


        private void button3_Click(object sender, EventArgs e)
        {
           
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_ESP32);
            closeProcessing();
        }

        private void button4_Click(object sender, EventArgs e)
        {
          
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.GENERIC);
            closeProcessing();
           
        }

        private void ckbNoAddressing_CheckedChanged(object sender, EventArgs e)
        {
            cbI2CAddress.Enabled = !ckbNoAddressing.Checked;
            noAddressing = ckbNoAddressing.Checked;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open the URL in the system's default web browser
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://github.com/BroadwellConsultingInc/SerialWombatPython/tree/main/interfaces/circuitpython/USBToI2CBridge",
                UseShellExecute = true // Required in .NET Core / .NET 5+
            });
        }
    }

}
