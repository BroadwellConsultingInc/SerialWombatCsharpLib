using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Management;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;

namespace SerialWombatWindowsFormsLibrary
{
    public partial class SerialPortSelectorControl : UserControl
    {
        public string SelectedPort = null;
        public SerialWombatClassLibrary.SerialPortChipType SelectedPortType = SerialWombatClassLibrary.SerialPortChipType.GENERIC;

        delegate void portSelectDelegate();
        portSelectDelegate onPortSelect = null;
        public SerialPortSelectorControl()
        {
            InitializeComponent();
        }

        private void SerialPortSelectorControl_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(SerialPortList.GetPorts().Cast<object>().ToArray());
        }

        private void bSAMD21_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_SAMD21);
                if (onPortSelect != null) { onPortSelect(); }
            }
        }

        private void bUno_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.GENERIC);
                if (onPortSelect != null) { onPortSelect(); }
            }
        }

        private void bGeneric_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.GENERIC);
                if (onPortSelect != null) { onPortSelect(); }
            }
        }

        private void bBluetooth_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.GENERIC);
                if (onPortSelect != null) { onPortSelect(); }
            }
        }

        private void bESP32_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                SelectedPort = ((SerialPortListItem)listBox1.SelectedItem).PortName;
                SelectedPortType = (SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_ESP32);
                if (onPortSelect != null) { onPortSelect(); }
            }
        }

        public String currentListItemSelection { get { if (listBox1.SelectedIndex != -1) { return ((SerialPortListItem)listBox1.SelectedItem).PortName; } else return ""; } }
        public void buttonsVisible(bool visible)
        {
            lOpen.Visible = bBluetooth.Visible = bGeneric.Visible = bESP32.Visible = bCancel.Visible = bUno.Visible = bSAMD21.Visible = visible;
        }
    }

    internal class SerialPortListItem
    {
        public string PortName { get; set; }
        public string FriendlyName { get; set; }
        public string UsbProductDescription { get; set; }

        public override string ToString()
        {
            List<string> displayParts = new List<string>();
            displayParts.Add(PortName);

            AddUniqueDisplayPart(displayParts, FriendlyName);
            AddUniqueDisplayPart(displayParts, UsbProductDescription);

            return string.Join(" - ", displayParts);
        }

        private static void AddUniqueDisplayPart(List<string> displayParts, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            string trimmedValue = value.Trim();

            if (!displayParts.Any(part =>
                string.Equals(part, trimmedValue, StringComparison.OrdinalIgnoreCase)))
            {
                displayParts.Add(trimmedValue);
            }
        }
    }

    internal static class SerialPortList
    {
        private const uint CR_SUCCESS = 0x00000000;

        [StructLayout(LayoutKind.Sequential)]
        private struct DEVPROPKEY
        {
            public Guid fmtid;
            public uint pid;

            public DEVPROPKEY(Guid fmtid, uint pid)
            {
                this.fmtid = fmtid;
                this.pid = pid;
            }
        }

        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern uint CM_Locate_DevNode(
            out uint pdnDevInst,
            string pDeviceID,
            uint ulFlags);

        [DllImport("cfgmgr32.dll")]
        private static extern uint CM_Get_Parent(
            out uint pdnDevInst,
            uint dnDevInst,
            uint ulFlags);

        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern uint CM_Get_DevNode_Property(
            uint dnDevInst,
            ref DEVPROPKEY propertyKey,
            out uint propertyType,
            byte[] propertyBuffer,
            ref uint propertyBufferSize,
            uint ulFlags);

        public static List<SerialPortListItem> GetPorts()
        {
            // SerialPort.GetPortNames() is the authoritative source for ports
            // that are currently available.  Some Windows/driver combinations
            // can return duplicates, so eliminate them case-insensitively.
            List<string> portNames = SerialPort.GetPortNames()
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            Dictionary<string, string> friendlyNames =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Dictionary<string, string> usbProductDescriptions =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Name, PNPDeviceID FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                {
                    foreach (ManagementObject device in searcher.Get())
                    {
                        string name = device["Name"] as string;

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }

                        Match match = Regex.Match(
                            name,
                            @"\((COM\d+)\)",
                            RegexOptions.IgnoreCase);

                        if (!match.Success)
                        {
                            continue;
                        }

                        string portName = match.Groups[1].Value.ToUpperInvariant();

                        // The list item already displays COMx separately, so
                        // remove the duplicate "(COMx)" suffix from the friendly name.
                        string friendlyName = Regex.Replace(
                            name,
                            @"\s*\(COM\d+\)\s*$",
                            "",
                            RegexOptions.IgnoreCase).Trim();

                        if (!friendlyNames.ContainsKey(portName))
                        {
                            friendlyNames.Add(portName, friendlyName);
                        }

                        string pnpDeviceId = device["PNPDeviceID"] as string;
                        string usbProductDescription =
                            GetBusReportedDeviceDescription(pnpDeviceId);

                        if (!string.IsNullOrWhiteSpace(usbProductDescription) &&
                            !usbProductDescriptions.ContainsKey(portName))
                        {
                            usbProductDescriptions.Add(
                                portName,
                                usbProductDescription.Trim());
                        }
                    }
                }
            }
            catch (ManagementException)
            {
                // WMI may be unavailable; the selector still works with COM names.
            }
            catch (UnauthorizedAccessException)
            {
                // Locked-down systems may block WMI access.
            }

            return portNames
                .Select(portName => new SerialPortListItem
                {
                    PortName = portName.ToUpperInvariant(),
                    FriendlyName = friendlyNames.TryGetValue(portName, out string friendlyName)
                        ? friendlyName
                        : null,
                    UsbProductDescription =
                        usbProductDescriptions.TryGetValue(portName, out string usbProductDescription)
                            ? usbProductDescription
                            : null
                })
                .OrderBy(port => GetPortNumber(port.PortName))
                .ThenBy(port => port.PortName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string GetBusReportedDeviceDescription(string pnpDeviceId)
        {
            if (string.IsNullOrWhiteSpace(pnpDeviceId))
            {
                return null;
            }

            uint devInst;

            if (CM_Locate_DevNode(out devInst, pnpDeviceId, 0) != CR_SUCCESS)
            {
                return null;
            }

            // The COM-port devnode itself may carry the USB product string.
            // For composite USB devices it may instead live on a parent devnode,
            // so walk upward until a bus-reported description is found.
            for (int parentLevel = 0; parentLevel < 8; ++parentLevel)
            {
                string description = GetBusReportedDeviceDescription(devInst);

                if (!string.IsNullOrWhiteSpace(description))
                {
                    return description.Trim();
                }

                uint parentDevInst;

                if (CM_Get_Parent(out parentDevInst, devInst, 0) != CR_SUCCESS)
                {
                    break;
                }

                devInst = parentDevInst;
            }

            return null;
        }

        private static string GetBusReportedDeviceDescription(uint devInst)
        {
            // DEVPKEY_Device_BusReportedDeviceDesc
            DEVPROPKEY propertyKey = new DEVPROPKEY(
                new Guid("540b947e-8b40-45bc-a8a2-6a0b894cbda2"),
                4);

            // USB product strings are small; this leaves generous space and
            // avoids a separate size-query call.
            byte[] buffer = new byte[1024];
            uint bufferSize = (uint)buffer.Length;
            uint propertyType;

            if (CM_Get_DevNode_Property(
                    devInst,
                    ref propertyKey,
                    out propertyType,
                    buffer,
                    ref bufferSize,
                    0) != CR_SUCCESS ||
                bufferSize < 2)
            {
                return null;
            }

            int stringByteCount = (int)Math.Min(bufferSize, (uint)buffer.Length);

            return Encoding.Unicode
                .GetString(buffer, 0, stringByteCount)
                .TrimEnd('\0')
                .Trim();
        }

        private static int GetPortNumber(string portName)
        {
            Match match = Regex.Match(
                portName ?? "",
                @"^COM(\d+)$",
                RegexOptions.IgnoreCase);

            if (match.Success &&
                int.TryParse(match.Groups[1].Value, out int portNumber))
            {
                return portNumber;
            }

            // Any unexpected/non-COM names sort after normal COM ports.
            return int.MaxValue;
        }
    }

}
