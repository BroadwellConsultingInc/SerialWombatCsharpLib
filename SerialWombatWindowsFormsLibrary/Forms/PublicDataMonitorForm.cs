using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using SerialWombat;
using ScottPlot;
using System.Windows.Forms;

namespace SerialWombatWindowsFormsLibrary
{
    public partial class PublicDataMonitorForm : Form
    {
        public byte Pin = 0;
        public SerialWombatChip SerialWombatChip;
        public List<SerialWombatDataSources> monitoredSources = new List<SerialWombatDataSources>();


        public PublicDataMonitorForm(SerialWombatChip serialWombatChip, byte pin, bool startMonitoring = false)
        {
            InitializeComponent();
            SerialWombatChip = serialWombatChip;
            Pin = pin;
            publicDataMonitorControl1.begin(serialWombatChip, pin, startMonitoring);
            Text = serialWombatChip.description;


        }









        private void AnalogInputForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            publicDataMonitorControl1.end();
        }

        private void PublicDataMonitorForm_Resize(object sender, EventArgs e)
        {

        }

        private void publicDataMonitorControl1_Load(object sender, EventArgs e)
        {

        }

        private void PublicDataMonitorForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            publicDataMonitorControl1.end();
        }
    }
}
