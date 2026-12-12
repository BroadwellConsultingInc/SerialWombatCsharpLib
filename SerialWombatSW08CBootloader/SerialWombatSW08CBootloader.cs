namespace SerialWombatSW08BBootloader
{
    using System.Threading;
    using SerialWombat;
    using IntelHex;
    using System.Text;

    public class SerialWombatSW08CBootloaderClient
    {
#pragma warning disable CS8605 // Unboxing a possibly null value.

        /*
         * CH32V006 Serial Wombat 8B flash layout.
         *
         * Application image:        0x08000000 - 0x0800EBFF (0xEC00 bytes)
         * Image-valid magic:        0x0800EBFC = 0x20260904
         * Startup configuration:    0x0800EC00 - 0x0800EFFF (1 KiB)
         * Fast programming line:    256 bytes
         *
         * The bootloader erase command erases the sector containing the image
         * magic first, then erases the startup-configuration sector, then the
         * remainder of the application area.
         */
        public const UInt32 ApplicationFlashBaseAddress = 0x08000000;
        public const UInt32 ApplicationLength = 0x0000EC00;
        public const UInt32 FlashProgrammingLineSize = 0x00000100;
        public const UInt32 ApplicationImageMagicOffset = 0x0000EBFC;
        public const UInt32 ApplicationImageMagicAddress = ApplicationFlashBaseAddress + ApplicationImageMagicOffset;
        public const UInt32 ApplicationImageMagicValue = 0x20260904;

        public SerialWombatChip SerialWombatChip;
        public double PercentDone = 0;
        public bool Bootloading = false;
        public string status = "Not started";
        public string result = "Not completed";
        public bool reset = true;

        UInt32 baseAddr = 0;
        UInt32 length = ApplicationLength;
        HexData hexData;

        public SerialWombatSW08CBootloaderClient(SerialWombatChip serialWombatChip)
        {
            this.SerialWombatChip = serialWombatChip;
        }

        public void bootload(string hexFile, bool resetToBootloader = true)
        {
            Bootloading = true;
            reset = resetToBootloader;
            PercentDone = 0;
            status = "Not started";
            result = "Not completed";

            status = "Parsing Hex File";

            hexData = SerialWombat08CHexProcessor.readAndProcess(hexFile);
            Thread t = new Thread(threadfunc);
            t.Start();
        }

        public void bootload(StreamReader reader, bool resetToBootloader = true)
        {
            Bootloading = true;
            reset = resetToBootloader;
            PercentDone = 0;
            status = "Not started";
            result = "Not completed";

            status = "Parsing Hex File";

            hexData = loadFile(reader);

            Thread t = new Thread(threadfunc);
            t.Start();
        }

        private UInt32 GetExpectedFlashWord(UInt32 imageOffset)
        {
            return (UInt32)(
                (UInt32)(byte)hexData.Memory[imageOffset] |
                ((UInt32)(byte)hexData.Memory[imageOffset + 1] << 8) |
                ((UInt32)(byte)hexData.Memory[imageOffset + 2] << 16) |
                ((UInt32)(byte)hexData.Memory[imageOffset + 3] << 24));
        }

        private UInt32 ReadFlashWord(UInt32 absoluteAddress)
        {
            byte[] tx = {
                161,                    // COMMAND_BINARY_READ_FLASH
                0, 0, 0, 0,             // Address
                0x55, 0x55, 0x55
            };

            BitConverter.GetBytes(absoluteAddress).CopyTo(tx, 1);

            byte[] rx = new byte[8];
            SerialWombatChip.sendPacket(tx, out rx);

            return (UInt32)(
                rx[4] |
                ((UInt32)rx[5] << 8) |
                ((UInt32)rx[6] << 16) |
                ((UInt32)rx[7] << 24));
        }

        /*
         * COMMAND_BINARY_WRITE_FLASH subcommand 5.
         *
         * Request:
         *   A4 05 <32-bit absolute flash address, little endian> 00 00
         *
         * Response from a bootloader that supports this command:
         *   A4 85 <same 32-bit address> <16-bit erased-word count>
         *
         * The 0x85 response marker prevents an older bootloader from silently
         * echoing an unsupported subcommand-5 request and being mistaken for a
         * valid erased-word count.
         */
        private bool TryCountConsecutiveErasedFlashWords(UInt32 absoluteAddress, out UInt16 erasedWordCount)
        {
            byte[] tx = {
                164, 5,
                0, 0, 0, 0,             // Address
                0x00, 0x00
            };

            BitConverter.GetBytes(absoluteAddress).CopyTo(tx, 2);

            byte[] rx = new byte[8];
            SerialWombatChip.sendPacket(tx, out rx);

            erasedWordCount = 0;

            if (rx[0] != 164 || rx[1] != 0x85)
            {
                return false;
            }

            UInt32 echoedAddress = (UInt32)(
                rx[2] |
                ((UInt32)rx[3] << 8) |
                ((UInt32)rx[4] << 16) |
                ((UInt32)rx[5] << 24));

            if (echoedAddress != absoluteAddress)
            {
                return false;
            }

            erasedWordCount = (UInt16)(rx[6] | (rx[7] << 8));
            return true;
        }

        private UInt32 CountExpectedErasedWords(UInt32 imageOffset)
        {
            UInt32 count = 0;
            UInt32 endOffset = baseAddr + length;

            while ((imageOffset + count * 4 + 4) <= endOffset &&
                   GetExpectedFlashWord(imageOffset + count * 4) == 0xFFFFFFFF)
            {
                ++count;
            }

            return count;
        }

        void threadfunc()
        {
            Bootloading = true;
            SerialWombatChip.readVersion();
            if (!SerialWombatChip.inBoot && reset)
            {
                status = "Setting Jump to Boot";
                SerialWombatChip.jumpToBoot();
                Thread.Sleep(100);
                status = "Resetting...";
                SerialWombatChip.hardwareReset();
                Thread.Sleep(2000);
            }
            else
            {
                status = "Skipping reset...";
            }

            DateTime dateTime = DateTime.Now;
            Thread.Sleep(100);
            while (SerialWombatChip.Serial.read() >= 0) ;

            bool inboot = false;
            for (int i = 0; i < 10 && inboot == false; ++i)
            {
                SerialWombatChip.queryVersion();

                if (SerialWombatChip.model[0] == (byte)'B')
                {
                    inboot = true;
                }
                else
                {
                    Thread.Sleep(100);
                }
            }

            if (inboot == false)
            {
                Bootloading = false;
                result = "Failed to enter Boot Mode";
                Thread.Sleep(1000);
                return;
            }

            status = "In Boot Mode";

            /*
             * This check is retained from the CH32V003 downloader.  Its
             * implementation is in SerialWombatChip rather than this file.
             * The V006 option/configuration-bit expectations should be reviewed
             * separately before removing or changing this test.
             */
            if (SerialWombatChip.verifySW08BConfigurationBits() == false)
            {
                Bootloading = false;
                result = "Failed to verify SW08 configuration bits.  Check WCH programming check boxes and try again.";
                Thread.Sleep(1000);
                return;
            }

            status = "Erasing application and startup configuration";

            /*
             * Subcommand 0 is handled by the CH32V006 bootloader as a complete
             * application/startup-configuration erase.  The address argument is
             * ignored by that bootloader; 0 is retained for protocol compatibility.
             *
             * The bootloader erases the sector containing 0x0800EBFC FIRST so an
             * interrupted bootload cannot leave the previous image marked valid.
             */
            SerialWombatChip.eraseFlashPage(0);

            /*
             * The command is synchronous through sendPacket(), but retain a small
             * settling delay before beginning the first 256-byte buffer transfer.
             */
            Thread.Sleep(5000);

            UInt32 address;

            /*
             * Program one complete CH32V006 fast-programming line at a time.
             * 0xEC00 is exactly divisible by 0x100, so the final line starts at
             * offset 0xEB00 and contains the magic word at offset 0xEBFC.
             * Since programming proceeds in ascending address order, that image-valid
             * word is programmed only in the LAST flash line.
             */
            for (address = baseAddr; address < (baseAddr + length); address += FlashProgrammingLineSize)
            {
                byte[] page = new byte[(int)FlashProgrammingLineSize];

                for (int i = 0; i < (int)FlashProgrammingLineSize; ++i)
                {
                    page[i] = (byte)hexData.Memory[address + (UInt32)i];
                }

                bool dirty = false;
                for (int i = 0; i < (int)FlashProgrammingLineSize; ++i)
                {
                    dirty |= (page[i] != 0xFF);
                }

                if (dirty)
                {
                    Int16 bytesWritten = SerialWombatChip.writeUserBuffer(0, page, (UInt16)FlashProgrammingLineSize);
                    if (bytesWritten != FlashProgrammingLineSize)
                    {
                        Bootloading = false;
                        result = $"Failed loading bootloader RAM buffer at application offset 0x{address:X8}.  Wrote {bytesWritten} of {FlashProgrammingLineSize} bytes.";
                        status = result;
                        return;
                    }

                    SerialWombatChip.writeFlashRow(ApplicationFlashBaseAddress + address);
                    status = $"Programming address: 0x{ApplicationFlashBaseAddress + address:X8} / 0x{ApplicationFlashBaseAddress + length - 1:X8}";
                    Thread.Sleep(0);
                }
                else
                {
                    status = $"Skipping blank line 0x{ApplicationFlashBaseAddress + address:X8}";
                }

                /* Programming occupies the first half of the progress indication. */
                PercentDone = 0.5 * ((double)(address + FlashProgrammingLineSize - baseAddr) / length);
            }

            /*
             * Verify step.
             *
             * Non-erased words are verified with the existing four-byte flash
             * read command.  When the expected image word is 0xFFFFFFFF, use
             * COMMAND_BINARY_WRITE_FLASH subcommand 5 to ask the bootloader how
             * many consecutive erased words are present.  This can verify a large
             * sparse region with a single 8-byte Serial Wombat transaction.
             */
            bool mismatch = false;
            UInt32 firstMismatchAddress = 0;
            UInt32 verifyOffset = baseAddr;
            UInt32 verifyEndOffset = baseAddr + length;

            while (verifyOffset < verifyEndOffset)
            {
                UInt32 absoluteAddress = ApplicationFlashBaseAddress + verifyOffset;
                UInt32 expectedWord = GetExpectedFlashWord(verifyOffset);

                if ( false && expectedWord == 0xFFFFFFFF)  //TODO - This may be failing on ESP32 due to clock stretching
                {
                    UInt32 expectedErasedWords = CountExpectedErasedWords(verifyOffset);
                    UInt16 actualErasedWords;

                    if (!TryCountConsecutiveErasedFlashWords(absoluteAddress, out actualErasedWords))
                    {
                        Bootloading = false;
                        result = $"Bootloader did not return a valid subcommand-5 erased-flash response at 0x{absoluteAddress:X8}.";
                        status = result;
                        return;
                    }

                    UInt32 maximumPossibleErasedWords = (verifyEndOffset - verifyOffset) / 4;
                    if ((UInt32)actualErasedWords > maximumPossibleErasedWords)
                    {
                        Bootloading = false;
                        result = $"Bootloader returned invalid erased-word count {actualErasedWords} at 0x{absoluteAddress:X8}.";
                        status = result;
                        return;
                    }

                    status = $"Verifying erased flash at 0x{absoluteAddress:X8}: expected {expectedErasedWords} erased words";

                    if ((UInt32)actualErasedWords < expectedErasedWords)
                    {
                        /*
                         * The first non-0xFFFFFFFF word returned by the device is
                         * exactly the first mismatch in this expected erased run.
                         */
                        firstMismatchAddress = absoluteAddress + ((UInt32)actualErasedWords * 4);
                        mismatch = true;
                        break;
                    }

                    /*
                     * The device may report more erased words than the image
                     * expects.  Advance only through the image's erased run,
                     * because the next expected word may contain programmed data.
                     */
                    verifyOffset += expectedErasedWords * 4;
                }
                else
                {
                    UInt32 actualWord = ReadFlashWord(absoluteAddress);
                    status = $"Verifying address 0x{absoluteAddress:X8}";

                    if (actualWord != expectedWord)
                    {
                        /*
                         * Preserve byte-level mismatch reporting even though the
                         * normal flash-read command returns a 32-bit word.
                         */
                        for (int byteIndex = 0; byteIndex < 4; ++byteIndex)
                        {
                            byte expectedByte = (byte)(expectedWord >> (byteIndex * 8));
                            byte actualByte = (byte)(actualWord >> (byteIndex * 8));

                            if (expectedByte != actualByte)
                            {
                                firstMismatchAddress = absoluteAddress + (UInt32)byteIndex;
                                break;
                            }
                        }

                        mismatch = true;
                        break;
                    }

                    verifyOffset += 4;
                }

                /* Verification occupies the second half of the progress indication. */
                PercentDone = 0.5 + 0.5 * ((double)(verifyOffset - baseAddr) / length);
            }

            if (mismatch)
            {
                Bootloading = false;
                result = $"Programming verify failed. First mismatch at 0x{firstMismatchAddress:X8}";
                status = result;
                return;
            }

            /*
             * Subcommand 4 requests a reset/start in USER mode.  At this point the
             * final 256-byte line, including 0x20260904 at 0x0800EBFC, has also
             * passed verification.
             */
            byte[] resetTx = { 164, 4, 0, 0, 0, 0, 0, 0 };
            SerialWombatChip.sendPacket(resetTx);
            Thread.Sleep(100);
            SerialWombatChip.hardwareReset();

            PercentDone = 1.0;
            Bootloading = false;
            status = "Done. Success.";
            result = "Done. Success.";
        }

        HexData loadFile(string hexFile)
        {
            HexData m = new HexData(hexFile, true);
            return SerialWombat08CHexProcessor.processHexData(m);
        }

        HexData loadFile(StreamReader reader)
        {
            HexData m = new HexData(reader, true);
            return SerialWombat08CHexProcessor.processHexData(m);
        }

        public string Status
        {
            get { return status; }
        }
    }

    public static class SerialWombat08CHexProcessor
    {
        public static HexData readAndProcess(string fileName)
        {
            HexData m = new HexData(fileName, false);
            return processHexData(m);
        }

        public static HexData processHexData(HexData m)
        {
            /*
             * Fill the complete CH32V006 application area with erased flash so
             * sparse Intel HEX files verify correctly and blank 256-byte lines can
             * be skipped during programming.
             */
            m.Fill32(0, SerialWombatSW08CBootloaderClient.ApplicationLength, 0xFFFFFFFF);

            /*
             * Inject 0x20260904 at application offset 0xEBFC.
             * CH32V006 is little endian, so the flash bytes are 04 09 26 20.
             * This location is in the final 256-byte programming line and is thus
             * programmed last by the host download loop.
             */
            byte[] magic = BitConverter.GetBytes(SerialWombatSW08CBootloaderClient.ApplicationImageMagicValue);
            for (int i = 0; i < 4; ++i)
            {
                m.Memory[SerialWombatSW08CBootloaderClient.ApplicationImageMagicOffset + (UInt32)i] = magic[i];
            }

            m.Crop(0, SerialWombatSW08CBootloaderClient.ApplicationLength);
            return m;
        }
    }
}
