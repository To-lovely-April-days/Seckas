using BioFoundry.StorageBaseDrvier;
using DocumentFormat.OpenXml.VariantTypes;
using HandyControl.Controls;
using NPOI.SS.Formula.Functions;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading; 

namespace ThermoCytomat.Storage.Driver
{
    public class IncubatorDriver : IDisposable
    {
        private enum InternalError
        {
             Device_still_busy= 0x01, 
             Command_unknown= 0x02,
             Telegram_structure_error=0x03,
            Incorrect_parameter_in_telegram= 0x04,
            Unknown_location_number_specified= 0x05,
            Incorrect_handler_start_position= 0x11,
            Command_cannot_be_executed_as_shovel_is_extended= 0x12,
            Handler_already_occupied= 0x21 ,
            Handler_empty= 0x22,
            Transfer_station_empty= 0x31,
            Transfer_station_occupied= 0x32,
            Transfer_station_not_in_position= 0x33,
            No_gate_configured= 0x41,
            Automatic_lift_door_not_open= 0x42,
            Error_while_accessing_internal_memory= 0x51,
            Incorrect_password= 0x52
        }
        private enum ErrorRegister
        {
               Communication_with_motor_controllers_interruped= 0x01,
               MTP_not_loaded_on_handler= 0x02, //   / shovel
               MTP_not_unloaded_from_handler= 0x03 ,  //  / shovel
               Shovel_not_extended = 0x04,
               Process_timeout= 0x05,
               Automatic_lift_door_not_open= 0x06,
               Automatic_lift_door_not_closed= 0x07,
               Shovel_not_retracted = 0x08,
              Stepper_motor_controller_temperature_too_high= 0x0A ,
               Other_stepper_motor_controller_error= 0x0B,
               Transfer_station_not_rotated= 0x0C,
               Fatal_error_occurred_during_error_routine= 0xFF
        }
        private enum WarningRegister
        {
             Communication_with_motor_controllers_interruped= 0x01,
             MTP_not_loaded_on_handler= 0x02,
             MTP_not_unloaded_from_handler= 0x03,
             Shovel_not_extended = 0x04,
             Process_timeout= 0x05,
             Automatic_lift_door_not_open= 0x06,
             Automatic_lift_door_not_closed= 0x07,
             Shovel_not_retracted= 0x08,
             Initialization_due_to_open_device_door= 0x09,
             Transfer_station_not_rotated= 0x0C
        }
        private enum OverViewRegister
        {
             Command_is_being_processed = 0x01,
             Command_executed = 0x02 ,
             HaveWarning = 0x04 ,
             HaveError = 0x08,
             Shovel_occupied = 0x10,
             Gate_open = 0x20 ,
             Device_door_open = 0x40,
             Transfer_station_occupied = 0x80
        }

        private string ThisDriver = "Cytomat (Serial)";
        private string LastScan = string.Empty;
        private string DataRecieved = string.Empty;
        private object Locker = new object();

        private bool PortHasBeenInitialized; 
        private bool UsePlateDetector = true;
        private bool UseBarcodeReader = true;

        private int ReadTimeoutInMS = 3000;
        private int BarcodeReadFailureCount;

        private SerialPort Port; 
        private SerialPort BarcodePort;
         
        private Action<string> LogAction;


        public bool SetPitch { get; set; }
        public bool BarcodeSearch { get; set; } 
         
        public bool HasBeenInitialized { get; set; } 
        public bool HasBeenDisposed { get; set; }
        public bool StopHasBeenRequested { get; set; }
         
        public int BarcodeOffset { get; set; }

        


        public IncubatorDriver(Action<string> logAction)
        {
            LogAction = logAction;
            HasBeenInitialized = false;
        }

        public void Initialize(string comPort, string barcodePort, bool enableRotation, bool useCassettePlatePresenceSensor)
        { 
            HasBeenInitialized = false;
            if (string.IsNullOrEmpty(barcodePort))
            {
                UseBarcodeReader = false;
            }
            InitializePort(comPort, barcodePort);
         
            _ = UsePlateDetector;
         
            _ = UseBarcodeReader;
        }

        public void InitializeMachine(int timeout=50)
        {
            Reset();
            string text = "Initialize";
            string cmdStr = "ll:in";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
       
            DateTime dateTime = DateTime.Now + TimeSpan.FromSeconds(timeout);

            resStr = WriteMessage("ch:bs");
            int resValue = SplitValue(resStr);
            while ((resValue & 0x0F) != 0x00) //确保最后4位都为0，BusyBit ReadyBit WarningBit ErrorBit
            {
                if (DateTime.Now > dateTime)
                {
                    throw new InvalidOperationException(ThisDriver + " - Wait For Ready has timed out. Last status polled: " + text + " Wait time: " + timeout.ToString());
                }
                if (StopHasBeenRequested)
                {
                    Log("Stop has been requested, ending WaitForReady.");
                    break;
                }
                resStr = WriteMessage("ch:bs");
                resValue = SplitValue(resStr);
                Thread.Sleep(200);
            }

            if ((resValue & 0x08) == 0x08) //有错误报警
            {
                resStr = WriteMessage("ch:be");
                 error = ParseError(resStr);
                throw new InvalidOperationException($"InitializeMachine error, Erron Msg: {error}");
            }

            HasBeenInitialized = true;
        }

        public string Reset()
        {
            string text = "Reset";
            string cmdStr = "rs:be";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
            return resStr;
        }

        public void Stop()
        {
            StopHasBeenRequested = true;
        }

        public void Pause(bool pause)
        {
        }

        /// <summary>
        /// 从TransferStation 装载耗材至等待位置  
        /// </summary>
        public void GetPlateFromTransferStation()
        {
            string str = WriteMessage("ch:bs");
            int strValue = SplitValue(str);
            if ((strValue & 0x08) == 0x08) //有错误报警
            {
                str = WriteMessage("ch:be");
                string error = ParseError(str);
                throw new InvalidOperationException($"GetPlateFromTransferStation has error, Erron Msg: {error}");
            }

            if ((strValue & 0x80) != 0x80)
            {
                throw new InvalidOperationException($"No Plate On Transfer Station");
            }
            if ((strValue & 0x10) == 0x10)
            {
                throw new InvalidOperationException($"Shovel was occupied");
            }
            GetFromTransferStation();
            WaitForCommandFinished(TimeSpan.FromSeconds(30));
        }

        public void PlacePlateOnTransferStation()
        {
            string str = WriteMessage("ch:bs");
            int strValue = SplitValue(str);
            if ((strValue & 0x08) == 0x08) //有错误报警
            {
                str = WriteMessage("ch:be");
                string error = ParseError(str);
                throw new InvalidOperationException($"GetPlateFromTransferStation has error, Erron Msg: {error}");
            }

            if ((strValue & 0x80) == 0x80)
            {
                throw new InvalidOperationException($"Transfer Station was occupied");
            }
            if ((strValue & 0x10) != 0x10)
            {
                throw new InvalidOperationException($"No Plate On Shovel");
            }

            SendToTransferStation();
            WaitForCommandFinished(TimeSpan.FromSeconds(30));
        }

        public string LoadPlate(string postionNum, bool readBarcode,  bool ignoreSensor = false)
        {
            LastScan = string.Empty;
            string result = string.Empty;
            if (UsePlateDetector   && !IsPlateInNest() && !ignoreSensor)
            {
                throw new InvalidOperationException("Can not load plate because no plate was detected in the nest.");
            } 
            WaitForPlateReady(TimeSpan.FromSeconds(1));

            string text = "Load Plate from Transfer Station To Stack Storage";
            string cmdStr = $"mv:ts {postionNum}";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
            WaitForCommandFinished(TimeSpan.FromSeconds(30));

            if (UseBarcodeReader && readBarcode)
            { 
                StartBarcodeRead();
                DoBarcodeScanSweep();
                result = FinishBarcode(TimeSpan.FromSeconds(3.0));
                EndPositionForBarcodeRead();
            }
            if (!UseBarcodeReader && readBarcode)
            {
                throw new InvalidOperationException("Could not read barcode. Make sure because barcode reader port is set in instrument properties.");
            }
            if (UsePlateDetector && IsPlateInNest())
            {
                throw new InvalidOperationException("Plate is detected in nest after load command");
            }
            return result;
        }

        public string GetPlate(string postionNum, bool readBarcode,  bool exitOnPlateReady, string expectedBarcode, bool ignoreSensor)
        {
            bool gotPlate = true;
            string plate = GetPlate(postionNum, readBarcode, out gotPlate, exitOnPlateReady, expectedBarcode);
            if (!gotPlate && !ignoreSensor)
            {
                throw new InvalidOperationException("Plate is not detected in nest after unload command");
            }
            return plate;
        }

        private string GetPlate(string postionNum, bool readBarcode,  out bool gotPlate, bool exitOnPlateReady = false, string expectedBarcode = null)
        { 
            LastScan = string.Empty;
            string empty = string.Empty;
            WaitForReady(TimeSpan.FromSeconds(1));

            string text = "UnLoad Plate from Stack Storage to Transfer Station";
            string cmdStr = $"mv:st {postionNum}";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            } 
            WaitForCommandFinished(TimeSpan.FromSeconds(30));
            
            if (UseBarcodeReader && readBarcode)
            {
                StartBarcodeRead();
                DoBarcodeScanSweep();
                empty = FinishBarcode(TimeSpan.FromSeconds(3.0));
                EndPositionForBarcodeRead();
            }
            else
            {
                empty = expectedBarcode;
            }
         
            if (readBarcode)
            {
                CloseGate();
                WaitForReady(TimeSpan.FromSeconds(90.0));
                EndAccess();
            }
            gotPlate = true;
            if (UsePlateDetector && !IsPlateInNest())
            {
                gotPlate = false;
            }
            if (!gotPlate)
            {
                gotPlate = true;
                Thread.Sleep(1000);
                if (UsePlateDetector  && !IsPlateInNest())
                {
                    gotPlate = false;
                }
            }
            return empty;
        }

        internal string ScanBarcodeAt(int stack, int shelf, int pitch, int shelves, TimeSpan timeout, out bool platePresent, int settlingTimeMilliseconds = 0)
        {
            if (!UseBarcodeReader)
            {
                throw new Exception("Cannot scan barcodes without barcode reader enabled. Please verify barcode scanner COM port.");
            }
            LastScan = string.Empty;
            string text = string.Empty;
            // todo : ch:sc ***

            if (settlingTimeMilliseconds > 0)
            {
                Thread.Sleep(settlingTimeMilliseconds);
            }
            FastWaitForReady(TimeSpan.FromSeconds(30.0));

            platePresent = false;
            for (int i = 0; i < 3; i++)
            {
                StartBarcodeRead();
                try
                {
                    text = FinishBarcode(timeout);
                }
                catch (TimeoutException)
                {
                    if (BarcodeSearch)
                    {
                        Log("Retrying failed barcode read. Implementing barcode search");
                        StartBarcodeRead();
                        DoBarcodeScanSweep();
                        text = FinishBarcode(timeout);
                    }
                    else
                    {
                        text = string.Empty;
                    }
                }
                catch (Exception)
                {
                    text = string.Empty;
                }
                if (!string.IsNullOrWhiteSpace(text) && text.ToLower() != "error" && text.ToLower() != "noread" && text.ToLower() != "no read")
                {
                    BarcodeReadFailureCount = 0;
                    break;
                }
                if (BarcodeReadFailureCount >= 5)
                {
                    break;
                }
            }
            if (string.IsNullOrEmpty(text))
            {
                BarcodeReadFailureCount++;
            }
            Log("Scanning at " + stack + ", " + shelf + " - " + text);
            return text;
        }

        public void StartBarcodeRead()
        {
            _ = string.Empty;
            if (!UseBarcodeReader)
            {
                return;
            }
            try
            {
                while (BarcodePort.BytesToRead > 0)
                {
                    BarcodePort.ReadByte();
                    Thread.Sleep(5);
                }
                Log("Sending Barcode Read Command: LON");
                BarcodePort.WriteLine("LON");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could Send barcode read trigger: " + ex.Message);
            }
        }

        public string FinishBarcode(TimeSpan timeout)
        {
            string text = string.Empty;
            if (UseBarcodeReader)
            {
                try
                {
                    BarcodePort.ReadTimeout = (int)timeout.TotalMilliseconds;
                    while (string.IsNullOrWhiteSpace(text))
                    {
                        text = BarcodePort.ReadLine();
                        string text2 = text;
                        Log("Scan Barcode Results: " + text);
                        text = ((!(text.Trim() == "ERROR")) ? text2 : string.Empty);
                    }
                    return text;
                }
                catch (TimeoutException)
                {
                    BarcodeReadFailureCount++;
                    Log("Timeout waiting for barcode read");
                    BarcodePort.WriteLine("LOFF");
                    if (BarcodeSearch)
                    {
                        throw;
                    }
                    return string.Empty;
                }
                catch (Exception ex2)
                {
                    throw new InvalidOperationException("Could not read barcode: " + ex2.Message);
                }
            }
            return text;
        }

        public void SendRecvBarcodeReader(string send, double timeoutSec, out string recv)
        {
            recv = string.Empty;
            if (!UseBarcodeReader)
            {
                throw new InvalidOperationException("The barcode reader option is not enabled.");
            }
            try
            {
                BarcodePort.WriteLine(send);
                Thread.Sleep((int)(timeoutSec * 1000.0));
                recv = BarcodePort.ReadLine();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Timeout waiting for barcode response: " + ex.Message);
            }
        }

        public List<ShelfRow> InventoryToDataBase(List<ShelfRow> shelvesToScan, Dictionary<string, int> hotelLookup, StorageManager manager, TimeSpan timeout, int settlingTimeMilliseconds)
        {
            if (!UseBarcodeReader)
            {
                throw new Exception("Cannot scan barcodes without barcode reader enabled. Please verify barcode scanner COM port.");
            }
            List<ShelfRow> list = new List<ShelfRow>();
            StopHasBeenRequested = false;

            Thread.Sleep(350);
            ShelfRow shelfRow = shelvesToScan.FirstOrDefault();
            if (shelfRow != null)
            {
                int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
          //

                WaitForReady(TimeSpan.FromSeconds(30.0));
                Thread.Sleep(1000);
            }
            foreach (ShelfRow item in shelvesToScan)
            {
                string empty = string.Empty;
                try
                {
                    int stack = hotelLookup[item.Hotel];
                    int pitch = CalculatePitch(manager.GetHotelPitch(item));
                    empty = ScanBarcodeAt(stack, item.Shelf, pitch, manager.GetHotelShelfCount(item), timeout, out var _, settlingTimeMilliseconds);
                }
                catch (Exception)
                {
                    empty = string.Empty;
                }
                list.Add(new ShelfRow
                {
                    Hotel = item.Hotel,
                    Shelf = item.Shelf,
                    Barcode = empty
                });
                if (StopHasBeenRequested)
                {
                    EndPositionForBarcodeRead();
                    return list;
                }
            }
            EndPositionForBarcodeRead();
            return list;
        }

       
        public void EndPositionForBarcodeRead()
        {
            string text = "End Position for Barcode Read";
            string text2 = "RS 1910";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        private void DoBarcodeScanSweep()
        {
            if (BarcodeSearch)
            {
                string text = "Barcode Sweep";
                string text2 = "ST 1710";
                Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
                string text3 = WriteMessage(text2);
                Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
                string error = string.Empty;
                if (ParseError(text3, out error, "ok"))
                {
                    throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
                }
                FastWaitForReady(TimeSpan.FromSeconds(15.0));
            }
        }
   
        private bool IsPlateInNest()
        {
            string text = "Verify Plate in Transfer Station";
            string error = string.Empty;
            if (!UsePlateDetector)
            {
                throw new InvalidOperationException("Can not detect plate in Transfer Station when Use Plate Detector is not selected.");
            }
            string sendStr = "ch:bs";
            Log(ThisDriver + " - " + text + ": SENDING '" + sendStr + "'");
            string resStr = WriteMessage(sendStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
             
            int resValue = SplitValue(resStr);
            if ((resValue & 0x08) == 0x08) //有错误报警
            {
                resStr = WriteMessage("ch:be");
                 error = ParseError(resStr);
                throw new InvalidOperationException($"Verify Plate in Transfer Station has error, Erron Msg: {error}");
            }

            if ((resValue & 0x80) == 0x80)  // 0x80  Transfer Station was Occupied
            {
                return true;
            }
            else
            {
                return false;
            }


        }

        public void GetFromTransferStation()
        {
            string text = "Get From Transfer Station To Wait Postion";
            string text2 = "mv:tw";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void SendToTransferStation()
        {
            string text = "Send Plate From Wait Postion To Transfer Station";
            string text2 = "mv:wt";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }
  
        public void OpenGate()
        {
            string text = "Open Gate";
            string text2 = "ll:gp 002";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void CloseGate()
        {
            string text = "Close Gate";
            string text2 = "ll:gp 001";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void GoLowerHeightMotorBelowStorageLocation(int  shelfNum)
        {
            ShovelRetract(); //首先收回舌头
            string text = "Lower Height Motor ";
            string num = string.Format("{0:D3}", shelfNum);
            string cmdStr = $"ll:h– {num}";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void GoRaiseHeightMotorAboveStorageLocation(int shelfNum)
        {
            ShovelRetract(); //首先收回舌头
            string text = "Raise Height Motor ";
            string num = string.Format("{0:D3}", shelfNum);
            string cmdStr = $"ll:h+ {num}";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void Rotate(int shelfNum)
        {
            string text = "Rotate Turntable ";
            string num = string.Format("{0:D3}", shelfNum);
            string cmdStr = $"ll:kp {num}";
            Log(ThisDriver + " - " + text + ": SENDING '" + cmdStr + "'");
            string resStr = WriteMessage(cmdStr);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + resStr + "'");
            string error = string.Empty;
            if (ParseError(resStr, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void EndAccess()
        {
            string text = "End Access";
            string text2 = "ST 1903";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void TurnOnPlateVerification()
        {
            string text = "Turn On Plate Verification";
            string text2 = "ST 1613";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void TurnOffPlateVerification()
        {
            string text = "Turn Off Plate Verification";
            string text2 = "RS 1613";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void TurnOnBarcodeReader()
        {
            string text = "Turn On Barcode Reader";
            string text2 = "ST 1712";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        public void TurnOffBarcodeReader()
        {
            string text = "Reset/Turn Off Barcode Reader";
            string text2 = "ST 1713";
            Log(ThisDriver + " - " + text + ": SENDING '" + text2 + "'");
            string text3 = WriteMessage(text2);
            Log(ThisDriver + " - " + text + ": RECEIVED '" + text3 + "'");
            string error = string.Empty;
            if (ParseError(text3, out error, "ok"))
            {
                throw new InvalidOperationException(ThisDriver + " - " + text + " Received an error: " + error);
            }
        }

        
        public void InitializePort(string portName, string barcodePort)
        {
            PortHasBeenInitialized = false;
            if (Port != null)
            {
                Port.Dispose();
            }
            Port = new SerialPort(portName, 9600, Parity.None, 8,StopBits.One);
            Port.NewLine = "\r";
            Port.ReadTimeout = ReadTimeoutInMS;
            Port.DtrEnable = true;
            Port.RtsEnable = true;
            Port.Open();
            Thread.Sleep(100);
            BarcodePort = null;
            if (UseBarcodeReader)
            {
                BarcodePort = new SerialPort(barcodePort, 9600, Parity.Even, 7, StopBits.One);
                BarcodePort.ReadTimeout = 5000;
                BarcodePort.NewLine = "\r";
                BarcodePort.Open();
            }
            LastScan = string.Empty;
            PortHasBeenInitialized = true;
            if (PortHasBeenInitialized)
            {
                Log(ThisDriver + " - Port Has Been Initialized");
            }
        }
  
        private void SendCommandAndCheckResponse(string command, string expectedResponse, double timeoutSeconds)
        {
            Log(ThisDriver + " - SENDING: " + command);
            Port.NewLine = "\r";
            Port.WriteLine(command);
            Port.NewLine = "\r\n";
            string text = Port.ReadLine();
            Port.NewLine = "\r";
            Log(ThisDriver + " - " + command + ": RECEIVED '" + text + "'");
            if (text != expectedResponse)
            {
                Log("Unexpected Response - RECEIVED: " + text + ". EXPECTED: " + expectedResponse + ".");
            }
            string error = string.Empty;
            if (ParseError(text, out error, expectedResponse))
            {
                throw new InvalidOperationException(ThisDriver + " - " + command + " Received an error: " + error);
            }
            if (timeoutSeconds != -1.0)
            {
                WaitForReady(TimeSpan.FromSeconds(timeoutSeconds));
            }
        }

        public string WriteMessage(string message, int delayMs = 50)
        {
            string text = "Write Message";
           // Log(ThisDriver + " - " + text + ": SENDING '" + message + "'");
            Port.DiscardInBuffer();
            Port.WriteLine(message); //+ "\r" 
            string text2 = Port.ReadLine();// Port.ReadLine(); ReadExisting 
           // Log(ThisDriver + " - " + text + ": RECEIVED '" + text2 + "'");
            Thread.Sleep(delayMs);
            return text2;
        }

        public void WaitForReady(TimeSpan timeout)
        {
            DateTime dateTime = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = WriteMessage("ch:bs");
            while ( ! (text.Trim().Contains("bs 00")  || text.Trim().Contains("bs 02")) )
            {
                if (DateTime.Now > dateTime)
                {
                    throw new InvalidOperationException(ThisDriver + " - Wait For Ready has timed out. Last status polled: " + text + " Wait time: " + timeout.ToString());
                }
                if (StopHasBeenRequested)
                {
                    Log("Stop has been requested, ending WaitForReady.");
                    break;
                }
                text = WriteMessage("ch:bs");
                Thread.Sleep(200);
            }
        }

        public void WaitForPlateReady(TimeSpan timeout)
        {
            DateTime dateTime = DateTime.Now + timeout;
            Thread.Sleep(100);
            string text = WriteMessage("ch:bs");
            while (text.Trim().Contains("bs 80"))
            {
                if (DateTime.Now > dateTime)
                {
                    throw new InvalidOperationException(ThisDriver + " - Wait For Transfer Station Plate Ready has timed out. Last status polled: " + text + " Wait time: " + timeout.ToString());
                }
                if (StopHasBeenRequested)
                {
                    Log("Stop has been requested, ending WaitForPlateReady.");
                    break;
                }
                text = WriteMessage("ch:bs");
                Thread.Sleep(200);
            }
        }
          
        public void WaitForCommandFinished(TimeSpan timeout)
        {
            DateTime dateTime = DateTime.Now + timeout;
            Thread.Sleep(500);
            string resStr = WriteMessage("ch:bs");
            int resValue = SplitValue(resStr);
            while ((resValue & 0x02) !=0x02)  //0x02  Command Executed
            {
                if (DateTime.Now > dateTime)
                {
                    throw new InvalidOperationException($"{ThisDriver} - Wait For Command Fininsed has timed out. Last status polled: {resStr}  Wait time: {timeout}");
                }
                if (StopHasBeenRequested)
                {
                    Log("Stop has been requested, ending wait  Command Fininsed .");
                    break;
                }
                resStr = WriteMessage("ch:bs"); 
                resValue = SplitValue(resStr);
                Thread.Sleep(200);
            }
        }

        public void FastWaitForReady(TimeSpan timeout)
        {
            DateTime dateTime = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = WriteMessage("RD 1915");
            while (text.Trim() != "1")
            {
                if (DateTime.Now > dateTime)
                {
                    throw new InvalidOperationException(ThisDriver + " - Wait For Ready has timed out. Last status polled: " + text + " Wait time: " + timeout.ToString());
                }
                if (StopHasBeenRequested)
                {
                    Log("Stop has been requested, ending FastWaitForReady.");
                    break;
                }
                text = WriteMessage("RD 1915");
                if (text.Trim() != "1")
                {
                    Thread.Sleep(100);
                }
            }
        }


        public bool ParseError(string response, out string error, string expectedResponse)
        {
            error = string.Empty;
            if(string.IsNullOrEmpty(response) || !response.Contains(" "))
            {
                return true;
            }

            if (response.Trim().ToLower() .Contains( expectedResponse.ToLower()) )
            {
                return false;
            }
            error = error + "Error: " + response + " = ";

            string errorCode = response.Split(' ')[1];

            if (int.TryParse(errorCode, out int result))
            {
              int hexErrorValue=  Convert.ToInt32($"0x{errorCode}", 16);
                InternalError internalError = (InternalError)hexErrorValue;
                error += internalError.ToString();
            }
       
            return true;
        }

        public string ParseError(string response)
        {
           string error = string.Empty;
            if (string.IsNullOrEmpty(response) || !response.Contains(" "))
            {
                return error;
            }
            response= response.Replace("\r\n", "").Replace("\n","");
            error = error + "Error: " + response + " = ";

            string errorCode = response.Split(' ')[1];

            if (int.TryParse(errorCode, out int result))
            {
                int hexErrorValue = Convert.ToInt32($"0x{errorCode}", 16);
                InternalError internalError = (InternalError)hexErrorValue;
                error += internalError.ToString();
            }

            return error;
        }

        public void ClosePort()
        {
            try
            {
                if (Port != null)
                {
                    try
                    {
                        if (Port.IsOpen)
                        {
                            Port.Close();
                        }
                    }
                    finally
                    {
                        Port.Dispose();
                        Port = null;
                    }
                }
                if (BarcodePort != null)
                {
                    if (BarcodePort.IsOpen)
                    {
                        BarcodePort.Close();
                    }
                    BarcodePort.Dispose();
                    BarcodePort = null;
                }
                PortHasBeenInitialized = false;
            }
            catch (Exception ex)
            {
                Log("Exception while closing port in " + ThisDriver + ".ClosePort():" + Environment.NewLine + ex.Message);
            }
        }

        private void Log(string text)
        {
            if (LogAction != null)
            {
                LogAction(text);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
        }

        public void Close()
        {
            ClosePort();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!HasBeenDisposed && disposing)
            {
                Close();
            }
            HasBeenDisposed = true;
            HasBeenInitialized = false;
        }

        public int CalculatePitch(double pitchInMM)
        {
            double num = 34.0;
            return (int)(pitchInMM * num);
        }


        private int SplitValue(string str)
        {

            if (string.IsNullOrEmpty(str) || str.Trim().Length == 0 || !str.Trim().Contains(" "))
            {
                return 0;
            }
            string val = $"0x{ str.Split(' ')[1] }";
            return Convert.ToInt32(val, 16);
            
        }


    }
}
