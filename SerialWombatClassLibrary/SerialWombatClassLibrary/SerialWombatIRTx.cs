using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialWombat
{
    /// <summary>
    /// A class for the Serial Wombat 8B or SW18AB chips which allows sending NEC IR Commands
    /// 
    ///This class sends NEC IR commands with a 16 bit address, and optional repeats.  It provides the high
    ///level protocol, but not the 38kHz carrier.  The carrier needs to be combined with the high level
    ///protocol in order to transmit IR signals.  This can be achieved with an AND logic chip, or by connecting
    ///an an IR LED and resistor to two pins where current flows from the protocol pin into the carrier pin.
    ///
    ///The Serial Wombat 18AB chip can generate the carrier frequency on any enhanced digital capability 
    ///pin using the SerialWombatFrequencyOutput pin mode.  The Serial Wombat 8B chip can generate a 38kHz carrier
    ///on WP6 by using an internal peripheral.  
    ///
    ///This pin mode works very well with the SerialWombat 8B REMCON PCB0041 which has the protocol pin on WP7 and
    ///the carrier pin on WP6, connected to an AND chip which feeds a transistor driven high power LED.
    ///
    ///See the Examples in the examples area for usage.
    ///
    ///A Tutorial video is avaialable:
    ///
    ///
    ///https://www.youtube.com/embed/TODO
    ///
    ///
    ///https://youtu.be/TODO
    ///
    ///
    ///The class inherits from the Arduino Sream class, so functions such as write 
    ///can be used once the class is initialized.

    /// </summary>
    public class SerialWombatIRTx : SerialWombatPin
    {
        private UInt16 _address;
        public SerialWombatIRTx(SerialWombatChip serialWombatChip) : base(serialWombatChip)
        {
            _sw = serialWombatChip;
            _pinMode = (byte)SerialWombatPinModes.PIN_MODE_IR_TX;
        }

        /// <summary>Initialize the SerialWombatIRTx.</summary>
        /// <param name="pin">The pin that will host the state machine.</param>
        /// <param name="irMode">Reserved for possible future support of non NEC protocols.</param>
        /// <returns>Negative error code or positive success.</returns>
        public Int16 begin(byte pin,UInt16 address, byte irMode = 0)
        {
            _pin = pin;
            Int16 returnValue = 0;

            _address = address;
            byte[] tx = { 200, _pin, _pinMode, irMode,0x55,0x55,0x55,0x55 };
            byte[] rx;
            returnValue = _sw.sendPacket(tx, out rx);
            return returnValue;
        }

        /// <summary>
        /// Causes pin WP6 on the Serial Wombat 8B to generate a 38kHz carrier wave.
        /// This can only be turned off by resetting the chip. No effect on SW18AB.
        /// Use the frequency output function on that chip.
        /// </summary>
        public Int16 enableSW8b38KHzWP6()
        {
            byte[] tx = { 220, _pin, _pinMode, 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            return _sw.sendPacket(tx, out rx);

        }

        /// <summary>
        /// Writes a command byte to the SerialWombatIRTx for transmit using the previously specified address.
        /// </summary>
        /// <param name="command">Byte to write.</param>
        /// <param name="address">
        /// Address to use for the message. If greater than or equal to 0, this value replaces the current address.
        /// </param>
        /// <param name="repeat">Repeat count.</param>
        /// <returns>1 on success, or -1 on failure.</returns>
        public Int16 SendMessage(byte command, int address = -1, byte repeat = 0)
        {
            byte[] peektx = { 203, _pin, _pinMode, 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] peekrx = new byte[8];
            _sw.sendPacket(peektx, out peekrx);

            if (address >= 0)
            {
                _address = (ushort)address;
            }

            if (peekrx[3] >= 4)
            {
                byte[] tx =
                {
            201,
            _pin,
            _pinMode,
            4,
            (byte)(_address & 0xFF),
            (byte)(_address >> 8),
            command,
            repeat
        };

                byte[] rx;
                _sw.sendPacket(tx, out rx);
                return 1;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// Exists to satisfy stream requirements and always returns 0.
        /// </summary>
        /// <returns>0.</returns>
        public virtual int Available()
        {
            return 0;
        }

        /// <summary>
        /// Exists to satisfy stream requirements and always returns -1.
        /// </summary>
        /// <returns>-1.</returns>
        public virtual int Read()
        {
            return -1;
        }

        /// <summary>
        /// Discards all received bytes.
        /// This function does nothing and exists to satisfy stream requirements.
        /// </summary>
        public virtual void Flush()
        {
        }

        /// <summary>
        /// Exists to satisfy stream requirements and always returns -1.
        /// </summary>
        /// <returns>-1.</returns>
        public virtual int Peek()
        {
            return -1;
        }

        /// <summary>
        /// Writes a byte to the SerialWombatIRTx for transmit as a command using the previously specified address.
        /// </summary>
        /// <param name="data">Byte to write.</param>
        /// <returns>The number of bytes written.</returns>
        public virtual int Write(byte data)
        {
            if (SendMessage(data) > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Writes bytes to the SerialWombatUART for transmit.
        /// </summary>
        /// <param name="buffer">An array of bytes to send.</param>
        /// <param name="size">The number of bytes to send.</param>
        /// <returns>The number of bytes sent.</returns>
        /// <remarks>
        /// This function queries the SerialWombatUART for available TX buffer space and sends bytes as space is available.
        /// If available buffer space is not sufficient to send the entire array, then the function blocks and continues
        /// trying until the entire message has been sent to the SerialWombatUART transmit queue.
        /// </remarks>
        public virtual int Write(byte[] buffer, int size)
        {
            int bytesSent;

            for (bytesSent = 0; bytesSent < size;)
            {
                int result = Write(buffer[bytesSent]);
                if (result < 1)
                {
                    return bytesSent;
                }

                ++bytesSent;
            }

            return bytesSent;
        }

        /// <summary>
        /// Queries the SerialWombatUART for the amount of free TX queue space.
        /// </summary>
        /// <returns>A value between 0 and 64 for the SW4B.</returns>
        public virtual int AvailableForWrite()
        {
            byte[] peektx = { 203, _pin, _pinMode, 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] peekrx;
            _sw.sendPacket(peektx, out peekrx);
            return peekrx[3];
        }

        /// <summary>
        /// Exists to satisfy stream requirements and always returns 0.
        /// </summary>
        /// <param name="buffer">Destination buffer.</param>
        /// <param name="length">Maximum number of bytes to read.</param>
        /// <returns>0.</returns>
        public virtual int ReadBytes(char[] buffer, int length)
        {
            _ = buffer;
            _ = length;
            return 0;
        }

        /// <summary>
        /// Exists to satisfy stream requirements.
        /// </summary>
        /// <param name="timeoutMS">Timeout in milliseconds.</param>
        public virtual void SetTimeout(long timeoutMS)
        {
            _ = timeoutMS;
        }
    }
}
