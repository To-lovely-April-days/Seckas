using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using LibUsbDotNet;
using LibUsbDotNet.Main;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;

namespace Thermo.MultiDropCombi.Driver.Driver
{
    public class CombiDriver
    {


        public bool StopHasBeenRequested { get; set; }



        public bool IsSerial { get; set; }



        public void InitializeSerial(string comPort)
        {
            IsSerial = true;
            if (Port != null)
            {
                Port.Dispose();
            }
            Port = new SerialPort(comPort, 9600, 0, 8, StopBits.One);
            Port.NewLine = "\r\n";// Environment.NewLine;
            Port.Handshake = Handshake.XOnXOff;
            Port.Open();
            Port.SetXonXoffChars(17, 19);
        }



        public void InitializeUSB(string serialNumber)
        {
            IsSerial = false;
            UsbDeviceFinder usbDeviceFinder = new UsbDeviceFinder(2742, 836, serialNumber);
            MyUsbDevice = UsbDevice.OpenUsbDevice(usbDeviceFinder);
            if (MyUsbDevice == null)
            {
                usbDeviceFinder = new UsbDeviceFinder(serialNumber);
                MyUsbDevice = UsbDevice.OpenUsbDevice(usbDeviceFinder);
            }
            if (MyUsbDevice == null)
            {
                throw new InvalidOperationException("Device with serial number " + serialNumber + " not found.");
            }
            string[] array = new string[6];
            array[0] = "USB Device with SN ";
            array[1] = serialNumber;
            array[2] = " found:  Vendor ID: ";
            int num = 3;
            UsbRegistry usbRegistryInfo = MyUsbDevice.UsbRegistryInfo;
            array[num] = (usbRegistryInfo != null ? usbRegistryInfo.Vid.ToString() : null) ?? "NULL";
            array[4] = ", Product ID:  ";
            int num2 = 5;
            UsbRegistry usbRegistryInfo2 = MyUsbDevice.UsbRegistryInfo;
            array[num2] = (usbRegistryInfo2 != null ? usbRegistryInfo2.Pid.ToString() : null) ?? "NULL";
            Log(string.Concat(array));
            IUsbDevice usbDevice = MyUsbDevice as IUsbDevice;
            if (usbDevice != null)
            {
                usbDevice.SetConfiguration(1);
                usbDevice.ClaimInterface(0);
            }
            reader = MyUsbDevice.OpenEndpointReader(ReadEndpointID.Ep01);
            writer = MyUsbDevice.OpenEndpointWriter(WriteEndpointID.Ep01);
        }



        public void InitializeUSB(UsbRegistry registry)
        {
            IsSerial = false;
            if (registry == null || registry.Device == null)
            {
                throw new InvalidOperationException("Device  not found.");
            }
            MyUsbDevice = registry.Device;
            IUsbDevice usbDevice = MyUsbDevice as IUsbDevice;
            if (usbDevice != null)
            {
                usbDevice.SetConfiguration(1);
                usbDevice.ClaimInterface(0);
            }
            reader = MyUsbDevice.OpenEndpointReader(ReadEndpointID.Ep01);
            writer = MyUsbDevice.OpenEndpointWriter(WriteEndpointID.Ep01);
        }



        public void Connect()
        {
            SendCommand("VER", string.Empty, TimeSpan.FromSeconds(5.0));
        }



        public void Disconnect()
        {
            SendCommand("QIT", string.Empty, TimeSpan.FromSeconds(30.0));
        }



        public void Abort()
        {
            SendCommand(new string(new char[]
            {
                '\u001b'
            }), string.Empty, TimeSpan.FromSeconds(30.0));
        }



        public void StartProtocolFromMemory(string protocolName, int plateType, TimeSpan timeout)
        {
            SendCommand("BGN", plateType.ToString() + " " + protocolName.Replace(" ", "&"), timeout);
        }



        public void StartRemoteDispense(TimeSpan timeout)
        {
            SendCommand("DIS", string.Empty, timeout);
        }



        public void SetPlateType(int plateId)
        {
            SendCommand("SPL", plateId.ToString(), TimeSpan.FromSeconds(10.0));
        }



        public void Empty(TimeSpan time)
        {
            DateTime now = DateTime.Now;
            SendCommand("EMP", "500 1", time < TimeSpan.FromSeconds(30.0) ? TimeSpan.FromSeconds(30.0) : time + TimeSpan.FromSeconds(10.0));
            while (now > DateTime.Now - time)
            {
                Thread.Sleep(500);
            }
            SendCommand("EMP", "500 0", time < TimeSpan.FromSeconds(30.0) ? TimeSpan.FromSeconds(30.0) : time + TimeSpan.FromSeconds(10.0));
        }



        public void MovePlateOut()
        {
            SendCommand("POU", string.Empty, TimeSpan.FromSeconds(30.0));
        }



        public void Prime(int microLiters)
        {
            SendCommand("PRI", (microLiters * 10).ToString(), TimeSpan.FromSeconds(400.0));
        }



        public void SetColumnVolume(int column, int volumeInMicroLiters)
        {
            SendCommand("SCV", column.ToString() + " " + (volumeInMicroLiters * 10).ToString(), TimeSpan.FromSeconds(5.0));
        }



        public void SetDispenseHeight(double heightInMm)
        {
            SendCommand("SDH", ((int)(heightInMm * 100.0)).ToString(), TimeSpan.FromSeconds(5.0));
        }



        public void MoveHeadZ(double heightInMm)
        {
            SendCommand("MOZ", ((int)(heightInMm * 100.0)).ToString(), TimeSpan.FromSeconds(5.0));
        }



        public void SetDispenseOrder(bool byRow)
        {
            if (byRow)
            {
                SendCommand("SDO", "0", TimeSpan.FromSeconds(5.0));
                return;
            }
            SendCommand("SDO", "1", TimeSpan.FromSeconds(5.0));
        }



        public void Shake(TimeSpan time, int distanceInMm, int frequency)
        {
            SendCommand("SHA", string.Concat(new string[]
            {
                ((int)(time.TotalMilliseconds / 10.0)).ToString(),
                " ",
                distanceInMm.ToString(),
                " ",
                frequency.ToString()
            }), time + TimeSpan.FromSeconds(10.0));
        }



        public void SetDispenseOffset(double xMm, double yMm)
        {
            int num = (int)(xMm * 100.0);
            int num2 = (int)(yMm * 100.0);
            SendCommand("SOF", num.ToString() + " " + num2.ToString(), TimeSpan.FromSeconds(5.0));
        }



        public void SetPostDispenseDelay(TimeSpan delay)
        {
        }


        public void Reset(double timeout)
        {
            SendCommand("RST", string.Empty, TimeSpan.FromSeconds(timeout));
        }


        public void SendCommand(string command, string arguments, TimeSpan timeout)
        {
            StopHasBeenRequested = false;
            if (IsSerial)
            {
                string str = string.Empty;
                if (command.Length == 1 && command[0] == '\u001b')
                {
                    Log("Sending: <ESC> " + arguments);
                    Port.WriteLine(command + (string.IsNullOrEmpty(arguments) ? Environment.NewLine : " " + arguments + Environment.NewLine));
                    command = "ABO";
                }
                else if (command == "BGN")
                {
                    Log("Sending: " + command + " " + arguments);
                    Port.WriteLine(command);
                }
                else
                {
                    Log("Sending: " + command + " " + arguments);
                    Port.WriteLine(command + (string.IsNullOrEmpty(arguments) ? Environment.NewLine : " " + arguments + Environment.NewLine));
                    //Port.WriteLine(command);
                    // Port.NewLine = "\r\n";
                }
                Port.ReadTimeout = 5000;
                string text = Port.ReadLine();
                Log("Received: " + text.Trim());
                Port.ReadTimeout = (int)timeout.TotalMilliseconds;
                for (; ; )
                {
                    text = Port.ReadLine();
                    if (StopHasBeenRequested)
                    {
                        break;
                    }
                    Log("Received: " + text.Trim());
                    str += text;
                    if (text.Contains("END"))
                    {
                        goto Block_7;
                    }
                }
                return;
            Block_7:
                string[] array = text.Split(new char[]
                {
                    ' '
                });
                if (array.Length != 3)
                {
                    throw new InvalidOperationException("Response was invalid: " + text);
                }
                if (array[0] != command.ToUpper())
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        "Response was invalid: ",
                        text,
                        ", expected to begin with ",
                        command.ToUpper(),
                        "."
                    }));
                }
                if (array[1] != "END")
                {
                    throw new InvalidOperationException("Response was invalid: " + text + ", expected to contain END.");
                }
                int number;
                if (!int.TryParse(array[2], out number))
                {
                    throw new InvalidOperationException("Could not parse status field: " + text);
                }
                if (number != 0)
                {
                    Port.WriteLine("EAK");
                    Port.ReadTimeout = 5000;
                    text = Port.ReadLine();
                    Log("Received: " + text.Trim());
                    Port.ReadTimeout = (int)timeout.TotalMilliseconds;
                    for (; ; )
                    {
                        text = Port.ReadLine();
                        if (StopHasBeenRequested)
                        {
                            break;
                        }
                        Log("Received: " + text.Trim());
                        str += text;
                        if (text.Contains("END"))
                        {
                            goto Block_14;
                        }
                    }
                    return;
                Block_14:
                    CombiError combiError = ErrorList.FirstOrDefault((e) => e.ErrorCode == number);
                    //if (combiError != null)
                    //{
                    //    throw new InvalidOperationException(combiError.ToString());
                    //}
                    //throw new InvalidOperationException("Error Code: " + number.ToString() + " was not recognized. Check the manual for more information.");
                }
            }
            if (!IsSerial)
            {
                string empty = string.Empty;
                ErrorCode errorCode;
                if (command.Length == 1 && command[0] == '\u001b')
                {
                    Log("Sending: <ESC> " + arguments);
                    int num;
                    errorCode = writer.Write(Encoding.Default.GetBytes(command + (arguments.Count() > 0 ? " " + arguments : string.Empty) + Environment.NewLine), 2000, out num);
                    command = "ABO";
                }
                else
                {
                    Log("Sending: " + command + " " + arguments);
                    int num;
                    errorCode = writer.Write(Encoding.Default.GetBytes(command + (arguments.Count() > 0 ? " " + arguments : string.Empty) + Environment.NewLine), 2000, out num);
                }
                if (errorCode != ErrorCode.None)
                {
                    throw new InvalidOperationException(UsbDevice.LastErrorString);
                }
                int result = WaitForEnd(command, timeout);
                if (result != 0)
                {
                    int num;
                    errorCode = writer.Write(Encoding.Default.GetBytes("EAK" + Environment.NewLine), 2000, out num);
                    if (errorCode != ErrorCode.None)
                    {
                        throw new InvalidOperationException(UsbDevice.LastErrorString);
                    }
                    CombiError combiError2 = ErrorList.FirstOrDefault((e) => e.ErrorCode == result);
                    if (combiError2 != null)
                    {
                        throw new InvalidOperationException(combiError2.ToString());
                    }
                    throw new InvalidOperationException("Error Code: " + combiError2.ErrorCode.ToString() + " was not recognized. Check the manual for more information.");
                }
            }
        }



        public int WaitForEnd(string command, TimeSpan timeout)
        {
            DateTime now = DateTime.Now;
            string text = string.Empty;
            for (; ; )
            {
                Thread.Sleep(50);
                if (DateTime.Now > now + timeout)
                {
                    break;
                }
                UsbSetupPacket usbSetupPacket = new UsbSetupPacket(192, 1, 0, 0, 2);
                byte[] array = new byte[2];
                int num = 0;
                MyUsbDevice.ControlTransfer(ref usbSetupPacket, array, 2, out num);
                if (num != 0 && BitConverter.ToInt16(array, 0) != 0)
                {
                    byte[] array2 = new byte[BitConverter.ToInt16(array, 0)];
                    int count;
                    reader.Read(array2, 500, out count);
                    text += Encoding.Default.GetString(array2, 0, count);
                    if (text.Contains("END") && text.EndsWith(Environment.NewLine))
                    {
                        goto Block_5;
                    }
                }
            }
            throw new InvalidOperationException("Timeout waiting for instrument response");
        Block_5:
            string text2 = text.Replace(Environment.NewLine, " ").Split(new string[]
            {
                " "
            }, StringSplitOptions.RemoveEmptyEntries).Last();
            int result;
            if (!int.TryParse(text2, out result))
            {
                throw new InvalidOperationException("Invalid response: " + text2);
            }
            return result;
        }



        public string WaitForResponse(TimeSpan duration)
        {
            DateTime t = DateTime.Now + duration;
            string text = string.Empty;
            for (; ; )
            {
                if (Port.BytesToRead > 0)
                {
                    text += ((char)(byte)Port.ReadByte()).ToString();
                }
                if (text.EndsWith(Environment.NewLine))
                {
                    break;
                }
                if (DateTime.Now > t)
                {
                    goto Block_3;
                }
                if (StopHasBeenRequested)
                {
                    goto Block_4;
                }
                Thread.Sleep(500);
            }
            return text.Trim();
        Block_3:
            throw new TimeoutException("Timeout waiting for response.");
        Block_4:
            return string.Empty;
        }



        public void ShutdownSerial()
        {
            if (Port != null && Port.IsOpen)
            {
                Port.Close();
                Port.Dispose();
            }
            Port = null;
        }



        public void ShutdownUSB()
        {
            if (MyUsbDevice != null)
            {
                if (MyUsbDevice.IsOpen)
                {
                    try
                    {
                        Disconnect();
                    }
                    catch (Exception ex)
                    {
                        Log("Error sending disconnect command during shutdownUsb - " + ex.Message);
                    }
                    IUsbDevice usbDevice = MyUsbDevice as IUsbDevice;
                    if (usbDevice != null)
                    {
                        usbDevice.ReleaseInterface(0);
                    }
                    MyUsbDevice.Close();
                }
                MyUsbDevice = null;
                reader = null;
                writer = null;
                UsbDevice.Exit();
            }
        }



        private void Log(string text)
        {
            BioFoundry.ApplicationManager.Loggers.Log.Trace(text);
        }



        public void Shutdown()
        {
            if (IsSerial)
            {
                ShutdownSerial();
                return;
            }
            ShutdownUSB();
        }



        private SerialPort Port;



        private UsbDevice MyUsbDevice;



        private UsbEndpointReader reader;



        private UsbEndpointWriter writer;



        public static List<CombiError> ErrorList = new List<CombiError>
        {
            new CombiError(1)
            {
                ErrorMessage = "Internal firmware error. When this error occurs, the internal software halts.This error can only be seen in the error log returned for the LOG command.",
                SuggestedAction = "Contact Thermo service."
            },
            new CombiError(2)
            {
                ErrorMessage = "The instrument did not recognize the command it received.",
                SuggestedAction = "Contact service."
            },
            new CombiError(3)
            {
                ErrorMessage = "The arguments of the received command are not valid.",
                SuggestedAction = "Contact service."
            },
            new CombiError(4)
            {
                ErrorMessage = "Pump position error.",
                SuggestedAction = "Reduce dispensing speed or, if using the small tube cassette, use the standard tube cassette instead. If the problem persists even with normal viscosity fluids, contact service."
            },
            new CombiError(5)
            {
                ErrorMessage = "Plate X position error.",
                SuggestedAction = "If this error is reported repeatedly, contact service."
            },
            new CombiError(6)
            {
                ErrorMessage = "Plate Y position error.",
                SuggestedAction = "If this error is reported repeatedly, contact service."
            },
            new CombiError(7)
            {
                ErrorMessage = "Z position error.",
                SuggestedAction = "If this error is reported repeatedly, contact service."
            },
            new CombiError(9)
            {
                ErrorMessage = "Attempt to reset the serial number.",
                SuggestedAction = "Do not try to reprogram the serial number."
            },
            new CombiError(10)
            {
                ErrorMessage = "Nonvolatile parameters lost.",
                SuggestedAction = "Contact Thermo service."
            },
            new CombiError(11)
            {
                ErrorMessage = "No more memory for storing user data.",
                SuggestedAction = "Release some user data no longer needed."
            },
            new CombiError(12)
            {
                ErrorMessage = "Pump or X motor was running.",
                SuggestedAction = "Do not attempt to perform any other operation than stopping a continuous prime/empty/shake when such a continuous run is ongoing."
            },
            new CombiError(13)
            {
                ErrorMessage = "X and Z positions conflict.",
                SuggestedAction = "Contact Thermo service."
            },
            new CombiError(14)
            {
                ErrorMessage = "Cannot dispense when pump not primed.",
                SuggestedAction = "Prime the pump before dispensing."
            },
            new CombiError(15)
            {
                ErrorMessage = "Missing prime vessel.",
                SuggestedAction = "Insert the priming vessel."
            },
            new CombiError(16)
            {
                ErrorMessage = "Rotor shield not in place.",
                SuggestedAction = "Slide the rotor cover in place."
            },
            new CombiError(17)
            {
                ErrorMessage = "Dispense volume for all columns is 0.",
                SuggestedAction = "Select a nonzero volume for at least one plate column."
            },
            new CombiError(18)
            {
                ErrorMessage = "Cannot dispense because the plate type is invalid (bad plate index).",
                SuggestedAction = "Use a valid plate index."
            },
            new CombiError(19)
            {
                ErrorMessage = "Cannot dispense because the plate has not been defined.",
                SuggestedAction = "Define the plate."
            },
            new CombiError(20)
            {
                ErrorMessage = "Invalid rows in plate definition.",
                SuggestedAction = "Check the WPL or PLA command."
            },
            new CombiError(21)
            {
                ErrorMessage = "Invalid columns in plate definition.",
                SuggestedAction = "Check the WPL or PLA command."
            },
            new CombiError(22)
            {
                ErrorMessage = "Plate height is invalid.",
                SuggestedAction = "Check the WPL or PLA command."
            },
            new CombiError(23)
            {
                ErrorMessage = "Plate well volume is invalid (too small or too big).",
                SuggestedAction = "Check the WPL or PLA command."
            },
            new CombiError(24)
            {
                ErrorMessage = "The cassette type is invalid (bad cassette index).",
                SuggestedAction = "Use a valid cassette index (SCT command)."
            },
            new CombiError(25)
            {
                ErrorMessage = "Cassette not defined.",
                SuggestedAction = "Define the cassette (WCA command)."
            },
            new CombiError(26)
            {
                ErrorMessage = "Volume increment defined for the cassette is invalid.",
                SuggestedAction = "Check the WCA command."
            },
            new CombiError(27)
            {
                ErrorMessage = "Maximum volume defined for the cassette is invalid.",
                SuggestedAction = "Check the WCA command."
            },
            new CombiError(28)
            {
                ErrorMessage = "Minimum volume defined for the cassette is invalid.",
                SuggestedAction = "Check the WCA command."
            },
            new CombiError(29)
            {
                ErrorMessage = "Minimum or maximum pump speed defined for the cassette is invalid.",
                SuggestedAction = "Check the WCA command."
            },
            new CombiError(30)
            {
                ErrorMessage = "Pump rotor offset in the cassette definition is invalid.",
                SuggestedAction = "Check the WCA command."
            },
            new CombiError(31)
            {
                ErrorMessage = "Not used.",
                SuggestedAction = "Not used."
            },
            new CombiError(32)
            {
                ErrorMessage = "Dispensing volume is not within limits allowed for the cassette.",
                SuggestedAction = "Correct the volume or use a different cassette."
            },
            new CombiError(33)
            {
                ErrorMessage = "Invalid selector channel.",
                SuggestedAction = "Correct the selector channel number."
            },
            new CombiError(34)
            {
                ErrorMessage = "Invalid dispensing speed.",
                SuggestedAction = "Use a valid value."
            },
            new CombiError(35)
            {
                ErrorMessage = "Dispensing height is too low for the plate.",
                SuggestedAction = "Increase dispensing height of the protocol."
            },
            new CombiError(36)
            {
                ErrorMessage = "Tips¡¯ predispense volume is not within limits for the cassette.",
                SuggestedAction = "Change the predispense volume of the protocol."
            },
            new CombiError(37)
            {
                ErrorMessage = "Invalid dispensing order of the plate.",
                SuggestedAction = "Use dispensing order 0 or 1."
            },
            new CombiError(38)
            {
                ErrorMessage = "Invalid X or Y dispensing offset.",
                SuggestedAction = "Fix the offsets. Note that the limits depend on the used plate type."
            },
            new CombiError(39)
            {
                ErrorMessage = "RFID option not present.",
                SuggestedAction = "Purchase the RFID option for the instrument."
            },
            new CombiError(40)
            {
                ErrorMessage = "RFID tag not present.",
                SuggestedAction = "Insert a cassette type containing a RFID tag."
            },
            new CombiError(41)
            {
                ErrorMessage = "RFID tag data checksum is incorrect.",
                SuggestedAction = "If the cassette has never been calibrated, calibrate it. Otherwise discard the cassette."
            },
            new CombiError(43)
            {
                ErrorMessage = "Wrong cassette type.",
                SuggestedAction = "Use a cassette type matching the cassette type of the current protocol."
            },
            new CombiError(44)
            {
                ErrorMessage = "Protocol or plate may not be modified or deleted because it is currently used.",
                SuggestedAction = "This error may be returned in response to the WPL and WPR commands. See the command descriptions for the limitations causing this error."
            },
            new CombiError(45)
            {
                ErrorMessage = "Cannot modify or delete protocol, plate or cassette because it is read only.",
                SuggestedAction = "This error may be returned in response to the WCA, WPL and WPR commands. See the command descriptions for the limitations causing this error."
            }
        };



        public static List<CombiPlateType> PlateTypes = new List<CombiPlateType>
        {
            new CombiPlateType
            {
                Name = "96 standard (15mm)",
                Number = 0
            },
            new CombiPlateType
            {
                Name = "96 low DW (22mm)",
                Number = 1
            },
            new CombiPlateType
            {
                Name = "96 DW (44mm)",
                Number = 2
            },
            new CombiPlateType
            {
                Name = "384 low vol. (7.5mm)",
                Number = 3
            },
            new CombiPlateType
            {
                Name = "384 low prof. (10mm)",
                Number = 4
            },
            new CombiPlateType
            {
                Name = "384 standard (15mm)",
                Number = 5
            },
            new CombiPlateType
            {
                Name = "384 DW (22mm)",
                Number = 6
            },
            new CombiPlateType
            {
                Name = "384 DW (44mm)",
                Number = 7
            },
            new CombiPlateType
            {
                Name = "1536 low vol. (5mm)",
                Number = 8
            },
            new CombiPlateType
            {
                Name = "1536 std (10.5mm)",
                Number = 9
            },
            new CombiPlateType
            {
                Name = "Custom 1",
                Number = 10
            },
            new CombiPlateType
            {
                Name = "Custom 2",
                Number = 11
            },
            new CombiPlateType
            {
                Name = "Custom 3",
                Number = 12
            },
            new CombiPlateType
            {
                Name = "Custom 4",
                Number = 13
            },
            new CombiPlateType
            {
                Name = "Custom 5",
                Number = 14
            },
            new CombiPlateType
            {
                Name = "Custom 6",
                Number = 15
            },
            new CombiPlateType
            {
                Name = "Custom 7",
                Number = 16
            },
            new CombiPlateType
            {
                Name = "Custom 8",
                Number = 17
            },
            new CombiPlateType
            {
                Name = "Custom 9",
                Number = 18
            },
            new CombiPlateType
            {
                Name = "Custom 10",
                Number = 19
            },
            new CombiPlateType
            {
                Name = "Custom 11",
                Number = 20
            },
            new CombiPlateType
            {
                Name = "Custom 12",
                Number = 21
            },
            new CombiPlateType
            {
                Name = "Custom 13",
                Number = 22
            },
            new CombiPlateType
            {
                Name = "Custom 14",
                Number = 23
            },
            new CombiPlateType
            {
                Name = "Custom 15",
                Number = 24
            },
            new CombiPlateType
            {
                Name = "Custom 16",
                Number = 25
            },
            new CombiPlateType
            {
                Name = "Custom 17",
                Number = 26
            },
            new CombiPlateType
            {
                Name = "Custom 18",
                Number = 27
            },
            new CombiPlateType
            {
                Name = "Custom 19",
                Number = 28
            },
            new CombiPlateType
            {
                Name = "Custom 20",
                Number = 29
            }
        };



        public static Dictionary<int, int> MaxDistanceAtSpeed = new Dictionary<int, int>
        {
            {
                1,
                5
            },
            {
                2,
                5
            },
            {
                3,
                5
            },
            {
                4,
                5
            },
            {
                5,
                5
            },
            {
                6,
                5
            },
            {
                7,
                5
            },
            {
                8,
                5
            },
            {
                9,
                4
            },
            {
                10,
                3
            },
            {
                11,
                3
            },
            {
                12,
                2
            },
            {
                13,
                2
            },
            {
                14,
                2
            },
            {
                15,
                1
            },
            {
                16,
                1
            },
            {
                17,
                1
            },
            {
                18,
                1
            },
            {
                19,
                1
            },
            {
                20,
                1
            }
        };
    }
}
