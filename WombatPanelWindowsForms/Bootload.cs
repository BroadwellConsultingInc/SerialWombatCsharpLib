using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SerialWombat;
using SerialWombatSW18ABBootloader;
using SerialWombatSW08BBootloader;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WombatPanelWindowsForms
{
    public partial class Bootload : Form
    {
        SerialWombatSW18ABBootloaderClient bl18 = null;
        SerialWombatSW08BBootloaderClient bl08B = null;
        SerialWombatSW08CBootloaderClient bl08C = null;
        private delegate void SafeCallDelegate();

        public bool alreadyInBoot = false;
        public Bootload(string filename, SerialWombatChip serialWombatChip, bool resetBeforeLoading = true)
        {
            InitializeComponent();
            Text = $"Bootload {filename}";

            if (serialWombatChip.isSW18())
            {
                bl18 = new SerialWombatSW18ABBootloaderClient(serialWombatChip);
                bl18.bootload(filename, resetBeforeLoading);
            }
            else if (serialWombatChip.isSW08B())

            {
                bl08B = new SerialWombatSW08BBootloaderClient(serialWombatChip);
                bl08B.bootload(filename, resetBeforeLoading);
            }
            else if (serialWombatChip.isSW08C())

            {
                bl08C = new SerialWombatSW08CBootloaderClient(serialWombatChip);
                bl08C.bootload(filename, resetBeforeLoading);
            }

        }

        public Bootload(StreamReader reader, SerialWombatChip serialWombatChip, bool resetBeforeLoading = true)
        {
            InitializeComponent();
            Text = $"Bootload latest";
            if (serialWombatChip.isSW18())
            {
                bl18 = new SerialWombatSW18ABBootloaderClient(serialWombatChip);
                bl18.bootload(reader, resetBeforeLoading);
            }
            else if (serialWombatChip.isSW08B())
            {
                bl08B = new SerialWombatSW08BBootloaderClient(serialWombatChip);
                bl08B.bootload(reader, resetBeforeLoading);
            }
            else if (serialWombatChip.isSW08C())
            {
                bl08C = new SerialWombatSW08CBootloaderClient(serialWombatChip);
                bl08C.bootload(reader, resetBeforeLoading);
            }


        }
        private String status = "";
        double pctDone = 0;

        void updateThread()
        {
            if (bl18 != null)
            {
                while (bl18.Bootloading)
                {
                    status = bl18.Status;
                    pctDone = bl18.PercentDone;

                    statusUpdate();
                    progressUpdate();
                    Thread.Sleep(200);
                }
                Thread.Sleep(200);
                pctDone = bl18.PercentDone;
                status = bl18.Status;
                statusUpdate();
                progressUpdate();
            }
            else if (bl08B != null)
            {
                while (bl08B.Bootloading)
                {
                    status = bl08B.Status;
                    pctDone = bl08B.PercentDone;

                    statusUpdate();
                    progressUpdate();
                    Thread.Sleep(200);
                }
                Thread.Sleep(200);
                pctDone = bl08B.PercentDone;
                status = bl08B.Status;
                statusUpdate();
                progressUpdate();
            }
            else if (bl08C != null)
            {
                while (bl08C.Bootloading)
                {
                    status = bl08C.Status;
                    pctDone = bl08C.PercentDone;

                    statusUpdate();
                    progressUpdate();
                    Thread.Sleep(200);
                }
                Thread.Sleep(200);
                pctDone = bl08C.PercentDone;
                status = bl08C.Status;
                statusUpdate();
                progressUpdate();
            }
        }

        void statusUpdate()
        {
            try
            {
                if (lStatus.InvokeRequired)
                {
                    var d = new SafeCallDelegate(statusUpdate);
                    lStatus.Invoke(d, new object[] { });
                    return;
                }
                else
                {
                    lStatus.Text = status;
                }
            }
            catch
            {

            }
        }

        void progressUpdate()
        {
            if (progressBar1.InvokeRequired)
            {
                var d = new SafeCallDelegate(progressUpdate);
                progressBar1.Invoke(d, new object[] { });
                return;
            }
            else
            {
               
                int pctDonei = (int)(pctDone * 10000);
                if (pctDonei > progressBar1.Maximum)
                {
                    pctDonei = progressBar1.Maximum;
                }
                if (pctDonei < progressBar1.Minimum)
                {
                    pctDonei = progressBar1.Minimum;
                }
                progressBar1.Value = pctDonei;
            }
        }

        private void Bootload_Load(object sender, EventArgs e)
        {
            Thread t = new Thread(updateThread);
            t.Start();
        }
    }
}
