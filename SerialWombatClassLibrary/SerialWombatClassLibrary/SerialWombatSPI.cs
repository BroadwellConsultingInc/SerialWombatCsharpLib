using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SerialWombat
{
    /// <summary>
    /// This pin mode allows the Serial Wombat 8B or SW18AB to send and receive SPI data over I2C.  This pin mode is good for low
    ///to moderate bandwidth SPI devices due to the overhead of the I2C bus.Suggested applications include shfit registers,
    ///low speed ADC, and LED current drivers.This pin mode is intended as a much more efficient alternative to bit-banging
    ///SPI using pin high and low I2C commands.
    ///
    ///This pin mode is assigned to the clock pin.Additonal pins can be assigned as MOSI, MISO and CS pins.
    ///The clock speed is not configurable, and is about 250kHz on the SW8B.  
    ///
    ///Unlike other pin modes, all functionality of this pin mode occurs during the I2C communcation handling instead of the
    ///1mS pin update.This is not a problem for the SW8B because it only has to service 6 or less other pins every 1mS, but
    ///for the 18AB can be problematic if many other pins are in use as the time to bit-bang the SPI transaction may cause
    ///frame overflows.  For the 8B up to 5 SPI bytes can be transferred per I2C transaction, but for the 18AB only 1 byte
    ///can be transferred by default to minimize the chance of frame overflows.

    ///SPI modes 0, 1, and 3 are supported.  Mode 2 is not a commonly used mode, and is left out to reduce the flash space
    ///required by the pin mode.

    ///If a chip select pin is specified the chip select is set low before the SPI transaction.  The chip select can be
    ///configured to stay low or go high after completion of the SPI transaction allowing for long transactions.

    ///This pin mode is designed to function similarly to the Arduino SPIClass with similar interfaces.Unlike Arduino
    ///there are no interupt based options, the clock speed is fixed, and the bitOrder is ignored (always MSB first).

    ///See the Examples in the examples area for usage.
    /// </summary>
    public class SerialWombatSPI : SerialWombatPin
    {

        public SerialWombatSPI(SerialWombatChip serialWombatChip) : base(serialWombatChip)
        {
            _sw = serialWombatChip;
            _pinMode = (byte)SerialWombatPinModes.PIN_MODE_SPI;
        }
        public Int16 begin(byte pin, byte SPIMode, byte MOSIpin = 255, byte MISOpin = 255, byte CSpin = 255)
        {
            _pin = pin;


            byte[] tx = { 200, _pin, _pinMode, SPIMode, MOSIpin, MISOpin, CSpin, 0x55 };
            byte[] rx;
            return _sw.sendPacket(tx, out rx);



        }
        /*
	 @brief Write to the SPI bus (MOSI pin) and also receive (MISO pin)
	@param data The byte to send out the MOSI pin if configured.  The byte received on the MISO pin during the transaction is returned.
	@param csSaysStayLow If true, the chip select pin (if configured) will remain low after the transaction.
	@return The byte received on the MISO pin during the transaction if configured.
	*/

        public byte transfer(byte data, bool csSaysStayLow = false)
        {
            byte[] tx = { 201, _pin, _pinMode, 8, data, 0x55, 0x55, 0x55 };
            byte[] rx;

            if (csSaysStayLow)
            {
                tx[0] = 202; // Use a different command to indicate that CS should stay low after the transaction.
            }
            Int16 result = _sw.sendPacket(tx, out rx);
            if (result < 0)
            {
                // Handle error if needed. For now, just return 0 on error.
                return 0;
            }
            return rx[4]; // The received byte is expected to be in rx[4].
        }

        /*
	 @brief Write to the SPI bus (MOSI pin) and also receive (MISO pin)
	@param data The word to send out the MOSI pin if configured.  The word will be send Least Significant Byte, most signficant bit first.
	@param csSaysStayLow If true, the chip select pin (if configured) will remain low after the transaction.
	@return The byte received on the MISO pin during the transaction if configured.
	*/

        public UInt16 transfer(UInt16 data, bool csSaysStayLow = false)
        {
            byte[] tx = { 201, _pin, _pinMode, 16, (byte)(data & 0xFF),(byte)(data>>8), 0x55 };
            byte[] rx;

            if (csSaysStayLow)
            {
                tx[0] = 202; // Use a different command to indicate that CS should stay low after the transaction.
            }
            Int16 result = _sw.sendPacket(tx, out rx);
            if (result < 0)
            {
                // Handle error if needed. For now, just return 0 on error.
                return 0;
            }
            return ((UInt16)((((UInt16)rx[5]) << 8) + (UInt16)rx[4])); // The received word is expected to be in rx[4] and rx[5].
        }

        /*
	 @brief Write to the SPI bus (MOSI pin) and also receive (MISO pin)
	@param buf The array to send and receive data.  The length of the array is determined by the count parameter. 
	@param csSaysStayLow If true, the chip select pin (if configured) will remain low after the transaction.
	@return The byte received on the MISO pin during the transaction if configured.
	*/

        public void transfer(byte[] buf, int count, bool csSaysStayLow = false)
        {

            if (_sw.isSW08())
            {
                int sentSoFar = 0;
                while (count >= 5)
                {
                    byte[] tx = { 204, _pin, _pinMode, buf[0 + sentSoFar], buf[1 + sentSoFar], buf[2 + sentSoFar], buf[3 + sentSoFar], buf[4 + sentSoFar] };
                    byte[] rx;


                    count -= 5;
          
                    if (count == 0 && !csSaysStayLow)
                    {
                        --tx[0]; // Send a zero byte to indicate the end of the transaction and allow the chip select to go high again.
                    }
                    _sw.sendPacket(tx, out rx);
                    buf[0 + sentSoFar] = rx[3];
                   buf[1 + sentSoFar] = rx[4];
                    buf[2 + sentSoFar] = rx[5];
                    buf[3 + sentSoFar] = rx[6];
                    buf[4 + sentSoFar] = rx[7];
                    sentSoFar += 5;
                }
                if (count > 0)
                {
                    byte[] tx = { 201, _pin, _pinMode, (byte)(count * 8), 0x55, 0x55, 0x55, 0x55 };
                    for (int i = 0; i < count; ++i)
                    {
                        tx[4 + i] = buf[i + sentSoFar];
                    }
                    byte[] rx;

                    if (csSaysStayLow)
                    {
                        tx[0] = 202; // Use a different command to indicate that CS should stay low after the transaction.
                    }
                    Int16 result = _sw.sendPacket(tx, out rx);
                    if (result < 0)
                    {
                        // Handle error if needed. For now, just return 0 on error.
                        return;
                    }
                    for (int i = 0; i < count; ++i)
                    {
                        buf[i + sentSoFar] = rx[4 + i];
                    }
                }

            }
            else // SW18AB can only transfer 1 byte at a time to minimize the chance of frame overflows.
            {
                int sentSoFar = 0;
                while (count > 0)
                {
                   byte[] tx = { 201, _pin, _pinMode, 8,buf[sentSoFar], 0x55, 0x55, 0x55 };
                    byte[] rx;

                    --count;
                    if (count == 0 && csSaysStayLow)
                    {
                        tx[0] = 202;
                    }
                    Int16 result = _sw.sendPacket(tx, out rx);
                    if (result < 0)
                    {
                        // Handle error if needed. For now, just return 0 on error.
                        return;
                    }
                    buf[sentSoFar] = rx[4]; // The received byte is expected to be in rx[4].
                    ++sentSoFar;
                }
            }

        }

        public Int16 transferPacketUpTo32Bits(byte[] outBuf, out byte[] inBuf, byte bitCount, bool csSaysStayLow = false)
        {
            byte byteCount = (byte)((bitCount + 7) / 8); // Calculate the number of bytes needed to represent the bits.
            inBuf = new byte[byteCount];
            if (bitCount > 32)
            {
                // Handle error: bitCount exceeds maximum packet size.
                return -1; // Return an error code or handle as appropriate.
            }
            byte[] tx = { 201, _pin, _pinMode, bitCount, 0x55, 0x55, 0x55, 0x55 };
            if (csSaysStayLow)
            {
                tx[0] = 202; // Use a different command to indicate that CS should stay low after the transaction.
            }

            if (outBuf != null)
            {

                for (int i = 0; i < byteCount; ++i)
                {
                    tx[4 + i] = outBuf[i];
                }
            }

            byte[] rx;

            if (csSaysStayLow)
            {
                tx[0] = 202; // Use a different command to indicate that CS should stay low after the transaction.
            }
            
            Int16 result = _sw.sendPacket(tx, out rx);
            if (result < 0)
            {
                // Handle error if needed. For now, just return on error.
                return result;
            }
                for (int i = 0; i < byteCount; ++i)
                {
                    inBuf[i] = rx[4 + i];
                }
            return bitCount;

        }

        public Int16 transferPacket40Bits(byte[] outBuf, out byte[] inBuf, bool csSaysStayLow = false)
        {
            inBuf = new byte[5];
            byte[] tx = { 203, _pin, _pinMode, 0x55, 0x55, 0x55, 0x55, 0x55 };
            if (outBuf != null)
            {
                for (int i = 0; i < 5; ++i)
                {
                    tx[3 + i] = outBuf[i];
                }
            }
            byte[] rx;

            if (csSaysStayLow)
            {
                tx[0] = 204; // Use a different command to indicate that CS should stay low after the transaction.
            }
            
            Int16 result = _sw.sendPacket(tx, out rx);
            if (result < 0)
            {
                // Handle error if needed. For now, just return on error.
                return result;
            }
           
                for (int i = 0; i < 5; ++i)
                {
                    inBuf[i] = rx[3 + i];
                }
            
            return 40;
        }

    }
}
