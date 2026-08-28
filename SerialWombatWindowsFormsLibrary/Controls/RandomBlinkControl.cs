using SerialWombat;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SerialWombat.SerialWombatAbstractProcessedInput;

namespace SerialWombatWindowsFormsLibrary.Controls
{
    public partial class RandomBlinkControl : UserControl
    {
        public SerialWombatRandomBlink rb;
        SerialWombatChip SerialWombatChip;
        byte Pin;
        public RandomBlinkControl()
        {
            InitializeComponent();
        }

        private void RandomBlinkControl_Load(object sender, EventArgs e)
        {

        }

        public void begin(SerialWombatChip serialWombatChip, byte pin)
        {
            SerialWombatChip = serialWombatChip;
            Pin = pin;

            groupBox1.Text = $"Random Blink on pin {pin}";

            this.Name = $"Pin{pin}RandomBlink";

        }

        private void bConfigure_Click(object sender, EventArgs e)
        {
            try
            {
                rb = new SerialWombatRandomBlink(SerialWombatChip);
                int result = rb.begin(Pin,
                    sbsiOnTimeMax.value,
                    sbsiOffTimeMax.value,
                    sbsiOnTimeMin.value,
                    sbsiOffTimeMin.value,
                    sbsiOnPWMMin.value,
                    sbsiOnPWMMax.value,
                    sbsiOffPWMMin.value,
                    sbsiOffPWMMax.value);
                if (result < 0)
                {
                    MessageBox.Show($"Error configuring Random Blink: {SerialWombatChip.getErrorString(result)}");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            string s =
            @$"
                //Put this line before setup()
                SerialWombatRandomBlink {Name}(sw); // Your serial wombat chip may be named something else than sw
                //Add this to  setup():
                                {Name}.begin({Pin}, //Pin Number
                                {sbsiOnTimeMax.value}, // Maximum randomly selected on time
                                {sbsiOffTimeMax.value}, // Maximum randomly selected off time
                                {sbsiOnTimeMin.value}, // Minimum randomly selected on time
                                {sbsiOffTimeMin.value}, // Minimum randomly selected off time
                                {sbsiOnPWMMin.value}, // Minimum randomly selected PWM value during on state
                                {sbsiOnPWMMax.value}, // Maximum randomly selected PWM value during on state
                                {sbsiOffPWMMin.value}, // Minimum randomly selected PWM value during off state
                                {sbsiOffPWMMax.value}); // Maximum randomly selected PWM value during off state
";

            s = s.Replace("True", "true");
            s = s.Replace("False", "false");
            Clipboard.SetText(s);
        }
    }
}
