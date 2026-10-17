/*
Copyright 2021-2025 Broadwell Consulting Inc.

Serial Wombat is a registered trademark in the US of Broadwell Consulting Inc.

Permission is hereby granted, free of charge, to any person obtaining a
 * copy of this software and associated documentation files (the "Software"),
 * to deal in the Software without restriction, including without limitation
 * the rights to use, copy, modify, merge, publish, distribute, sublicense,
 * and/or sell copies of the Software, and to permit persons to whom the
 * Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
 * all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL
 * THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR
 * OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE,
 * ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
 * OTHER DEALINGS IN THE SOFTWARE.
*/

using System;
using System.Linq;
using System.Threading;
using System.IO.Ports;
using System.Text;
using System.Collections.Generic;
using System.Net.Sockets;
using System.IO;

namespace SerialWombat
{
    public partial class SerialWombatChip
    {


        public Int16 lastErrorCode = 0;

        /// <summary>
        /// Delegate type for Serial Wombat protocol error callbacks.
        /// </summary>
        /// <param name="errorNumber">The positive Serial Wombat error number.</param>
        /// <param name="sw">The SerialWombatChip instance reporting the error.</param>
        public delegate void SerialWombatErrorHandler(ushort errorNumber, SerialWombatChip sw);

        public SerialWombatChip()
        {
            Serial = new ArduinoSerial();
        }

        public void begin(string portName)
        {

            begin(portName, true);

        }

        public void begin(string portName, bool reset = true, SerialWombatClassLibrary.SerialPortChipType chipType = SerialWombatClassLibrary.SerialPortChipType.GENERIC)
        {
            IsSerial = true;
            Serial.begin(portName, chipType);
            Serial.setTimeout(1000);
            sendPacket("UUUUUUUU"); // Resync
            if (reset)
            {
                hardwareReset();
                sendReadyTime = millis() + 1000;
            }
            else
            {
                initialize();
            }


        }
        public void begin(ArduinoSerial port, bool reset = true)
        {
            IsSerial = true;
            Serial = port;
            byte[] b = { 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
            port.write(b,8); // Resync
            if (reset)
            {
                hardwareReset();
                sendReadyTime = millis() + 1000;
            }
            else
            {
                initialize();
            }


        }
        public void begin(NetworkStream ns, bool reset = true)
        {
            IsTCP = true;
            networkStream = ns;
            sendPacket("UUUUUUUU"); // Resync
            if (reset)
            {
                hardwareReset();
                sendReadyTime = millis() + 1000;
            }
            else
            {
                initialize();
            }


        }
        
        public Int16 initialize()
        {
            lastErrorCode = 0;
            readVersion();
            readSupplyVoltage_mV();
            readUniqueIdentifier();
            readDeviceIdentifier();
            return (lastErrorCode);
        }

        public string description
        {
            get
            {
                if (i2cAddress == 0)
                {
                    return $"{ModelEnum.ToString()} {Serial.Port.PortName}";
                }
                return $"{ModelEnum.ToString()} 0x{i2cAddress:X2} {Serial.Port.PortName}";
            }
        }
        public void readUniqueIdentifier()
        {
            uniqueIdentifierLength = 0;
            if (version[0] == 'S' && version[1] == '0' && version[2] == '4')
            { //16F15214
                for (UInt32 address = 0x8100; address <= 0x8108; ++address)
                {
                    UInt32 data = readFlashAddress(address);
                    uniqueIdentifier[uniqueIdentifierLength] = (byte)data;
                    ++uniqueIdentifierLength;
                    /* Always zero... leave out
					uniqueIdentifier[uniqueIdentifierLength] = (byte)(data>>8);
					++uniqueIdentifierLength;
					*/
                }
            }
            else if (isSW18())
            {
                for (UInt32 address = 0x801600; address <= 0x801608; address += 2)
                {
                    UInt32 data = readFlashAddress(address, true);
                    uniqueIdentifier[uniqueIdentifierLength] = (byte)(data & 0xFF);
                    ++uniqueIdentifierLength;
                    uniqueIdentifier[uniqueIdentifierLength] = (byte)((data >> 8) & 0xFF);
                    ++uniqueIdentifierLength;
                    uniqueIdentifier[uniqueIdentifierLength] = (byte)((data >> 16) & 0xFF);
                    ++uniqueIdentifierLength;
                }
            }
        }

        public void readDeviceIdentifier()
        {
            if (version[0] == 'S' && version[1] == '0' && version[2] == '4')
            { //16F15214

                UInt32 data = readFlashAddress(0x8006);
                deviceIdentifier = (UInt16)data;
                data = readFlashAddress(0x8005);
                deviceRevision = (UInt16)data;
            }
            else if (isSW18())
            {
                UInt32 data = readFlashAddress(0xFF0000, true);
                deviceIdentifier = (UInt16)data;
                data = readFlashAddress(0xFF0002, true);
                deviceRevision = (UInt16)(data & 0xF);
            }
        }

        public SerialWombatPacket sendPacket(SerialWombatPacket packet)
        {
            byte[] rx;
            sendPacket(packet.Data, out rx);
            return (new SerialWombatPacket(rx));
        }
        public int sendPacket(string s)
        {
            byte[] tx = Encoding.GetEncoding("UTF-8").GetBytes(s);
            return sendPacket(tx);
        }

        public int sendPacketNoResponse(string s)
        {
            byte[] tx = Encoding.GetEncoding("UTF-8").GetBytes(s);

            return sendPacketNoResponse(tx);
        }

        public int sendPacketNoResponse(byte[] tx)
        {
            if (IsSerial)

            {
                Serial.Port.DiscardInBuffer();
            }
            if (IsTCP)
            {
                //TODO flush
            }
            
            if (tx.Length < 8)
            {
                byte[] newtx = { 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
                tx.CopyTo(newtx, 0);
                tx = newtx;
            }
            if (sendReadyTime != 0)
            {
                UInt32 currentTime = millis();
                if (currentTime < sendReadyTime)
                {
                    delay(sendReadyTime - currentTime);

                }
                sendReadyTime = 0;
                initialize();
            }


            {
                if (IsSerial)
                {
                    Serial.Pool.WaitOne();
                }
                if (i2cAddress != 0)
                {
                    byte[] b = { i2cAddress };
                    if (IsSerial)
                    {
                        Serial.write(b, 1);
                    }
                    else if (IsTCP)
                    {
                        networkStream.Write(b, 0, 1);
                    }
                }
                if (IsSerial)
                {
                    Serial.write(tx, 8);  //TODO add addressing, CRC
                    
                    Serial.Pool.Release();
                }
                else if (IsTCP)
                {

                    networkStream.Write(tx, 0, 8);

                    

                }
                {
                    SerialWombatPacket txPacket = new SerialWombatPacket(tx);
                    SerialWombatPacket rxPacket = new SerialWombatPacket();
                    foreach (SendDelegate sd in SendDelegates)
                    {
                        sd(txPacket, rxPacket,i2cAddress);
                    }
                }

                
                return (8);
            }
        }
        public int sendPacket(string s, out byte[] rx)
        {
            byte[] tx = Encoding.GetEncoding("UTF-8").GetBytes(s);

            return sendPacket(tx, out rx);
        }
        public Int16 sendPacket(byte[] tx, out byte[] rx)
        {
            if (IsSerial)

            {
                if (!Serial.Port.IsOpen)
                {
                    rx = new byte[] { (byte)'E', 0, 0, 0, 0, 0, 0, 0 };
                    return (-1 );
                }
                Serial.Port.DiscardInBuffer();
            }
            if (IsTCP)
            {
                //TODO flush
            }
            rx = new byte[] { (byte)'E', 0, 0, 0, 0, 0, 0, 0 };
            if (tx.Length < 8)
            {
                byte[] newtx = { 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
                tx.CopyTo(newtx, 0);
                tx = newtx;
            }
            if (sendReadyTime != 0)
            {
                UInt32 currentTime = millis();
                if (currentTime < sendReadyTime)
                {
                    delay(sendReadyTime - currentTime);

                }
                sendReadyTime = 0;
                initialize();
            }


            {
                int bytesRx = 0;
                if (IsSerial)
                {
                    Serial.Pool.WaitOne();
                }
                if (i2cAddress != 0)
                {
                    byte[] b = { i2cAddress };
                    if (IsSerial)
                    {
                        Serial.write(b, 1);
                    }
                    else if (IsTCP)
                    {
                        networkStream.Write(b,0, 1);
                    }
                }
                if (IsSerial)
                {
                    Serial.write(tx, 8);  //TODO add addressing, CRC
                    bytesRx = Serial.readBytes(out rx, 8);
                    Serial.Pool.Release();
                }
                else if (IsTCP)
                {
                   
                        networkStream.Write(tx, 0, 8);

                    try
                    {
                        networkStream.ReadExactly(rx, 0, 8);
                    }
                    catch
                    {
                        
                    }
                    
                   
                   
                }    
                {
                    SerialWombatPacket txPacket = new SerialWombatPacket(tx);
                    SerialWombatPacket rxPacket = new SerialWombatPacket(rx);
                    foreach (SendDelegate sd in SendDelegates)
                    {
                        sd(txPacket, rxPacket, i2cAddress);
                    }
                }

                if (bytesRx < 8)
                {/*TODO
                    if (errorHandler != NULL)
                    {
                        errorHandler(SW_ERROR_LESS_THAN_8_BYTES_RETURNED, this);
                    }
                    */
                    ++errorCount;
                    return (-1 * 48 /*TODO Make Enum SW_ERROR_LESS_THAN_8_BYTES_RETURNED*/);
                }
                if (rx[0] == 'E')
                {
                    lastErrorCode = (Int16)returnErrorCode(rx);
                    /*TODO
                    if (errorHandler != NULL)
                    {
                        errorHandler(lastErrorCode, this);
                    }
                    */
                    lastErrorCode *= -1;
                    ++errorCount;
                    return (lastErrorCode);
                }
                return (8);
            }

        }

        public Int16 sendPacket(byte[] tx)
        {
            byte[] rx;

            if (_asleep)
            {
                /* TODO
				_asleep = false;
				byte txw[8] = { '!', '!', '!', '!', '!', '!', '!', '!' };  //TODO adapt for UART
				sendPacket(txw);
				delayMicroseconds(200);
				*/
            }

            return (sendPacket(tx, out rx));
            /*
            if (sendReadyTime != 0)
            {
                UInt32 currentTime = millis();
                if (currentTime < sendReadyTime)
                {
                    delay(sendReadyTime - currentTime);

                }
                sendReadyTime = 0;
                initialize();
            }

            if (IsSerial)
            {
                Serial.write(tx, 8);  //TODO add addressing, CRC		
                return (8);
            }
            /*
			if (i2cInterface != NULL)
			{
				int count = 8;
				//	while (tx[count - 1] == 0x55)
				//{
				//	--count;
				//}
				i2cInterface->beginTransmission(address);
				i2cInterface->write(tx, 8);
				i2cInterface->endTransmission();
			}
			
            return (0);
            */
        }

        public byte[] readVersion()
        {
            byte[] tx = { (byte)'V', 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
            version = rx.Skip(1).ToArray();

            model = rx.Skip(1).Take(4).ToArray();
            fwVersion = rx.Skip(5).Take(3).ToArray();
            inBoot = rx[1] == 'B';
            return (version);
        }

        public String fwVersionString
        {
            get { return System.Text.Encoding.ASCII.GetString(fwVersion); }
        }
        public UInt16 readSupplyVoltage_mV()
        {
            if (isSW18() || isSW08())
            {
                _supplyVoltagemV = readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_VCC_mVOLTS);
            }
            else
            {
                UInt16 counts = readPublicData(66); // Get FVR counts (1.024 v)
                try
                {
                    UInt32 mv = (UInt32)(1024 * 65536 / counts);
                    _supplyVoltagemV = (UInt16)mv;
                }
                catch
                {
                    return 0;
                }
            }
            return (_supplyVoltagemV);
        }

        public Int16 readTemperature_100thsDegC()
        {
            if (isSW18())
            {
                Int32 result = readPublicData(70);
                if (result >= 32768)
                {
                    result = result - 65536;
                }
                return ((Int16)result);
            }
            else
            {
                return 2500;
            }
        }

        public void hardwareReset(bool waitForResponse = true)
        {
            if (waitForResponse)
            {
                sendPacketNoResponse("ReSeT!#*");
            }
        }

        public void pinMode(byte pin, byte mode)
        {
            pinMode(pin, mode, false, false);
        }

        public void pinMode(byte pin, byte mode, bool pullDown, bool openDrain)
        {
            if (pin >= WOMBAT_MAXIMUM_PINS)
            {
                return;
            }
            _pullDown[pin] = pullDown;
            _openDrain[pin] = openDrain;
            _pinmode[pin] = mode;
            configureDigitalPin(pin, (byte)(_highLow[pin] ? 1 : 0));
        }

        public void digitalWrite(byte pin, byte val)
        {
            _highLow[pin] = val > 0;
            configureDigitalPin(pin, val);
        }


        public int digitalRead(byte pin)
        {
            if (readPublicData(pin) > 0)
            {
                return (1);
            }
            else
            {
                return (0);
            }
        }

        public int analogRead(byte pin)
        {
            byte[] tx = { 200, pin, (byte)SerialWombatPinModes.PIN_MODE_ANALOGINPUT, 0, 0, 0, 0, 0 };
            byte[] rx;
            sendPacket(tx, out rx);
            return (readPublicData(pin) >> 6); // Scale from 16 bit value to 10 bit value.
        }

        public void analogWrite(byte pin, int val)
        {
            byte dutyCycleLow = 0;
            if (val == 255)
            {
                dutyCycleLow = 255;
            }
            byte[] tx = { (byte)SerialWombatCommands.CONFIGURE_PIN_MODE0, pin, (byte)SerialWombatPinModes.PIN_MODE_PWM, pin, dutyCycleLow, (byte)val, 0, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
        }

        public bool queryVersion()
        {
            byte[] rx;
            int receivedBytes = sendPacket("V", out rx);
            if (rx[0] == 'V' && (rx[1] == 'S' || rx[1] == 'B'))
            {
                model[0] = rx[1];
                model[1] = rx[2];
                model[2] = rx[3];

                fwVersion[0] = rx[5];
                fwVersion[1] = rx[6];
                fwVersion[2] = rx[7];

                inBoot = (rx[1] == 'B');
                return (true);
            }
            return (false);
        }

        public UInt32 readFramesExecuted()
        {
            byte[] tx = { 0x81, 67, 68, 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
            UInt32 returnval = rx[2] + (((UInt32)rx[3]) << 8) + (((UInt32)rx[4]) << 16) + (((UInt32)rx[5]) << 24);
            return (returnval);
        }

        public UInt16 readOverflowFrames()
        {
            return readPublicData(69);
        }

        public void jumpToBoot()
        {
            sendPacket("BoOtLoAd");
        }

        public byte readRamAddress(UInt16 address)
        {
            byte[] tx = { 0xA0, (byte)(address & 0xFF), (byte)(address >> 8), 0x55, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
            return (rx[3]);
        }

        public void writeRamAddress(UInt16 address, byte value)
        {
            byte[] tx = { 0xA3, (byte)(address & 0xFF), (byte)(address >> 8), 0, 0, value, 0x55, 0x55 };
            sendPacket(tx);
        }

        public UInt32 readFlashAddress(UInt32 address, bool isWordAddress = false)
        {
            if (!isWordAddress  && isSW18())
            {
                address /= 2; // For Serial Wombat 18AB
            }
            byte[] tx = { 0xA1, (byte)(address & 0xFF), (byte)(address >> 8), (byte)((address >> 16) & 0xFF), (byte)((address >> 24) & 0xFF), 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
            return (UInt32)(rx[4] + (rx[5] << 8) + (rx[6] << 16) + (rx[7] << 24));
        }

        public void sleep()
        {
            sendPacket("SlEeP!E*");
            _asleep = true;
        }

        public void wake()
        {

            sendPacket("!!!!!!!!");
        }

        public bool isSW18()
        {
            return (model[1] == '1' && model[2] == '8');
        }

        public bool isSW08()
        {
            return (model[1] == '0' && model[2] == '8' );
        }
        public bool isSW08B()
        {
            return (model[1] == '0' && model[2] == '8' && model[3] == 'B');
        }

        public bool isSW08C()
        {
            return (model[1] == '0' && model[2] == '8' && model[3] == 'C');
        }

        /*!
	@brief Returns true if startup commands have been configured in the Serial Wombat chip.

	For the Serial Wombat 8B this checks flash addresses 0x4FF0 through 0x4FFB.
	If any byte in that range is not 0xFF, startup commands are considered configured.

	@return true if startup commands are configured, false otherwise.
	*/
        public bool isConfiguredWithStartupCommands()
        {
            if (isSW08B())
            {
                for (UInt32 address = 0x08003F00; address < 0x08003FC0; address += 4)
                {
                    UInt32 flashData = readFlashAddress(address);
                    if (flashData != 0xFFFFFFFF)
                    {
                        return true;
                    }
                }
                return false;
            }
            else if (isSW18())
            {
                // TODO: Implement startup command detection for Serial Wombat 18AB.
                return false;
            }
            return false;
        }
        public void eraseFlashPage(UInt32 address)
        {
            byte[] tx = { 0xA4, 0, (byte)(address & 0xFF), (byte)(address >> 8), (byte)((address >> 16) & 0xFF), (byte)((address >> 24) & 0xFF) };
            sendPacket(tx);
        }

        public void writeFlashRow(UInt32 address)
        {
            byte[] tx = { 0xA4, 1, (byte)(address & 0xFF), (byte)(address >> 8), (byte)((address >> 16) & 0xFF), (byte)((address >> 24) & 0xFF) };
            sendPacket(tx);
        }
        public void flashWriteEnableSW8C()
        {
            byte[] tx = { 0xA4, 4, 0xAB,0x55,0x55,0x55,0x55,0x55 };
            sendPacket(tx);
        }

        public void setThroughputPin(byte pin)
        {
            byte[] tx = { 200, pin, 21, 0x55, 0x55, 0x55, 0x55, 0x55 };
            sendPacket(tx);
        }

        public byte find()
        {/*
			for (int i2cAddress = 0x68; i2cAddress <= 0x6F; ++i2cAddress)
			{
				Wire.beginTransmission(i2cAddress);
				int error = Wire.endTransmission();


				if (error == 0)
				{
					byte tx[8] = { 'V', 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
					byte rx[8];
					Wire.beginTransmission(i2cAddress);
					Wire.write(tx, 8);
					Wire.endTransmission();
					Wire.requestFrom((byte)i2cAddress, (byte)8);

					int count = 0;
					while (Wire.available() && count < 8)
					{
						rx[count] = Wire.read();
						++count;
					}
					if (count == 8)
					{
						if (rx[0] = 'V' && rx[1] == 'S')
						{
							return (i2cAddress); // Found one.
						}
					}
				}
			}
			*/
            return (0);  // Didn't find one.
        }
        public int readUserBuffer(UInt16 index, byte[] buffer, UInt16 count)
        {
            UInt16 bytesRead = 0;
            while (bytesRead < count)
            {
                byte[] tx = { (byte)SerialWombatCommands.COMMAND_BINARY_READ_USER_BUFFER, (byte)(index & 0xFF), (byte)(index >> 8), 0x55, 0x55, 0x55, 0x55, 0x55 };
                byte[] rx;
                Int16 result = sendPacket(tx, out rx);
                if (result >= 0)
                {
                    for (int i = 1; i < 8; ++i)
                    {
                        buffer[bytesRead] = rx[i];
                        ++bytesRead;
                        ++index;
                        if (bytesRead >= count)
                        {
                            break;
                        }
                    }
                }
                else
                {
                    return (bytesRead);
                }
            }
            return (bytesRead);
        }
        /*
            void registerErrorHandler(SerialWombatErrorHandler_t handler)
{
                errorHandler = handler;
            }
        */
        public void configureDigitalPin(byte pin, byte highLow)
        {
            byte[] tx = { 200, pin, 0, 0, 0, 0, 0, 0x55 };
            byte[] rx;
            _highLow[pin] = highLow > 0;
            switch (_pinmode[pin])
            {
                case 0: // Arduino input
                    {
                        tx[3] = 2; //Input
                    }
                    break;
                case 1:
                    {
                        if (_highLow[pin])
                        {
                            tx[3] = 1; //Output
                        }
                        else
                        {
                            tx[3] = 0;
                        }

                    }
                    break;
                case 2:
                    {
                        tx[3] = 2; //Input
                        tx[4] = 1; //Pullup on
                    }
                    break;
                default:
                    {
                        return;
                    }
            }
            tx[6] = _openDrain[pin] ? (byte)1 : (byte)0;
            tx[5] = _pullDown[pin] ? (byte)1 : (byte)0;
            sendPacket(tx, out rx);
        }


        public UInt16 readPublicData(SerialWombatDataSources ds)
        {
            return (readPublicData((byte)ds));
        }
        public UInt16 readPublicData(byte pin)
        {
            byte[] tx = { 0x81, pin, 255, 255, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);

            for (int retry = 0; retry < 5; ++retry)  // Added code to help with multithreading
            {
                if (rx[1] != pin)
                {
                    if (IsSerial)
                    {
                        Serial.Port.DiscardInBuffer();
                    }
                    //TODO Flush TCP?
                    
                }
                else
                {
                    break;
                }
                sendPacket(tx, out rx);
            }
            UInt16 result = (UInt16)(rx[2] + (UInt16)rx[3] * 256);
            return result;
        }

        public UInt16 writePublicData(byte pin, UInt16 value)
        {
            byte[] tx = { 0x82, pin, (byte)(value & 0xFF), (byte)(value >> 8), 255, 0x55, 0x55, 0x55 };
            byte[] rx;
            sendPacket(tx, out rx);
            return ((UInt16)(rx[2] + rx[3] * 256));
        }

        public Int16 writeUserBuffer(UInt16 address, byte[] buffer, UInt16 count)
        {
            UInt16 bytesSent = 0;
            if (count == 0)
            {
                return 0;
            }

            { // Send first packet of up to 4 bytes
                UInt16 bytesToSend = 4;
                if (count < 4)
                {
                    bytesToSend = count;
                    count = 0;
                }
                else
                {
                    count -= 4;
                }

                byte[] tx = { 0x84, (byte)(address & 0xFF), (byte)(address >> 8), (byte)bytesToSend, 0x55, 0x55, 0x55, 0x55 };
                byte[] rx;

                byte i;
                for (i = 0; i < bytesToSend; ++i)
                {
                    tx[4 + i] = buffer[i];
                }
                int result = sendPacket(tx, out rx);
                if (rx[0] == 'E')
                {
                    return ((Int16)result);
                }
                bytesSent = bytesToSend;
            }
            while (count >= 7)  // Continue sending
            {

                count -= 7;
                byte[] tx = { 0x85, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
                byte[] rx;
                byte i;
                for (i = 0; i < 7; ++i)
                {
                    tx[1 + i] = buffer[bytesSent + i];
                }
                int result = sendPacket(tx, out rx);
                if (rx[0] == 'E')
                {
                    return ((Int16)result);
                }
                bytesSent += 7;
            }
            while (count > 0)
            {
                { // Send first packet of up to 4 bytes
                    byte bytesToSend = 4;
                    if (count < 4)
                    {
                        bytesToSend = (byte)count;
                        count = 0;
                    }
                    else
                    {
                        count -= 4;
                    }

                    byte[] tx = { 0x84, (byte)((address + bytesSent) & 0xFF), (byte)((address + bytesSent) >> 8), (byte)bytesToSend, 0x55, 0x55, 0x55, 0x55 };
                    byte[] rx;

                    byte i;
                    for (i = 0; i < bytesToSend; ++i)
                    {
                        tx[4 + i] = buffer[i + bytesSent];
                    }
                    int result = sendPacket(tx, out rx);
                    if (rx[0] == 'E')
                    {
                        return ((Int16)result);
                    }
                    bytesSent += bytesToSend;
                }

            }
            return ((Int16)bytesSent);



        }

        public Int16 StartCommandCapture()
        {
            byte[] tx = { (byte)SerialWombatCommands.COMMAND_CAPTURE_STARTUP_SEQUENCE, 0,(byte)'C',(byte)'A',
            (byte)'P',(byte)'T',(byte)'U', (byte)'R'};
            return sendPacket(tx);
        }

        public Int16 StopCommandCapture()
        {
            byte[] tx = { (byte)SerialWombatCommands.COMMAND_CAPTURE_STARTUP_SEQUENCE, 1,(byte)'C',(byte)'A',
            (byte)'P',(byte)'T',(byte)'U', (byte)'R'};
            return sendPacket(tx);
        }

        public Int16 StoreCommandCapture()
        {
            byte[] tx = { (byte)SerialWombatCommands.COMMAND_CAPTURE_STARTUP_SEQUENCE, 2,(byte)'C',(byte)'A',
            (byte)'P',(byte)'T',(byte)'U', (byte)'R'};
            return sendPacket(tx);
        }



        public SerialWombatModel ModelEnum
        {
            get
            {
                if (version[0] == 'S' &&
                 version[1] == '1' &&
                  version[2] == '8' &&
                  (version[3] == 'A' || version[3] == 'B'))
                {
                    return SerialWombatModel.SerialWombat18AB;

                }
                else if (version[0] == 'S' &&
                 version[1] == '0' &&
                  version[2] == '8' && version[3] == 'B')
                {
                    return SerialWombatModel.SerialWombat8B;
                }
                else if (version[0] == 'S' &&
                version[1] == '0' &&
                 version[2] == '8' && version[3] == 'C')
                {
                    return SerialWombatModel.SerialWombat8C;
                }
                else
                {

                    return (SerialWombatModel.SerialWombat18AB);
                }
            }

        }

        public Int16 echo(byte[] tx, out byte[] rx)
        {
            byte[] tx2 = new byte[8];
            tx.CopyTo(tx2, 1);
            tx2[0] = (byte)'!';
            byte[] rx2;
            Int16 result = sendPacket(tx2, out rx2);
            if (result >= 0)
            {
                rx = rx2.Skip(1).ToArray();

            }
            else
            {
                rx = null;
            }
            return (result);

        }

        public byte[] readPinStateMachineBytes(byte pin, UInt16 count)
        {

            byte[] tx = { 0xB5, 0, pin, 0, 0x55, 0x55, 0x55, 0x55 };
            byte[] rx;
            byte[] output = new byte[count];
            UInt16 received = 0;
            while (received < count)
            {
                sendPacket(tx, out rx);
                for (int i = 0; i < 7 && received < count; ++i)
                {

                    output[received] = rx[i + 1];
                    ++received;
                }
                tx[3] += 7;
            }
            return (output);
        }

        public delegate void SendDelegate(SerialWombatPacket sent, SerialWombatPacket received, byte i2CAddress);
        public List<SendDelegate> SendDelegates = new List<SendDelegate>();


        int writeUserBuffer(UInt16 index, string s)
        {
            return writeUserBuffer(index, Encoding.ASCII.GetBytes(s), (UInt16)s.Length);
        }



        public Int16 enable2ndCommandInterface(bool enabled)
        {
            byte[] tx = { 0xA6, 0, 0xB2, 0xA5, 0x61, 0x73, 0xF8, 0xA2 };
            if (enabled)
            {
                tx[1] = 1;
            }
            return sendPacket(tx);
        }

        public UInt16 returnErrorCode(byte[] rx)
        {
            int result = rx[1] - (byte)'0';
            result *= 10;
            result += rx[2] - '0';
            result *= 10;
            result += rx[3] - '0';
            result *= 10;
            result += rx[4] - '0';
            result *= 10;
            result += rx[5] - '0';
            return ((UInt16)result);
        }

        public Int16 echo(byte[] data, byte count)
        {
            byte[] tx = Encoding.ASCII.GetBytes("!UUUUUUU");
            for (int i = 0; i < 7 && i < count; ++i)
            {
                tx[i + 1] = (byte)data[i];
            }
            return sendPacket(tx);
        }

        public Int16 echo(string data)
        {
            int length = data.Length;
            byte[] tx = Encoding.ASCII.GetBytes("!UUUUUUU");
            for (int i = 0; i < 7 && i < length; ++i)
            {
                tx[i + 1] = Encoding.ASCII.GetBytes(data)[i];
            }
            return sendPacket(tx);
        }

        public UInt32 readBirthday()
        {
            if (isSW18())
            {
                UInt32 birthday = (readFlashAddress(0x2A00C, true) >> 8) & 0xFF;
                birthday *= 100;
                birthday += (readFlashAddress(0x2A00C, true)) & 0xFF;
                birthday *= 100;
                birthday += readFlashAddress(0x2A00E, true) & 0xFF;
                birthday *= 100;
                birthday += readFlashAddress(0x2A010, true) & 0xFF;
                return (birthday);
            }
            return 0;
        }

        public Int16 readBrand(out String data)
        {
            byte length = 0;
            data = "";
            if (isSW18())
            {
                for (int i = 0; i < 32; ++i)
                {
                    UInt32 val = readFlashAddress((UInt32)(0x2A020 + i * 2), true);
                    if ((val & 0xFF) != 0xFF)
                    {
                        data.Append((char)(val & 0xFF));
                        ++length;
                    }
                    else
                    {

                        return (length);
                    }
                }
                return (length);
            }

            return 0;
        }




        // Stuff to simulate Arduino environment
        DateTime startTime = DateTime.Now;

        public UInt32 millis()
        {
            return ((UInt32)(DateTime.Now - startTime).TotalMilliseconds);
        }

        void delay(UInt32 ms)
        {
            Thread.Sleep((int)ms);
        }

        public int[] inputPins
        {
            get
            {
                if (isSW18())
                {
                    int[] ints = new int[20];
                    for (int i = 0; i < 20; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);
                }
                else if (isSW08())
                {
                    int[] ints = new int[8];
                    for (int i = 0; i < 8; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);

                }
                else
                {
                    int[] ints = new int[4];
                    for (int i = 0; i < 4; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);
                }
            }
        }
        public int[] outputPins
        {
            get
            {
                if (isSW18())
                {
                    int[] ints = new int[20];
                    for (int i = 0; i < 20; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);
                }
                else if (isSW08())
                {
                    int[] ints = new int[8];
                    for (int i = 0; i < 8; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);

                }
                else
                {
                    int[] ints = { 1, 2, 3 };
                    return (ints);
                }
            }
        }
        public int[] enhancedPerformanceInputPins
        {
            get
            {
                if (isSW18())
                {
                    int[] ints = { 0, 1, 2, 3, 4, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 };
                    return (ints);
                }
                else if (isSW08())
                {
                    int[] ints = new int[8];
                    for (int i = 0; i < 8; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);

                }
                else
                {
                    int[] ints = { 0, 1, 2, 3 };
                    return (ints);
                }
            }
        }
        public int[] enhancedPerformanceOutputPins
        {
            get
            {
                if (isSW18())
                {
                    int[] ints = { 0, 1, 2, 3, 4, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19 };
                    return (ints);
                }
                else if (isSW08())
                {
                    int[] ints = new int[8];
                    for (int i = 0; i < 8; ++i)
                    {
                        ints[i] = i;
                    }
                    return (ints);

                }
                else
                {
                    int[] ints = { 1, 2, 3 };
                    return (ints);
                }
            }
        }

        public int[] AnalogPins
        {
            get
            {
                if (isSW18())
                {
                    int[] ints = { 0, 1, 2, 3, 4, 16, 17, 18, 19 };
                    return (ints);
                }
                else
                {
                    int[] ints = { 1, 2, 3 };
                    return (ints);
                }
            }
        }

        public int[] AvailablePins(SerialWombatPinType pinType)
        {
            switch (pinType)
            {
                case SerialWombatPinType.SerialWombatPin:
                case SerialWombatPinType.InputPin:
                default:
                    return (inputPins);

                case SerialWombatPinType.OutputPin:
                    return (outputPins);

                case SerialWombatPinType.EnhancedPerformanceInputPin:
                    return (enhancedPerformanceInputPins);

                case SerialWombatPinType.EnhancedPerformanceOutputPin:
                    return (enhancedPerformanceOutputPins);

                case SerialWombatPinType.AnalogPin:
                    return (AnalogPins);
            }
        }

        /// <summary>
        /// Latest firmware value expected by this version of the library for SW18AB devices.
        /// </summary>
        public const uint SW18AB_LATEST_FIRMWARE = 226;

        /// <summary>
        /// Latest firmware value expected by this version of the library for SW08B devices.
        /// </summary>
        public const uint SW08B_LATEST_FIRMWARE = 226;

        /// <summary>
        /// Latest firmware value expected by this version of the library for SW4B devices.
        /// </summary>
        public const uint SW4B_LATEST_FIRMWARE = 203;

        /// <summary>
        /// Optional callback invoked when a protocol error is reported by the Serial Wombat.
        /// </summary>
        private SerialWombatErrorHandler? _errorHandler = null;

        /// <summary>
        /// Registers an error handler that is called when a protocol error is returned by the Serial Wombat.
        /// </summary>
        /// <param name="handler">Callback to invoke when a protocol error occurs.</param>
        public void RegisterErrorHandler(SerialWombatErrorHandler handler)
        {
            _errorHandler = handler;
        }

        /// <summary>
        /// Returns true if the instance received a model number corresponding to the Serial Wombat 04 series.
        /// </summary>
        /// <returns>True for SW04 devices; otherwise false.</returns>
        public bool IsSW04()
        {
            return model != null &&
                   model.Length >= 3 &&
                   model[1] == (byte)'0' &&
                   model[2] == (byte)'4';
        }

        /// <summary>
        /// Checks whether the firmware matches the version expected by this library.
        /// </summary>
        /// <returns>
        /// True if the chip firmware matches the expected version for the detected model;
        /// otherwise false.
        /// </returns>
        public bool IsLatestFirmware()
        {
            uint v = readVersion_uint32();

            if (isSW18())
            {
                return v == SW18AB_LATEST_FIRMWARE;
            }
            else if (isSW08())
            {
                return v == SW08B_LATEST_FIRMWARE;
            }
            else
            {
                return v == SW4B_LATEST_FIRMWARE;
            }
        }



        public bool verifySW08BConfigurationBits()
        {
            if (isSW08B())
            {
                UInt32 configBits = readFlashAddress(0x1FFFF800);
                return ((configBits & 0x00FF0000) == 0xFF0000);
                
            }
            //TODO Check SW08C

            return true;
        }

        /// <summary>
        /// Sends the pin threshold poll command and returns the 32-bit comparison bitmap.
        /// </summary>
        /// <param name="threshold">Threshold to compare against. Default is 0.</param>
        /// <returns>A 32-bit comparison result returned by the Serial Wombat.</returns>
        public uint ComparePublicDataToThreshold(ushort threshold = 0)
        {
            byte[] tx =
            {
                (byte)SerialWombatCommands.COMMAND_BINARY_PIN_POLL_THRESHOLD,
                (byte)(threshold & 0xFF),
                (byte)(threshold >> 8),
                0x55,
                0x55,
                0x55,
                0x55,
                0x55
            };

            byte[] rx;
            sendPacket(tx, out rx);

            return (uint)(
                rx[1] |
                (rx[2] << 8) |
                (rx[3] << 16) |
                (rx[4] << 24));
        }

        /// <summary>
        /// Returns the last Serial Wombat command that produced a protocol error.
        /// </summary>
        /// <param name="cmd">
        /// Output buffer that receives the 8-byte command which caused the last protocol error.
        /// </param>
        /// <returns>
        /// The last error code reported by the chip, or the negative sendPacket result if the read fails.
        /// </returns>
        public short ReadLastErrorCommand(byte[] cmd)
        {
            if (cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }

            if (cmd.Length < 8)
            {
                throw new ArgumentException("cmd must be at least 8 bytes long.", nameof(cmd));
            }

            byte[] tx =
            {
                (byte)SerialWombatCommands.COMMAND_READ_LAST_ERROR_PACKET,
                0,
                0x55,
                0x55,
                0x55,
                0x55,
                0x55,
                0x55
            };

            byte[] rx;
            short result = sendPacket(tx, out rx);
            if (result >= 0)
            {
                for (int i = 1; i < 8; ++i)
                {
                    cmd[i - 1] = rx[i];
                }
            }
            else
            {
                return result;
            }

            tx[1] = 7;
            result = sendPacket(tx, out rx);
            if (result >= 0)
            {
                cmd[7] = rx[1];
            }
            else
            {
                return result;
            }

            return lastErrorCode;
        }

        /// <summary>
        /// Shuts down a Serial Wombat 4B chip, reducing power consumption.
        /// </summary>
        /// <remarks>
        /// This command does not run any shutdown routine. Outputs may retain their logic levels
        /// while the device remains asleep.
        /// </remarks>
        public void Sleep4B()
        {
            byte[] tx =
            {
                (byte)'S',
                (byte)'l',
                (byte)'E',
                (byte)'e',
                (byte)'P',
                (byte)'!',
                (byte)'#',
                (byte)'*'
            };

            sendPacket(tx);
            _asleep = true;
        }

        /// <summary>
        /// Shuts down a Serial Wombat 8B chip, reducing power consumption.
        /// </summary>
        /// <param name="delayMS">
        /// Delay in milliseconds before sleep. This allows additional I2C traffic before the device actually sleeps.
        /// </param>
        /// <remarks>
        /// The chip resets after waking up and must be reinitialized.
        /// </remarks>
        public void Sleep8B(ushort delayMS)
        {
            byte[] tx =
            {
                (byte)'S',
                (byte)'l',
                (byte)'E',
                (byte)'e',
                (byte)'P',
                (byte)'!',
                (byte)(delayMS & 0xFF),
                (byte)(delayMS >> 8)
            };

            sendPacket(tx);
            _asleep = true;
        }

        /// <summary>
        /// Checks whether a specific pin mode is supported by the firmware in the Serial Wombat chip.
        /// </summary>
        /// <param name="pinMode">The pin mode to check.</param>
        /// <returns>True if supported; otherwise false.</returns>
        public bool IsPinModeSupported(int pinMode)
        {
            return IsPinModeSupported((SerialWombatPinModes)pinMode);
        }

        /// <summary>
        /// Checks whether a specific pin mode is supported by the firmware in the Serial Wombat chip.
        /// </summary>
        /// <param name="pinMode">The pin mode to check.</param>
        /// <returns>True if supported; otherwise false.</returns>
        public bool IsPinModeSupported(SerialWombatPinModes pinMode)
        {
            if (IsSW04())
            {
                switch (pinMode)
                {
                    case SerialWombatPinModes.PIN_MODE_DIGITALIO:
                    case SerialWombatPinModes.PIN_MODE_ANALOGINPUT:
                    case SerialWombatPinModes.PIN_MODE_CONTROLLED:
                    case SerialWombatPinModes.PIN_MODE_SERVO:
                    case SerialWombatPinModes.PIN_MODE_PWM:
                    case SerialWombatPinModes.PIN_MODE_DEBOUNCED_INPUT:
                    case SerialWombatPinModes.PIN_MODE_QUADRATUREENCODER:
                    case SerialWombatPinModes.PIN_MODE_WATCHDOG:
                    case SerialWombatPinModes.PIN_MODE_PULSETIMER:
                    case SerialWombatPinModes.PIN_MODE_PROTECTED_OUTPUT:
                        return true;

                    default:
                        return false;
                }
            }

            byte[] tx =
            {
                (byte)SerialWombatCommands.CONFIGURE_CHANNEL_MODE_CHECK_MODE_SUPPORTED,
                1,
                (byte)pinMode,
                0x55,
                0x55,
                0x55,
                0x55,
                0x55
            };

            short returnVal = sendPacket(tx);
            returnVal *= -1;

            return returnVal != (short)SW_ERROR_t.SW_ERROR_UNKNOWN_PIN_MODE;
        }

        /// <summary>
        /// Sends a small oscillator frequency adjustment command to the Serial Wombat.
        /// </summary>
        /// <param name="adjustment">
        /// Signed adjustment value. Positive values speed up the oscillator; negative values slow it down.
        /// </param>
        /// <returns>Result from sendPacket.</returns>
        public short AdjustFrequency(int adjustment)
        {
            byte[] tx =
            {
                (byte)SerialWombatCommands.COMMAND_ADJUST_FREQUENCY,
                (byte)(adjustment & 0xFF),
                (byte)((adjustment >> 8) & 0xFF),
                (byte)((adjustment >> 16) & 0xFF),
                (byte)((adjustment >> 24) & 0xFF),
                0x55,
                0x55,
                0x55
            };

            return sendPacket(tx);
        }
        public UInt32 storedCommandPacketsStartAddress
        {
            get
            {
                if (isSW08B())
                {
                    return 0x08003F00;
                }
                if (isSW08C())
                {
                    return 0x0800EC00;
                }
                if (isSW18())
                {
                    return 0x27000 * 2;
                }
                return 0xFFFFFFFF;
            }
        }

        public UInt32 storedCommandPacketsEndAddress
        {
            get
            {
                if (isSW08B())
                {
                    return 0x08003FC0;
                }
                if (isSW08C())
                {
                    return 0x800F000;
                }
                if (isSW18())
                {
                    return 0x27800 * 2;
                }
                return 0xFFFFFFFF;
            }
        }

        public int StoredCommandsFlashBytesPerPacket
        {
            get
            {
                if (isSW18())
                {
                    return 12;
                }
                return 8;
            }
            }
        public int maximumNumberOfStoredCommandPackets
        {
            get
            {
                    return((int)(storedCommandPacketsEndAddress - storedCommandPacketsStartAddress) / StoredCommandsFlashBytesPerPacket);
            }
        
        }

        public SerialWombatPacket readStartupCommand(int commandIndex)
        {
            if (commandIndex >= maximumNumberOfStoredCommandPackets)
            {
                return null;
            }
            SerialWombatPacket p = new SerialWombatPacket(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF });
            UInt32 address = (UInt32)(storedCommandPacketsStartAddress + commandIndex * StoredCommandsFlashBytesPerPacket);
            if (isSW08())
            {
                
                p.SetUInt32(readFlashAddress(address), 0);
                p.SetUInt32(readFlashAddress(address + 4), 4);
            }
            if (isSW18())
            {
                UInt32 data = readFlashAddress(address);  // Byte address
                p.SetUInt32(data, 0);
                data = readFlashAddress(address + 4);
                p.SetUInt32(data, 3);
                data = readFlashAddress(address + 4);
                p.SetUInt16(((UInt16)(data & 0xFFFF)), 3);
            }
            return p;


        }

        /// <summary>
        /// Helper invoked internally when a protocol error is detected.
        /// </summary>
        /// <param name="positiveErrorCode">Positive Serial Wombat error code.</param>
        private void InvokeErrorHandler(ushort positiveErrorCode)
        {
            _errorHandler?.Invoke(positiveErrorCode, this);
        }
    }

    public enum SerialWombatPinType
    {
        SerialWombatPin,
        InputPin,
        OutputPin,
        EnhancedPerformanceInputPin,
        EnhancedPerformanceOutputPin,
        AnalogPin
    }
    public class ArduinoSerial
    {
        public SerialPort Port;
        public Semaphore Pool = new Semaphore(0, 1);
        public void begin(string portName, SerialWombatClassLibrary.SerialPortChipType chipType)
        {
            Port = new SerialPort(portName, 115200, Parity.None, 8, StopBits.One);
            if (chipType == SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_SAMD21)
            {
                Port.DtrEnable = true; // Added for compatibility with Seeeduino Xiao 
            }

            if (chipType == SerialWombatClassLibrary.SerialPortChipType.SEEDUINO_XIAO_ESP32)
            {
                Port.RtsEnable = true;
                Port.Handshake = Handshake.RequestToSend;
                Port.RtsEnable = false;
            }
            if (!Port.IsOpen)
            {
                Port.Open();
            }
            Port.ReadTimeout = 20;
            Port.Write("UUUUUUUU");
            int bytesToRead = Port.BytesToRead;
            while (bytesToRead > 0)
            {
                byte[] bytes = new byte[bytesToRead];
                Port.Read(bytes, 0, bytesToRead);
                bytesToRead = Port.BytesToRead;
            }
            Pool.Release(1);
        }

        public void setTimeout(int mS)
        {

        }

        public int write(byte[] tx, int count)
        {
            Port.Write(tx, 0, count);
            return (count);
        }

        public int readBytes(out byte[] rx, int count)
        {
            rx = new byte[] { 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55 };
            int i = 0;
            int retries = 0;
            DateTime start = DateTime.Now;
            while(Port.BytesToRead < count && (DateTime.Now - start).TotalMilliseconds < 20)
            {

            }
            if (Port.BytesToRead >= count)
            {
                Port.Read(rx, 0, count);
                i = count;
            }
            else
            {
                while (i < 8 && retries < 50)
                {
                    try
                    {
                        i += Port.Read(rx, i, 1);
                    }

                    catch
                    {
                        Thread.Sleep(20);
                        ++retries;
                    }
                }
            }
            return (i);
        }

        public int read()
        {
            try
            {
                return Port.ReadByte();
            }
            catch
            {
                return (-1);
            }
        }
    }

    public class SerialWombatPin
    {
        public SerialWombatChip _sw;
        protected byte _pin = 255;
        protected byte _pinMode = 0;

        public SerialWombatPin(SerialWombatChip serialWombatChip)
        {
            _sw = serialWombatChip;
        }

        public SerialWombatPin(SerialWombatPin pin)
        {
            _sw = pin._sw;
            _pin = pin._pin;
            _pinMode = pin._pinMode;
        }

        public SerialWombatPin(SerialWombatChip serialWombatChip, byte pin)
        {
            _sw = serialWombatChip;
            _pin = pin;
            _pinMode = 0;
        }

        /// \brief Read the 16 Bit public data associated with this pin 
        /// 
        /// Reads and returns the 16 bit value associated with this pin.
        /// \return 16 bit public data for this pin.
        public UInt16 readPublicData()
        {
            return _sw.readPublicData(_pin);
        }

        /// \brief Set pin to INPUT or OUTPUT
        /// 
        /// This method matches the Arduino Digital io pinMode command
        /// It should only be used on pins that have not been configured to a more
        /// sophisticated (e.g. debounce or servo) pin mode.  
        /// 
        /// \param mode Valid values are INPUT or OUTPUT as defined by arduino.  Do 
        /// not use SW_INPUT, SW_HIGH or SW_LOW here, as these have different meanings
        public void pinMode(byte mode)
        {
            _sw.pinMode(_pin, mode);
        }

        /// \brief Set pin to INPUT or OUTPUT, with options for pull Ups and open Drain settings
        /// 
        /// \param mode Valid values are INPUT, OUTPUT or INPUT_PULLUP as defined by arduino.  Do 
        /// not use SW_INPUT, SW_HIGH or SW_LOW here, as these have different meanings
        /// \param pullDown  If True, a weak pull down will be enabled on this pin (No effect on SW4A/SW4B)
        /// \param openDrain If True, output becomes openDrain output rather than push / pull
        public void pinMode(byte mode, bool pullDown, bool openDrain)
        {
            _sw.pinMode(_pin, mode, pullDown, openDrain);
        }

        /// \brief Set output pin High or Low
        /// 
        /// Before calling this function, the pin should be configured as an input or output with pinMode()
        /// \param pin The Serial Wombat pin to set.  Valid values for SW4A: 0-3  SW4B: 1-3
        /// \param val  Valid values are HIGH or LOW
        /// not use SW_INPUT, SW_HIGH or SW_LOW here, as these have different meanings
        public void digitalWrite(byte val)
        {
            _sw.digitalWrite(_pin, val);
        }

        /// \brief Reads the state of the Pin
        /// 
        /// This function is based on the pin's public data, not a raw reading.
        /// 
        /// \return Returns LOW if pin is low or public data is 0.  Returns HIGH if pin is high or public data is > 0
        public int digitalRead()
        {
            return (_sw.digitalRead(_pin));
        }


        /// \brief Write a 16 bit value to this pin
        /// \param value The 16 bit value to write
        public UInt16 writePublicData(UInt16 value)
        { return _sw.writePublicData(_pin, value); }

        public byte pin { get { return _pin; } }
        public byte swPinModeNumber { get { return _pinMode; } }

        public Int16 initPacketNoResponse(byte packetNumber,UInt16 param0,UInt16 param1)
        {
            byte[] tx = { (byte)(200 +packetNumber), _pin, _pinMode, (byte)(param0 & 0xFF), (byte)((param0 >> 8) & 0xFF), (byte)(param1 & 0xFF), (byte)((param1 >> 8) & 0xFF),0x55 };
            return (_sw.sendPacket(tx));
        }
        public Int16 initPacketNoResponse(byte packetNumber, byte param0, UInt16 param1 = 0x5555, UInt16 param2 = 0x5555)
        {
            byte[] tx = { (byte)(200 + packetNumber), _pin, _pinMode, param0, (byte)(param1 & 0xFF), (byte)((param1 >> 8) & 0xFF), (byte)(param2 & 0xFF), (byte)((param2 >> 8) & 0xFF)};
            return (_sw.sendPacket(tx));
        }

        public Int16 initPacketNoResponse(byte packetNumber, UInt16 param0, UInt16 param1, byte param3)
        {
            byte[] tx = { (byte)(200 + packetNumber), _pin, _pinMode, (byte)(param0 & 0xFF), (byte)((param0 >> 8) & 0xFF), (byte)(param1 & 0xFF), (byte)((param1 >> 8) & 0xFF), param3};
            return (_sw.sendPacket(tx));
        }

        public Int16 initPacketNoResponse(byte packetNumber, UInt32 param0)
        {
            byte[] tx = { (byte)(200 + packetNumber), _pin, _pinMode, (byte)(param0 & 0xFF), (byte)((param0 >> 8) & 0xFF), (byte)((param0 >> 16) & 0xFF), (byte)((param0 >> 24) & 0xFF), 0x55 };
            return (_sw.sendPacket(tx));
        }

        public Int16 enablePullup(bool enabled)
        {
            byte[] tx = { 0xB8, _pin,(byte)( enabled?1:0), 0x55, 0x55, 0x55, 0x55, 0x55 };
            return (_sw.sendPacket(tx));
        }
       
        public Int16 enablePulldown(bool enabled)
        {
            byte[] tx = { 0xB8, _pin, 0x55, (byte)(enabled ? 1 : 0), 0x55, 0x55, 0x55, 0x55};
            return (_sw.sendPacket(tx));
        }
      
        public Int16 enableOpenDrain(bool enabled)
        {
            byte[] tx = { 0xB8, _pin, 0x55,0x55, (byte)(enabled ? 1 : 0), 0x55, 0x55, 0x55};
            return (_sw.sendPacket(tx));
        }
       

        public Int16 forceDMA(bool enabled)
        {
            byte[] tx = { 0xB8, _pin, 0x55, 0x55, 0x55, (byte)(enabled ? 1 : 0), 0x55, 0x55 };
            return (_sw.sendPacket(tx));
        }

        
    }

    /// <summary>
    /// Tunes the oscillator on a Serial Wombat 18AB chip.
    /// </summary>
    /// <remarks>
    /// Call Update() periodically from the main loop. After at least 10 seconds have elapsed,
    /// the class compares host milliseconds to the Serial Wombat frame counter and nudges
    /// the oscillator slightly faster or slower.
    /// </remarks>
    public class SerialWombat18ABOscillatorTuner
    {
        private readonly SerialWombatChip _sw;
        private uint _lastMillis = 0;
        private uint _lastFrames = 0;

        /// <summary>
        /// Creates an oscillator tuner for the specified Serial Wombat chip.
        /// </summary>
        /// <param name="serialWombatChip">The Serial Wombat chip whose oscillator will be tuned.</param>
        public SerialWombat18ABOscillatorTuner(SerialWombatChip serialWombatChip)
        {
            _sw = serialWombatChip ?? throw new ArgumentNullException(nameof(serialWombatChip));
        }

        /// <summary>
        /// Call periodically to tune the SW18AB oscillator to the host-reported millisecond clock.
        /// </summary>
        public void update()
        {
            uint m = _sw.millis();

            if (_lastMillis == 0)
            {
                _lastMillis = m;
                _lastFrames = ReadStableFrameCount();
                return;
            }

            if ((m - _lastMillis) < 10000)
            {
                // Do nothing until at least 10 seconds have elapsed.
                return;
            }

            if (m < _lastMillis)
            {
                // Tick count wrapped.
                _lastMillis = 0;
                return;
            }

            uint diff = m - _lastMillis;
            uint frames = ReadStableFrameCount();
            uint framesDif = frames - _lastFrames;

            if (diff > framesDif)
            {
                // Running slow: increment oscillator adjustment by 1
                byte[] tx =
                {
                    (byte)SerialWombatCommands.COMMAND_ADJUST_FREQUENCY,
                    1, 0,   // increment count, little endian
                    0, 0,   // decrement count, little endian
                    0x55, 0x55, 0x55
                };
                _sw.sendPacket(tx);
            }
            else if (diff < framesDif)
            {
                // Running fast: decrement oscillator adjustment by 1
                byte[] tx =
                {
                    (byte)SerialWombatCommands.COMMAND_ADJUST_FREQUENCY,
                    0, 0,   // increment count, little endian
                    1, 0,   // decrement count, little endian
                    0x55, 0x55, 0x55
                };
                _sw.sendPacket(tx);
            }

            _lastMillis = m;
            _lastFrames = frames;
        }

        /// <summary>
        /// Reads the 32-bit frame counter in a stable way, avoiding a rollover mismatch
        /// between the MSW and LSW reads.
        /// </summary>
        /// <returns>The current 32-bit frame count.</returns>
        private uint ReadStableFrameCount()
        {
            uint frames = _sw.readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_FRAMES_RUN_MSW);
            ushort framesLsb = _sw.readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_FRAMES_RUN_LSW);

            if (frames != _sw.readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_FRAMES_RUN_MSW))
            {
                framesLsb = _sw.readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_FRAMES_RUN_LSW);
                frames = _sw.readPublicData(SerialWombatDataSources.SW_DATA_SOURCE_FRAMES_RUN_MSW);
            }

            frames <<= 16;
            frames += framesLsb;
            return frames;
        }
    }
}
namespace SerialWombatClassLibrary
{
    public enum SerialPortChipType
    {
        GENERIC = 0,
        SEEDUINO_XIAO_ESP32 = 1,
        SEEDUINO_XIAO_SAMD21 = 2,
    }
}

