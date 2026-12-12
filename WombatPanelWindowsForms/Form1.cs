using IntelHex;
using SerialWombat;
using SerialWombatFirmwareUtility;
using SerialWombatSW08BBootloader;
using SerialWombatSW18ABBootloader;
using SerialWombatWindowsFormsLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace WombatPanelWindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Add menu item onClick.  These don't seem to be supported by the designer at this point.
            portOpenTCPMenuItem.Click += PortOpenTCPMenuItem_Click;

            int gbHeight = 0;
            for (int i = 0; i < 5; ++i)
            {

                GroupBox gb = createManualEntryBox(20, 100 + i * gbHeight);
                ManualEntryBoxes.Add(gb);
                this.Controls.Add(gb);
                gbHeight = gb.Height + 2;
            }


        }


        private void TsmiDownloadNewHexFile_Click(object sender, EventArgs e)
        {
            /*TODO
            Bootloader16F15214Uart bl = new Bootloader16F15214Uart();
            OpenFileDialog ofd = new OpenFileDialog();
            
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                WombatPacket wp = new WombatPacket("\"BoOtLoAd\"");
                WombatList[0].Send(wp);
                Thread.Sleep(1000);
                double d;
                string s;
                bl.DownloadHex(ofd.FileName, WombatList[0].Port,out s, out d);

                tbLog.AppendText($"Bootload Result: {Environment.NewLine}{s}{Environment.NewLine}");
                
                }
          */
        }

        private void PortOpenTCPMenuItem_Click(object sender, EventArgs e)
        {
            /*
                 TCPPortSelector tcpps = new TCPPortSelector();
                 tcpps.ShowDialog();
                 if (tcpps.ipAddress != null)
                 {
                     {
                         SerialWombatChip sw = new SerialWombatChip();
                         sw.OpenTCP(tcpps.ipAddress,tcpps.port);
                         //TODO add check to see that there's a wombat there.
                         WombatList.Add(sw);
                         SerialWombat.SendDelegate LogDataDelegate = new SerialWombat.SendDelegate(LogData);
                         sw.SendDelegates.Add(LogDataDelegate);

                     }
                     foreach (GroupBox gb in ManualEntryBoxes)
                     {
                         ComboBox cb = (ComboBox)gb.Controls[1];
                         int previousIndex = cb.SelectedIndex;
                         cb.Items.Clear();
                         foreach (SerialWombatChip sw in WombatList)
                         {
                             cb.Items.Add(sw);
                         }
                         if (WombatList.Count == 1)
                         {
                             cb.SelectedIndex = 0;
                         }
                         else
                         {
                             cb.SelectedIndex = previousIndex;
                         }
                     }

                     graphicPinSelectorForm.SerialWombatChip = WombatList.Last();
                 graphicPinSelectorForm.Model = WombatList.Last().Model;
                 Text = WombatList.Last().Model.ToString() + $" At  {tcpps.ipAddress}:{tcpps.port}";




                 }
            */

        }

        //static public List<SerialWombatChip> ChipList = new List<SerialWombatChip>();
        static public Dictionary<int, SerialWombatChip> ChipDictionary = new Dictionary<int, SerialWombatChip>();
        static SerialWombatChip CurrentSerialWombatChip = null;

        private List<GroupBox> ManualEntryBoxes = new List<GroupBox>();
        private List<string> ManualEntryStrings = new List<string>();
        private Queue<SerialWombatPacket> PacketLogQueue = new Queue<SerialWombatPacket>();
        private bool LoggingPackets = false;
        private bool displayingPackets = true;

        private GroupBox createManualEntryBox(int x, int y)
        {
            GroupBox gb = new GroupBox() { Left = x, Top = y, Width = 700, Height = 50 };
            ComboBox cbString = new ComboBox() { Width = 500 };
            gb.Controls.Add(cbString);  // Must be first

            Button bSend = new Button() { Text = "Send", Left = cbString.Right + 20 };
            bSend.Click += BSend_Click;
            gb.Controls.Add(bSend);

            gb.Height = bSend.Bottom + 5;
            gb.Width = bSend.Right + 5;
            return (gb);

        }

        private void BSend_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            {
                GroupBox gb = (GroupBox)b.Parent;
                ComboBox cbString = (ComboBox)gb.Controls[0];

                SerialWombatPacket wp = new SerialWombatPacket(cbString.Text);
                wp = wp.TypedPacket();
                if (!ManualEntryStrings.Contains(cbString.Text))
                {
                    ManualEntryStrings.Add(cbString.Text);
                }
                var response = CurrentSerialWombatChip.sendPacket(wp);
            }
            foreach (GroupBox gb in ManualEntryBoxes)
            {
                ComboBox cb = (ComboBox)gb.Controls[0];
                int previousIndex = cb.SelectedIndex;
                cb.Items.Clear();
                foreach (string s in ManualEntryStrings)
                {
                    cb.Items.Add(s);
                }
                cb.SelectedIndex = previousIndex;
            }
        }

        private bool readingStoredCommands = false;

        private delegate void SafeCallDelegate(SerialWombatPacket sent, SerialWombatPacket received, byte i2CAddress);
        void LogData(SerialWombatPacket sent, SerialWombatPacket received, byte i2CAddress = 0)
        {
            // Flash reads for the stored-command listing are not live commands to log or capture.
            if (readingStoredCommands && sent.Data[0] == 0xA1)
            {
                return;
            }
            if (ckbIgnoreReads.Checked && received.Data[0] == 0x81)
            {
                return;
            }
            if (tbLog.InvokeRequired)
            {
                var d = new SafeCallDelegate(LogData);
                tbLog.Invoke(d, new object[] { sent, received, i2CAddress });
            }
            else
            {


                string sd = "";
                string rd = "";
                if (ckbDecodeMessages.Checked)
                {
                    sd = "// " + SerialWombatPacketDecoder.decode(sent.Data, false);
                    rd = "// " + SerialWombatPacketDecoder.decode(received.Data, true);
                }
                string address = "";
                if (i2CAddress != 0)
                {
                    address = $"0x{i2CAddress:X2}: ";
                }
                if (displayingPackets)
                {
                    tbLog.AppendText($"{address}Tx: {sent.RawString}  {sd} {Environment.NewLine}{address}Rx: {received.RawString} {rd}{Environment.NewLine}{Environment.NewLine}");
                }
            }

            if (LoggingPackets)
            {
                PacketLogQueue.Enqueue(sent);
                while (PacketLogQueue.Count > CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets)
                {
                    PacketLogQueue.Dequeue();
                    tbLog.AppendText($"Warning:  Packet Log Queue exceeded {CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets} packets.  Oldest packet discarded.{Environment.NewLine}");
                }
                tbLog.AppendText($"Packet Log Queue: {PacketLogQueue.Count} packets of {CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets}{Environment.NewLine}");
            }


        }

        private void PortOpenSerialMenuItem_Click(object sender, System.EventArgs e)
        {
            SerialPortSelector sps = new SerialPortSelector();
            sps.ShowDialog();
            if (sps.SelectedPort != null)
            {
                {
                    SerialWombatChip sw = new SerialWombatChip();
                    SerialWombatChip.SendDelegate LogDataDelegate = new SerialWombatChip.SendDelegate(LogData);
                    string swdata = "";
                    sw.SendDelegates.Add(LogDataDelegate);

                    if (!sps.noAddressing)
                    {
                        try
                        {
                             sw.i2cAddress = Convert.ToByte(sps.I2CAddress, 16);

                        }
                        catch { }
                    }


                    try
                    {
                        sw.begin(sps.SelectedPort, tsmiResetSWCOnOpen.Checked, sps.SelectedPortType);
                        byte addr = sw.i2cAddress;
                        sw.i2cAddress = 0x01;  // Talking to the bridge
                        SerialWombatPacket wp = new SerialWombatPacket(new byte[] { 1, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 });
                        var response = sw.sendPacket(wp);
                        sw.i2cAddress = addr;
                        if (response.Data[0] != (byte)'S' || response.Data[1] != (byte)'W' || response.Data[2] != (byte)'B'  || response.Data[3] != (byte)'R')
                        {
                          MessageBox.Show($"Bridge did not respond with SWBR.  Response was {response.RawString}.  Is the bridge app loaded on the selected port?  Is your bridge app up to date with latest version?");
                            return;
                        }
                        else
                        {
                            swdata += ($"Bridge detected on port {sps.SelectedPort} , version {response[4]}.{response[5]}.{response[6]}{Environment.NewLine}");
                        }
                    }
                    catch (Exception beginException)
                    {
                        MessageBox.Show($"Failed to connect.  Is port unavailable or open elsewhere (Arduino Monitor, Cura?) ?  If using a bridge app, is it set to right I2C address?  Exception: {beginException.Message} ");
                        return;
                    }
                    try
                    {
                        SerialWombatPacket echo = new SerialWombatPacket("\"!ABCDEFG\"");
                        var echoResponse = sw.sendPacket(echo);
                        if (!echoResponse.DataEqual(echo))
                        {
                            MessageBox.Show($"Serial Wombat chip did not respond to echo.  Check your connections, I2C address and pull up resistors.  Consider power cycling the entire system.  Support is available at https://serialwombat.com/support");
                            return;
                        }
                        byte[] b = sw.readVersion();
                        ChipDictionary.Add(sw.i2cAddress, sw);
                        CurrentSerialWombatChip = sw;
                        if (sw.isSW18())
                        {
                            int ver = (b[4] - 0x30) * 100 + (b[5] - 0x30) * 10 + b[6] - 0x30;

                            if (sw.inBoot)
                            {
                                MessageBox.Show($"This Serial Wombat chip is in bootloader mode.  Upload a hex file through the tools menu.  Most Wombat Panel operations will not work.");
                            }

                            int packetTime = communicationsTest(100);
                            

                            swdata += ($"Serial Wombat SW18AB on port {sps.SelectedPort} detected, firmware version {(char)b[4]}.{(char)b[5]}.{(char)b[6]} {Environment.NewLine}");
                            {
                                string s = "";
                                for (int i = 0; i < sw.uniqueIdentifierLength; ++i)
                                {
                                    s += $"0x{sw.uniqueIdentifier[i]:X2} ";
                                }
                                swdata += ($"Unique Id: {s} {Environment.NewLine}");
                            }
                            swdata += ($"Device ID: {sw.deviceIdentifier}, Revision: {sw.deviceRevision} {Environment.NewLine}");
                            swdata += ($"Source Voltage: {sw._supplyVoltagemV / 1000.0}{Environment.NewLine}");
                            swdata += ($"Temperature: {sw.readTemperature_100thsDegC() / 100.0}{Environment.NewLine}");
                            swdata += ($"Birthday: {sw.readBirthday()}{Environment.NewLine}");

                            string brand;
                            sw.readBrand(out brand);
                            swdata += ($"Brand: {brand}{Environment.NewLine}");
                            swdata += $"Packet time: {packetTime}mS per packet{Environment.NewLine}";
                            if (packetTime > 5)
                            {
                                swdata += ("mS per packet may be slow due to Serial Port Settings.  Consider seeing if latency settings can be improved in the Port's Windows Device manager Advanced Properties");

                            }
                            tbLog.AppendText(swdata);
                            graphicPinSelectorControl1.Enabled = !sw.inBoot;
                        }
                        else if (sw.isSW08B())
                        {
                            int ver = (b[4] - 0x30) * 100 + (b[5] - 0x30) * 10 + b[6] - 0x30;
                            if (sw.inBoot)
                            {
                                MessageBox.Show($"This Serial Wombat chip is in bootloader mode.  Upload a hex file through the tools menu.  Most Wombat Panel operations will not work.");
                            }
                            tbLog.AppendText("Running communication speed test.  This may take a few seconds." + Environment.NewLine);
                            displayingPackets = false;
                            int packetTime = communicationsTest(100);
                            displayingPackets = true;
                            swdata += ($"Serial Wombat SW08B on port {sps.SelectedPort} detected, firmware version {(char)b[4]}.{(char)b[5]}.{(char)b[6]} {Environment.NewLine}");
                            /* TODO
                             {
                                 string s = "";
                                 for (int i = 0; i < sw.uniqueIdentifierLength; ++i)
                                 {
                                     s += $"0x{sw.uniqueIdentifier[i]:X2} ";
                                 }
                                 swdata += ($"Unique Id: {s} {Environment.NewLine}");
                             }
                             swdata += ($"Device ID: {sw.deviceIdentifier}, Revision: {sw.deviceRevision} {Environment.NewLine}");
                            */
                            swdata += ($"Source Voltage: {sw._supplyVoltagemV / 1000.0}{Environment.NewLine}");
                            swdata += $"Packet time: {packetTime}mS per packet{Environment.NewLine}";
                            if (packetTime > 5)
                            {
                                swdata += ("mS per packet may be slow due to Serial Port Settings.  Consider seeing if latency settings can be improved in the Port's Windows Device manager Advanced Properties" + Environment.NewLine);
                            }

                            displayingPackets = false;
                            if (sw.isConfiguredWithStartupCommands())
                            {
                                swdata += ("*****  NOTE:  STARTUP COMMANDS ARE CONFIGURED SO PIN BEHAVIOR MAY VARY FROM DEFAULT.   *****" + Environment.NewLine);
                                swdata += ("*****  STARTUP COMMANDS CAN BE ERASED BY REDOWNLOADING FIRMWARE.   *****" + Environment.NewLine);
                            }
                            displayingPackets = true;
                            tbLog.AppendText(swdata);
                            graphicPinSelectorControl1.Enabled = !sw.inBoot;
                        }
                        else if (sw.isSW08C())
                        {
                            int ver = (b[4] - 0x30) * 100 + (b[5] - 0x30) * 10 + b[6] - 0x30;
                            if (sw.inBoot)
                            {
                                MessageBox.Show($"This Serial Wombat chip is in bootloader mode.  Upload a hex file through the tools menu.  Most Wombat Panel operations will not work.");
                            }
                            int packetTime = communicationsTest(100);

                            swdata += ($"Serial Wombat SW08C on port {sps.SelectedPort} detected, firmware version {(char)b[4]}.{(char)b[5]}.{(char)b[6]} {Environment.NewLine}");
                            /* TODO
                             {
                                 string s = "";
                                 for (int i = 0; i < sw.uniqueIdentifierLength; ++i)
                                 {
                                     s += $"0x{sw.uniqueIdentifier[i]:X2} ";
                                 }
                                 swdata += ($"Unique Id: {s} {Environment.NewLine}");
                             }
                             swdata += ($"Device ID: {sw.deviceIdentifier}, Revision: {sw.deviceRevision} {Environment.NewLine}");
                            */
                            swdata += ($"Source Voltage: {sw._supplyVoltagemV / 1000.0}{Environment.NewLine}");
                            swdata += $"Packet time: {packetTime}mS per packet{Environment.NewLine}";
                            if (packetTime > 5)
                            {
                                swdata += ("mS per packet may be slow due to Serial Port Settings.  Consider seeing if latency settings can be improved in the Port's Windows Device manager Advanced Properties" + Environment.NewLine);
                            }
                            /* TODO
                            if (sw.isConfiguredWithStartupCommands())
                            {
                                swdata += ("*****  NOTE:  STARTUP COMMANDS ARE CONFIGURED SO PIN BEHAVIOR MAY VARY FROM DEFAULT.   *****" + Environment.NewLine);
                                swdata += ("*****  STARTUP COMMANDS CAN BE ERASED BY REDOWNLOADING FIRMWARE.   *****" + Environment.NewLine);
                            }
                            */
                            tbLog.AppendText(swdata);
                            graphicPinSelectorControl1.Enabled = !sw.inBoot;
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Serial Wombat Chip did not respond to a version request.");
                    }

                    foreach (var i in cbI2CAddress.Items)
                    {
                        if ((string)i == sps.I2CAddress)
                        {
                            cbI2CAddress.SelectedItem = i;
                        }
                    }

                    graphicPinSelectorControl1.Enabled = true;

                }


                try
                {
                    graphicPinSelectorControl1.SerialWombatChip = CurrentSerialWombatChip;
                    graphicPinSelectorControl1.Model = CurrentSerialWombatChip.ModelEnum;
                    Text = CurrentSerialWombatChip.description;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
        }

        private void bReset_Click(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip != null)
            {
                CurrentSerialWombatChip.hardwareReset();
            }
        }

        private void bSourceVoltage_Click(object sender, EventArgs e)
        {
            CurrentSerialWombatChip.readSupplyVoltage_mV();
        }

        private void tsmiCArray_Click_1(object sender, EventArgs e)
        {

        }

        private void bResync_Click(object sender, EventArgs e)
        {
            CurrentSerialWombatChip.sendPacket("UUUUUUUU");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tsmiReadRam_Click_1(object sender, EventArgs e)
        {
            UserBufferForm ubf = new UserBufferForm(CurrentSerialWombatChip);
            ubf.Show();

        }

        private void tsmiDownloadNewHexFile_Click_1(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip.isSW18())
            {
                SerialWombatSW18ABBootloaderClient bl =
                    new SerialWombatSW18ABBootloaderClient(CurrentSerialWombatChip);
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bootload blf = new Bootload(ofd.FileName, CurrentSerialWombatChip);
                    blf.alreadyInBoot = false;

                    blf.Show();
                }
            }
            if (CurrentSerialWombatChip.isSW08B())
            {
                using var firmware = new FirmwareSelectionForm();
                if (firmware.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        Bootload blf;
                        if (firmware.LocalFilename != null)
                            blf = new Bootload(firmware.LocalFilename, CurrentSerialWombatChip);
                        else
                        {
                            // Use the file loader: unlike the stream overload it inserts the
                            // SW8B boot-programmed marker and fills erased flash with 0xFF.
                            // Parsing completes before the bootloader starts its worker thread.
                            string temporaryHex = Path.GetTempFileName();
                            try
                            {
                                File.WriteAllBytes(temporaryHex, firmware.FirmwareBytes);
                                blf = new Bootload(temporaryHex, CurrentSerialWombatChip);
                            }
                            finally { File.Delete(temporaryHex); }
                            blf.Text = "Bootload " + firmware.ImageName;
                        }
                        blf.alreadyInBoot = false;
                        blf.Show();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Could not load the firmware: " + ex.Message);
                    }
                }
            }
            if (CurrentSerialWombatChip.isSW08C())
            {

                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Bootload blf = new Bootload(ofd.FileName, CurrentSerialWombatChip);
                    blf.alreadyInBoot = false;

                    blf.Show();
                }
            }
        }

        private void tsmiResetSWCOnOpen_Click(object sender, EventArgs e)
        {
            tsmiResetSWCOnOpen.Checked = !tsmiResetSWCOnOpen.Checked;
        }

        private void startToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip.isSW18())
            {
                if (CurrentSerialWombatChip.isConfiguredWithStartupCommands())
                {
                    MessageBox.Show("This chip has been previously configured with startup commands.  Download a firmware image to clear them before capturing.");
                    return;
                }

                LoggingPackets = true;
                PacketLogQueue.Clear();
                tbLog.AppendText($"Logging packets.  Packet Log Queue: {PacketLogQueue.Count} packets of {CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets} logged. {Environment.NewLine} ");
            }
            else if (CurrentSerialWombatChip.isSW08B())
            {
                if (CurrentSerialWombatChip.isConfiguredWithStartupCommands())
                {
                    MessageBox.Show("This chip has been previously configured with startup commands.  Download a firmware image to clear them before capturing.");
                    return;
                }

                LoggingPackets = true;
                PacketLogQueue.Clear();
                tbLog.AppendText($"Logging packets.  Packet Log Queue: {PacketLogQueue.Count} packets of {CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets} logged. {Environment.NewLine} ");
            }
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoggingPackets = false;
            PacketLogQueue.Clear();
        }

        private void stopAndStoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip.isSW08B())
            {
                //TODO check if commands area is erased.  If not, throw message.
                LoggingPackets = false;
                CurrentSerialWombatChip.eraseFlashPage(0); // Just enables writes for App mode.
                UInt32 address = 0x08003F00;
                List<byte> bytesToWrite = new List<byte>();
                while (PacketLogQueue.Count > 0)
                {
                    SerialWombatPacket p = PacketLogQueue.Dequeue();
                    bytesToWrite.AddRange(p.Data);
                    if (bytesToWrite.Count >= 64)
                    {
                        CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), 64);
                        CurrentSerialWombatChip.writeFlashRow(address);
                        address += 64;
                        bytesToWrite.Clear();
                    }
                }
                if (bytesToWrite.Count > 0)
                {
                    //TODO check if commands area is erased.  If not, throw message.
                    LoggingPackets = false;

                    CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), (UInt16)bytesToWrite.Count);
                    CurrentSerialWombatChip.writeFlashRow(address);
                    bytesToWrite.Clear();



                }

            }
            if (CurrentSerialWombatChip.isSW08C())
            {
                //TODO check if commands area is erased.  If not, throw message.
                LoggingPackets = false;
                CurrentSerialWombatChip.flashWriteEnableSW8C();
                UInt32 address = 0x0800EC00;
                List<byte> bytesToWrite = new List<byte>();
                while (PacketLogQueue.Count > 0)
                {
                    SerialWombatPacket p = PacketLogQueue.Dequeue();
                    bytesToWrite.AddRange(p.Data);
                    if (bytesToWrite.Count >= 256)
                    {
                        CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), 256);
                        CurrentSerialWombatChip.writeFlashRow(address);
                        address += 256;
                        bytesToWrite.Clear();
                    }
                }
                if (bytesToWrite.Count > 0)
                {
                    //TODO check if commands area is erased.  If not, throw message.
                    LoggingPackets = false;
                    while (bytesToWrite.Count < 256)
                    {
                        bytesToWrite.Add(0xFF); // Padding byte.
                    }
                    CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), (UInt16)bytesToWrite.Count);
                    CurrentSerialWombatChip.writeFlashRow(address);
                    address += 256;
                    bytesToWrite.Clear();



                }
                for (int i = 0; i < 256; ++i)
                {
                    bytesToWrite.Add(0xFF); // Padding byte.
                }
                CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), (UInt16)bytesToWrite.Count);

                while (address < 0x0800F000)
                {
                    CurrentSerialWombatChip.writeFlashRow(address);
                    address += 256;
                }

            }
            else if (CurrentSerialWombatChip.isSW18())
            {
                //TODO check if commands area is erased.  If not, throw message.

                LoggingPackets = false;
                UInt32 address = 0x27000 * 2;  // Beginning of sequence space
                CurrentSerialWombatChip.eraseFlashPage(address);
                Thread.Sleep(30);
                List<byte> bytesToWrite = new List<byte>();

                while (PacketLogQueue.Count > 0)
                {
                    SerialWombatPacket p = PacketLogQueue.Dequeue();
                    for (int i = 0; i < p.Data.Length; ++i)
                    {

                        bytesToWrite.Add(p.Data[i]);
                        if (i == 7)
                        {
                            bytesToWrite.Add(0xFF); // 9 bytes to hold 8 bytes
                        }
                        if ((bytesToWrite.Count & 0x03) == 3)
                        {
                            bytesToWrite.Add(0xFF); // Padding byte.
                        }

                        if (bytesToWrite.Count >= 512)
                        {
                            CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), 512);
                            CurrentSerialWombatChip.writeFlashRow(address);
                            address += 512;
                            bytesToWrite.Clear();
                        }
                    }


                }
                if (bytesToWrite.Count > 0)
                {
                    while (bytesToWrite.Count < 512)
                    {
                        bytesToWrite.Add(0xFF); // Padding byte.
                    }
                    CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), (UInt16)bytesToWrite.Count);
                    CurrentSerialWombatChip.writeFlashRow(address);
                }
            }


        }





        /// <summary>
        /// Reads the selected SW8B startup-command flash area and decodes each programmed packet.
        /// </summary>
        /// <returns>
        /// The complete formatted listing, including flash addresses, raw packet bytes,
        /// decoded commands, and a packet count. If reading fails, includes any packets
        /// already read and an error message. An erased area returns a no-commands message.
        /// </returns>
        /// <remarks>
        /// Does not update controls or display dialogs. Flash-read traffic is excluded
        /// from this form's live log and command capture while the method runs.
        /// Call on the form's UI thread, as with other chip operations on this form.
        /// </remarks>
        public string ReadStoredCommands()
        {
            if (CurrentSerialWombatChip == null)
            {
                return "Select a Serial Wombat  chip to read stored commands." + Environment.NewLine;
            }

            StringBuilder log = new StringBuilder();
            int programmedCount = 0;
            readingStoredCommands = true;
            try
            {
                log.AppendLine("Serial Wombat stored commands:");
                for (int slot = 0; slot < CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets; ++slot)
                {

                    SerialWombatPacket packet = CurrentSerialWombatChip.readStartupCommand(slot);


                    // Scan all slots, including any programmed slots after an erased slot.
                    if (packet.Data.All(value => value == 0xFF))
                    {
                        continue;
                    }

                    ++programmedCount;
                    string raw = string.Join(" ", packet.Data.Select(value => $"0x{value:X2}"));
                    string decoded;
                    try
                    {
                        decoded = SerialWombatPacketDecoder.decode(packet.Data, false);
                    }
                    catch (Exception ex)
                    {
                        decoded = $"Unable to decode stored packet: {ex.Message}";
                    }
                    log.AppendLine($"Stored {slot + 1:D2} @ 0x{CurrentSerialWombatChip.storedCommandPacketsStartAddress + slot * CurrentSerialWombatChip.StoredCommandsFlashBytesPerPacket:X8}: {raw} // {decoded}");
                }
                log.AppendLine(programmedCount == 0 ? "No programmed stored commands found." :
                    $"{programmedCount} programmed packets of {CurrentSerialWombatChip.maximumNumberOfStoredCommandPackets} slots.");



            }
            catch (Exception ex)
            {
                log.AppendLine($"Stored-command read failed: {ex.Message}");
            }
            finally
            {
                readingStoredCommands = false;
            }
            log.AppendLine();
            return log.ToString();
        }

        private void sendStayInBootToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 1000; ++i)
            {
                CurrentSerialWombatChip.sendPacketNoResponse("UUUUUUUU");
                CurrentSerialWombatChip.sendPacketNoResponse("BoOtLoAd");
                Thread.Sleep(5);
            }
        }


        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProcessStartInfo processInfo = new ProcessStartInfo();
            processInfo.FileName = "https://www.serialwombat.com/docs-links";
            processInfo.UseShellExecute = true;
            Process.Start(processInfo);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ProcessStartInfo processInfo = new ProcessStartInfo();
            processInfo.FileName = "https://broadwellconsultinginc.github.io/SerialWombatArdLib/";
            processInfo.UseShellExecute = true;
            Process.Start(processInfo);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

            ProcessStartInfo processInfo = new ProcessStartInfo();
            processInfo.FileName = " https://www.youtube.com/@serialwombat";
            processInfo.UseShellExecute = true;
            Process.Start(processInfo);
        }

        private void communicationsTestToolStripMenuItem_Click(object sender, EventArgs e)
        {


            communicationsTest(5000);


        }

        private int communicationsTest(int iterations)
        {
            int passed = 0;
            int failed = 0;
            int count = 0;
            byte[] resetSeq = { 0xB4, (byte)'R', (byte)'E', (byte)'S', (byte)'E', (byte)'T', 0x55, 0x55 };

            CurrentSerialWombatChip.sendPacket(resetSeq);
            DateTime start = DateTime.Now;
            byte seqNum = 0;
            for (int i = 0; i < iterations; ++i)
            {
                byte[] packet = new byte[8];
                packet[0] = 0xB4;

                for (int p = 1; p <= 7; ++p)
                {
                    packet[p] = seqNum;
                    ++seqNum;
                }
                byte[] rxPacket;
                CurrentSerialWombatChip.sendPacket(packet, out rxPacket);
                for (int p = 0; p < 8; ++p)
                {
                    if (packet[p] != rxPacket[p])
                    {
                        ++failed;
                    }
                    else
                    {
                        ++passed;
                    }
                }
                ++count;
            }
            DateTime end = DateTime.Now;
            int msPerPacket = (int)((end - start).TotalMilliseconds / count);
            string result = $"Communication test:  {count} packets in {(end - start).TotalMilliseconds} ms, {msPerPacket} ms Per Packet {Environment.NewLine} Pass: {passed} Fail: {failed}{Environment.NewLine}";
            tbLog.AppendText(result);
            if (msPerPacket > 5)
            {
                tbLog.AppendText("mS per packet may be slow due to Serial Port Settings.  Consider seeing if latency settings can be improved in the Port's Windows Device manager Advanced Properties");
            }
            return msPerPacket;
        }



        private void createSW08BCArrayFromHexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                HexData m = SerialWombat08BHexProcessor.readAndProcess(ofd.FileName);
                string s = m.to16BitArray(0, 16384, true);

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.DefaultExt = ".c";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StreamWriter sw = new StreamWriter(sfd.FileName);
                    sw.Write(s);

                    sw.Close();
                    sw = new StreamWriter(sfd.FileName + ".hex");

                    sw.Write(m.toHexFileString(0, 16384));
                    sw.Close();
                }


            }
        }

        private void bClearCapture_Click(object sender, EventArgs e)
        {
            tbLog.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] l = tbLog.Lines;
            string output = "const uint8_t initializationArray[SW_INITCOUNT][8] = {" + Environment.NewLine;
            Regex r = new Regex(@"^0x..:\s*Tx:\s+(\w\w)\s+(\w\w)\s+(\w\w)\s+(\w\w)\s+(\w\w)\s+(\w\w)\s+(\w\w)\s+(\w\w)");
            int initCount = 0;
            foreach (string s in l)
            {
                Match m = r.Match(s);
                if (m.Success)
                {
                    ++initCount;
                    output += "{";
                    for (int i = 1; i <= 8; ++i)
                    {
                        output += $" 0x{m.Groups[i].Value}, ";
                    }
                    output += "}," + Environment.NewLine;

                }
            }
            output += "};";
            output = $"#define SW_INITCOUNT {initCount}" + Environment.NewLine + output;
            Clipboard.SetText(output);
        }

        private void portOpenTCPMenuItem_Click_1(object sender, EventArgs e)
        {
            TCPPortSelector tCPPortSelector = new TCPPortSelector();
            tCPPortSelector.ShowDialog();
            TcpClient client = new TcpClient(tCPPortSelector.host, tCPPortSelector.port);
            client.ReceiveTimeout = 500;

            NetworkStream stream = client.GetStream();

            {
                {
                    SerialWombatChip sw = new SerialWombatChip();
                    SerialWombatChip.SendDelegate LogDataDelegate = new SerialWombatChip.SendDelegate(LogData);
                    sw.SendDelegates.Add(LogDataDelegate);
                    try
                    {
                        sw.begin(stream, tsmiResetSWCOnOpen.Checked);
                    }
                    catch (Exception beginException)
                    {
                        MessageBox.Show($"Failed to connect.  Is port unavailable or open elsewhere (Arduino Monitor?) ?  Exception: {beginException.Message} ");
                        return;
                    }
                    try
                    {
                        byte[] b = sw.readVersion();
                        ChipDictionary.Add(0, sw); //TODO add support for multiple chips on TCP
                        CurrentSerialWombatChip = sw;
                        if (sw.isSW18())
                        {
                            int ver = (b[4] - 0x30) * 100 + (b[5] - 0x30) * 10 + b[6] - 0x30;

                            if (sw.inBoot)
                            {
                                MessageBox.Show($"This Serial Wombat chip is in bootloader mode.  Upload a hex file through the tools menu.  Most Wombat Panel operations will not work.");
                            }

                            else if (ver < 214)
                            {
                                MessageBox.Show($"This Serial Wombat chip is using firmware version {(char)b[4]}.{(char)b[5]}.{(char)b[6]}   .  Version 2.1.4 or later is required for all features to work correctly.  Choose \"Tools...Bootload Lates Firmware\" or   See https://youtu.be/q7ls-lMaL80 ");
                            }
                            int packetTime = communicationsTest(100);
                            string swdata = "";

                            swdata += ($"Serial Wombat SW18AB on {tCPPortSelector.host} detected, firmware version {(char)b[4]}.{(char)b[5]}.{(char)b[6]} {Environment.NewLine}");
                            {
                                string s = "";
                                for (int i = 0; i < sw.uniqueIdentifierLength; ++i)
                                {
                                    s += $"0x{sw.uniqueIdentifier[i]:X2} ";
                                }
                                swdata += ($"Unique Id: {s} {Environment.NewLine}");
                            }
                            swdata += ($"Device ID: {sw.deviceIdentifier}, Revision: {sw.deviceRevision} {Environment.NewLine}");
                            swdata += ($"Source Voltage: {sw._supplyVoltagemV / 1000.0}{Environment.NewLine}");
                            swdata += ($"Temperature: {sw.readTemperature_100thsDegC() / 100.0}{Environment.NewLine}");
                            swdata += ($"Birthday: {sw.readBirthday()}{Environment.NewLine}");

                            string brand;
                            sw.readBrand(out brand);
                            swdata += ($"Brand: {brand}{Environment.NewLine}");
                            swdata += $"Packet time: {packetTime}mS per packet{Environment.NewLine}";
                            if (packetTime > 5)
                            {
                                swdata += ("mS per packet may be slow due to Serial Port Settings.  Consider seeing if latency settings can be improved in the Port's Windows Device manager Advanced Properties");

                            }
                            tbLog.AppendText(swdata);
                            graphicPinSelectorControl1.Enabled = true;
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Serial Wombat Chip did not respond to a version request.");
                    }
                    graphicPinSelectorControl1.Enabled = true;

                }


                foreach (GroupBox gb in ManualEntryBoxes)
                {
                    ComboBox cb = (ComboBox)gb.Controls[1];
                    int previousIndex = cb.SelectedIndex;
                    cb.Items.Clear();

                }
                try
                {
                    graphicPinSelectorControl1.SerialWombatChip = CurrentSerialWombatChip;
                    graphicPinSelectorControl1.Model = CurrentSerialWombatChip.ModelEnum;
                    Text = CurrentSerialWombatChip.ModelEnum.ToString() + $" On TCP Host {tCPPortSelector.host}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
        }

        private void cbI2CAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            byte address = 0;
            try
            {
                address = Convert.ToByte((string)cbI2CAddress.SelectedItem, 16);
            }
            catch
            {

            }

            if (ChipDictionary.ContainsKey(address))
            {
                CurrentSerialWombatChip = ChipDictionary[address];
            }
            else
            {
                SerialWombatChip swc = new SerialWombatChip() { i2cAddress = address };
                ChipDictionary.Add(address, swc);
                SerialWombatChip.SendDelegate LogDataDelegate = new SerialWombatChip.SendDelegate(LogData);
                swc.SendDelegates.Add(LogDataDelegate);
                swc.begin(CurrentSerialWombatChip.Serial, false);
                CurrentSerialWombatChip = swc;
            }
            graphicPinSelectorControl1.SerialWombatChip = CurrentSerialWombatChip;
            graphicPinSelectorControl1.Model = CurrentSerialWombatChip.ModelEnum;
            Text = CurrentSerialWombatChip.description;
        }

        private void extractFlashToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IntelHex.HexData memory = new IntelHex.HexData();
            if (CurrentSerialWombatChip.isSW18())
            {
                for (uint address = 0; address < 0x2B000; address += 2)
                {
                    memory.Fill32(address * 2, address * 2 + 4, CurrentSerialWombatChip.readFlashAddress(address, true));
                }
            }
            if (CurrentSerialWombatChip.isSW08B())
            {
                for (uint address = 0; address < 0x4000; address += 4)
                {
                    memory.Fill32(address, address + 4, CurrentSerialWombatChip.readFlashAddress(address));
                }
            }

            SaveFileDialog sfd = new SaveFileDialog();
            // 1. Set the dropdown choice(s) and highlight your preferred extension
            sfd.Filter = "Hex Files|*.hex";

            // 2. Set the fallback extension if the user forgets to type one
            sfd.DefaultExt = "hex";

            // 3. Force the dialog to automatically attach the extension
            sfd.AddExtension = true;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(sfd.FileName);
                UInt32 endAddress = 0;
                if (CurrentSerialWombatChip.isSW18())
                {
                    endAddress = 0x2B000 * 2;
                }
                if (CurrentSerialWombatChip.isSW08B())
                {
                    endAddress = 0x4000;
                }
                sw.Write(memory.toHexFileString(0, endAddress));
                sw.Close();
            }

        }

        private void portCloseMenuItem_Click_1(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip != null)
            {

                CurrentSerialWombatChip.Serial.Port.Close();
                reopenSerialToolStripMenuItem.Enabled = true;

            }
        }

        private void reopenSerialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip != null)
            {

                CurrentSerialWombatChip.Serial.Port.Open();
                reopenSerialToolStripMenuItem.Enabled = false;

            }
        }

        private void formatArduinoFirmwareCArraysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Select Input Directory";
                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                string inputDirectory = Path.GetDirectoryName(ofd.FileName);

                if (inputDirectory == null)
                {
                    MessageBox.Show("Invalid input directory.");
                    return;
                }
                ofd.Title = "Select Output Directory";
                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                string outputDirectory = Path.GetDirectoryName(ofd.FileName);
                if (outputDirectory == null)
                {
                    MessageBox.Show("Invalid output directory.");
                    return;
                }
                int count = FirmwareFileFormatter.ProcessDirectory(
                    inputDirectory,
                    outputDirectory);

                MessageBox.Show(
                    $"{count} firmware files processed successfully.",
                    "Firmware Conversion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Firmware Conversion Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void readStoredCommandsToLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tbLog.AppendText(ReadStoredCommands());
        }

        private void extractCommandsFromChipToFileMenuItem_Click(object sender, EventArgs e)
        {
            IntelHex.HexData memory = new IntelHex.HexData();

            for (uint address = CurrentSerialWombatChip.storedCommandPacketsStartAddress; address < CurrentSerialWombatChip.storedCommandPacketsEndAddress; address += 4)
            {
                memory.Fill32(address, address + 4, CurrentSerialWombatChip.readFlashAddress(address));
            }


            SaveFileDialog sfd = new SaveFileDialog();
            // 1. Set the dropdown choice(s) and highlight your preferred extension
            sfd.Filter = "Hex Files|*.hex";

            // 2. Set the fallback extension if the user forgets to type one
            sfd.DefaultExt = "hex";

            // 3. Force the dialog to automatically attach the extension
            sfd.AddExtension = true;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StreamWriter sw = new StreamWriter(sfd.FileName);
                sw.Write(memory.toHexFileString(CurrentSerialWombatChip.storedCommandPacketsStartAddress, CurrentSerialWombatChip.storedCommandPacketsEndAddress));
                sw.Close();
            }

        }

        private void storeCommandsHexFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            // 1. Set the dropdown choice(s) and highlight your preferred extension
            ofd.Filter = "Hex Files|*.hex";

            // 2. Set the fallback extension if the user forgets to type one
            ofd.DefaultExt = "hex";

            // 3. Force the dialog to automatically attach the extension
            ofd.AddExtension = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                IntelHex.HexData memory = new IntelHex.HexData(ofd.FileName, false);

                if (CurrentSerialWombatChip.isSW18())
                {

                    CurrentSerialWombatChip.eraseFlashPage(CurrentSerialWombatChip.storedCommandPacketsStartAddress);
                    Thread.Sleep(30);
                    List<byte> bytesToWrite = new List<byte>();
                    UInt32 writeAddress = CurrentSerialWombatChip.storedCommandPacketsStartAddress;

                    for (uint address = CurrentSerialWombatChip.storedCommandPacketsStartAddress; address < CurrentSerialWombatChip.storedCommandPacketsEndAddress; address += 4)
                    {
                        SerialWombatPacket p = new SerialWombatPacket();
                        bytesToWrite.AddRange(BitConverter.GetBytes(memory.get32Bit(address)));
                        if (bytesToWrite.Count >= 512)
                        {
                            CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), 512);
                            CurrentSerialWombatChip.writeFlashRow(writeAddress);
                            writeAddress += 512;
                            bytesToWrite.Clear();
                        }
                    }
                }

                if (CurrentSerialWombatChip.isSW08B())
                {
                    if (CurrentSerialWombatChip.isConfiguredWithStartupCommands())
                    {
                        MessageBox.Show("Chip is already configured with startup commands.  Redownload firmware image to clear.");
                        return;
                    }
                    CurrentSerialWombatChip.eraseFlashPage(0);  // Enable flash writing
                    List<byte> bytesToWrite = new List<byte>();
                    UInt32 writeAddress = CurrentSerialWombatChip.storedCommandPacketsStartAddress;

                    for (uint address = CurrentSerialWombatChip.storedCommandPacketsStartAddress; address < CurrentSerialWombatChip.storedCommandPacketsEndAddress; address += 4)
                    {
                        SerialWombatPacket p = new SerialWombatPacket();
                        bytesToWrite.AddRange(BitConverter.GetBytes(memory.get32Bit(address)));
                        if (bytesToWrite.Count >= 64)
                        {
                            CurrentSerialWombatChip.writeUserBuffer(0, bytesToWrite.ToArray(), 64);
                            CurrentSerialWombatChip.writeFlashRow(writeAddress);
                            writeAddress += 64;
                            bytesToWrite.Clear();
                        }
                    }
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Create a snapshot list of open forms to avoid "collection modified" errors
            List<Form> formsToClose = new List<Form>();

            foreach (Form openForm in Application.OpenForms)
            {
                // Don't call Close() on the main form itself, as it's already closing
                if (openForm != this)
                {
                    formsToClose.Add(openForm);
                }
            }

            // Explicitly close each secondary form
            foreach (Form secondaryForm in formsToClose)
            {
                secondaryForm.Close();
                // This line successfully triggers secondaryForm_FormClosing 
                // and secondaryForm_FormClosed on those forms.
            }
        }

        private void eraseStoredCommandsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentSerialWombatChip.isSW08B())
            {
                MessageBox.Show("The Serial Wombat 8B cannot directly erase commands.  Re-download the firmware image to clear the commands.");
                return;
            }
            cancelToolStripMenuItem_Click(null, null);
            stopAndStoreToolStripMenuItem_Click(null, null);

        }

        private void ckbDisplayPackets_CheckedChanged(object sender, EventArgs e)
        {
           displayingPackets = ckbDisplayPackets.Checked;
        }
    }


}
