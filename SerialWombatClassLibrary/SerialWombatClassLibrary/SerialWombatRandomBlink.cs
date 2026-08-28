using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialWombat
{
    /// <summary>
    /// A class representing a Serial Wombat Random Blink output.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An instance of this class should be declared for each pin to be used as a
    /// Serial Wombat Random Blink output.
    /// </para>
    /// <para>
    /// This pin mode is intended for use in decorative situations such as train sets,
    /// cosplay, holiday decorations, props, and other applications where lights blink
    /// in a random pattern. Clearly this is easily implemented in any microcontroller
    /// or software system, but this pin mode provides a convenient way to achieve this
    /// without needing to burden the main host controller.
    /// </para>
    /// <para>
    /// The Random Blink pin mode alternates between an on state and an off state.
    /// The duration of each state is chosen randomly between configured minimum and
    /// maximum values. The PWM value used during each state is also chosen randomly
    /// between configured minimum and maximum values.
    /// </para>
    /// <para>
    /// The firmware runs the PWM output at 120 Hz. PWM values are 16-bit values from
    /// 0 to 65535, with 0 being fully off and 65535 being fully on.
    /// </para>
    /// <para>
    /// By default the pins are configured as hard driving outputs, but they can also
    /// be configured as open drain outputs. If this is the case, the output scaling
    /// module can be used to invert output so that 65535 remains "on".
    /// </para>
    /// <para>
    /// The scaled output filtering module can be used to make the output ramp from
    /// off to on rather than a hard blink.
    /// </para>
    /// </remarks>
    public class SerialWombatRandomBlink : SerialWombatPin
    {
        /// <summary>
        /// Provides access to scaled output functionality for this Random Blink output.
        /// </summary>
        public SerialWombatAbstractScaledOutput scaledOutput;

        /// <summary>
        /// Constructor for SerialWombatRandomBlink class.
        /// </summary>
        /// <param name="serialWombatChip">Serial Wombat chip on which the Random Blink will run.</param>
        public SerialWombatRandomBlink(SerialWombatChip serialWombatChip) : base(serialWombatChip)
        {
            _sw = serialWombatChip;
            _pinMode = (byte)SerialWombatPinModes.PIN_MODE_RANDOM_BLINK;
            scaledOutput = new SerialWombatAbstractScaledOutput(serialWombatChip);
        }

        /// <summary>
        /// Initialize a pin as Random Blink with common LED defaults.
        /// </summary>
        /// <param name="pin">The pin to become a Random Blink output.</param>
        /// <param name="onTimeMax">Maximum randomly selected on time.</param>
        /// <param name="offTimeMax">Maximum randomly selected off time.</param>
        /// <param name="onTimeMin">Minimum randomly selected on time.</param>
        /// <param name="offTimeMin">Minimum randomly selected off time.</param>
        /// <param name="onPWMMin">Minimum randomly selected PWM value during the on state.</param>
        /// <param name="onPWMMax">Maximum randomly selected PWM value during the on state.</param>
        /// <param name="offPWMMin">Minimum randomly selected PWM value during the off state.</param>
        /// <param name="offPWMMax">Maximum randomly selected PWM value during the off state.</param>
        /// <returns>0 or a positive value if successful, otherwise negative error code.</returns>
        public Int16 begin(byte pin,
            UInt16 onTimeMax,
            UInt16 offTimeMax,
            UInt16 onTimeMin = 0,
            UInt16 offTimeMin = 0,
            UInt16 onPWMMin = 0xFFFF,
            UInt16 onPWMMax = 0xFFFF,
            UInt16 offPWMMin = 0,
            UInt16 offPWMMax = 0)
        {
            _pin = pin;
            _pinMode = (byte)SerialWombatPinModes.PIN_MODE_RANDOM_BLINK;

            Int16 result = initPacketNoResponse(0, onTimeMax, offTimeMax);
            if (result < 0)
            {
                return result;
            }
            if (onPWMMin != 0xFFFF || onPWMMax != 0xFFFF)
            {
                result = initPacketNoResponse(1, onPWMMin, onPWMMax);
                if (result < 0)
                {
                    return result;
                }
            }
            if (offPWMMin != 0 || offPWMMax != 0)
            { 
                result = initPacketNoResponse(2, offPWMMin, offPWMMax);
                if (result < 0)
                {
                    return result;
                }
            }

            if (onTimeMin != 0 || offTimeMin != 0)
            {
                result = initPacketNoResponse(3, onTimeMin, offTimeMin);
                if (result < 0)
                {
                    return result;
                }
            }

            scaledOutput.begin(_pin, _pinMode);

            return result;
        }
    }
}
