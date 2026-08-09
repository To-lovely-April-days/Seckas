using BioFoundry.StorageBaseDrvier;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace Liconic.Storage.Driver
{
    public class IncubatorDriver : IDisposable
    {

        public bool SetPitch { get; set; }


        public bool BarcodeSearch { get; set; }


        public bool UseOffset { get; set; }


        public int BarcodeOffset { get; set; }


        public bool StopHasBeenRequested { get; set; }


        public bool UseCassettePlatePresenceSensor { get; private set; }


        public bool HasBeenInitialized { get; set; }


        public bool HasBeenDisposed { get; set; }

    


        public IncubatorDriver(Action<string> logAction)
        {
            this.LogAction = logAction;
            this.HasBeenInitialized = false;
        }

        public string PortName { get; set; }
        public string barcodePort { get; set; }
        public bool enableRotation { get; set; } 
        public void Initialize(string _comPort, string _barcodePort, bool _enableRotation, bool _useCassettePlatePresenceSensor)
        {
            this.PortName = _comPort;
            this.barcodePort = _barcodePort;
            this.enableRotation = _enableRotation;
            this.UseCassettePlatePresenceSensor = _useCassettePlatePresenceSensor;
             
            this.HasBeenInitialized = false;
            if (string.IsNullOrEmpty(barcodePort))
            {
                this.UseBarcodeReader = false;
            }
            this.InitializePort(_comPort, barcodePort);
            this.OpenCommunication();
            if (enableRotation)
            {
                this.SetStack(0);
            }
            bool usePlateDetector = this.UsePlateDetector;
            if (this.HasShaker)
            {
                this.SetShakerSpeed(this.ShakingSpeed);
                Thread.Sleep(500);
                this.WaitForReady(TimeSpan.FromSeconds(10.0));
            }
            bool useBarcodeReader = this.UseBarcodeReader;
        }

        
        public void Initialize()
        {
            string text = "Initialize";
            string text2 = "ST 1801";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.WaitForReady(TimeSpan.FromSeconds(300.0));
            this.HasBeenInitialized = true;
        }

        
        public void Reset(TimeSpan timeout)
        {
            string text = "Reset";
            string text2 = "ST 1900";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.WaitForReady(timeout);
            text = "ON";
            text2 = "ST 1801";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.WaitForReady(TimeSpan.FromSeconds(80.0));
        }

        
        public void SoftReset(TimeSpan timeout)
        {
            string text = "Soft Reset";
            string text2 = "ST 1800";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.WaitForReady(timeout);
            text = "ON";
            text2 = "ST 1801";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.WaitForReady(TimeSpan.FromSeconds(80.0));
        }

        
        public void Stop()
        {
            this.StopHasBeenRequested = true;
        }

        
        public void Pause(bool pause)
        {
        }

        
        public void GetPlateFromTransferStation()
        {
            this.GetFromTransferStation();
            this.WaitForPlateReady(TimeSpan.FromSeconds(45.0));
        }

        
        public void PlacePlateOnTransferStation()
        {
            this.SendToTransferStation();
            this.WaitForPlateReady(TimeSpan.FromSeconds(45.0));
        }

       
        public string FinishPlateLoad(int stack, int shelf, bool readBarcode, int pitch, int shelves)
        {
            this.LastScan = string.Empty;
            string result = string.Empty;
            if (this.UsePlateDetector && !this.IsPlateInNest())
            {
                throw new InvalidOperationException("Can not load plate because no plate was detected in the nest.");
            }
            //this.AdjustPitch(stack, shelves, pitch);
            stack.ToString();
            shelf.ToString();
            this.SetStack(stack);
            this.SetShelf(shelf);
            Thread.Sleep(1000);
            this.PerformLoad();
            Thread.Sleep(5000);
            this.WaitForReady(TimeSpan.FromSeconds(45.0));
            this.CloseGate();
            this.WaitForReady(TimeSpan.FromSeconds(45.0));
            if (this.UseBarcodeReader && readBarcode)
            {
                //this.SetBarcodeOffset();
                this.PositionForBarcodeRead();
                Thread.Sleep(350);
                this.SetStack(stack);
                this.SetShelf(shelf);
                this.WaitForReady(TimeSpan.FromSeconds(30.0));
                this.StartBarcodeRead();
                this.DoBarcodeScanSweep();
                result = this.FinishBarcode(TimeSpan.FromSeconds(3.0));
                this.EndPositionForBarcodeRead();
            }
            if (!this.UseBarcodeReader && readBarcode)
            {
                throw new InvalidOperationException("Could not read barcode. Make sure because barcode reader port is set in instrument properties.");
            }
            if (this.UsePlateDetector && this.IsPlateInNest())
            {
                throw new InvalidOperationException("Plate is detected in nest after load command");
            }
            return result;
        }

        
        public string LoadPlate(int stack, int shelf, bool readBarcode, int pitch, int shelves, bool fromHandoff = true, bool ignoreSensor = false)
        {
            this.LastScan = string.Empty;
            string result = string.Empty;
            if (this.UsePlateDetector && fromHandoff && !this.IsPlateInNest() && !ignoreSensor)
            {
                throw new InvalidOperationException("Can not load plate because no plate was detected in the nest.");
            }
            this.EnsureNotInBarcodeReadState();
            //this.AdjustPitch(stack, shelves, pitch);
            stack.ToString();
            shelf.ToString();
            this.SetStack(stack);
            this.SetShelf(shelf);
            Thread.Sleep(1000);
            if (fromHandoff)
            {
                this.PerformLoad();
            }
            else
            {
                this.PerformPlace();
            }
            Thread.Sleep(5000);
            this.WaitForReady(TimeSpan.FromSeconds(45.0));
            this.CloseGate();
            this.WaitForReady(TimeSpan.FromSeconds(45.0));
            if (this.UseBarcodeReader && readBarcode)
            {
                //this.SetBarcodeOffset();
                this.PositionForBarcodeRead();
                Thread.Sleep(350);
                this.SetStack(stack);
                this.SetShelf(shelf);
                this.WaitForReady(TimeSpan.FromSeconds(30.0));
                this.StartBarcodeRead();
                this.DoBarcodeScanSweep();
                result = this.FinishBarcode(TimeSpan.FromSeconds(3.0));
                this.EndPositionForBarcodeRead();
            }
            if (!this.UseBarcodeReader && readBarcode)
            {
                throw new InvalidOperationException("Could not read barcode. Make sure because barcode reader port is set in instrument properties.");
            }
            if (this.UsePlateDetector && this.IsPlateInNest())
            {
                throw new InvalidOperationException("Plate is detected in nest after load command");
            }
            return result;
        }

        
        public string GetPlate(int stack, int shelf, bool readBarcode, int pitch, int shelves, bool exitOnPlateReady, string expectedBarcode, bool placeOnHandoff, bool ignoreSensor)
        {
            bool flag = true;
            string plate = this.GetPlate(stack, shelf, readBarcode, pitch, shelves, out flag, exitOnPlateReady, expectedBarcode, placeOnHandoff);
            if (!flag && !ignoreSensor)
            {
                throw new InvalidOperationException("Plate is not detected in nest after unload command");
            }
            return plate;
        }

        
        public string GetPlate(int stack, int shelf, bool readBarcode, int pitch, int shelves, out bool gotPlate, bool exitOnPlateReady = false, string expectedBarcode = null, bool placeOnHandoff = true)
        {
            this.LastScan = string.Empty;
            string result = string.Empty;
            if (this.UsePlateDetector && this.IsPlateInNest())
            {
                throw new InvalidOperationException("Can not get plate because a plate was detected in the nest.");
            }
            this.EnsureNotInBarcodeReadState();
            //this.AdjustPitch(stack, shelves, pitch);
            this.SetStack(stack);
            this.SetShelf(shelf);
            if (this.UseBarcodeReader && readBarcode)
            {
                //this.SetBarcodeOffset();
                this.PositionForBarcodeRead();
                Thread.Sleep(350);
                this.SetStack(stack);
                this.SetShelf(shelf);
                this.WaitForReady(TimeSpan.FromSeconds(30.0));
                this.StartBarcodeRead();
                this.DoBarcodeScanSweep();
                result = this.FinishBarcode(TimeSpan.FromSeconds(3.0));
                this.EndPositionForBarcodeRead();
            }
            else
            {
                result = expectedBarcode;
            }
            this.WaitForReady(TimeSpan.FromSeconds(90.0));
            if (placeOnHandoff)
            {
                this.PerformUnLoad();
            }
            else
            {
                this.PerformPick();
            }
            if (exitOnPlateReady)
            {
                this.WaitForPlateReadyFlat1815(TimeSpan.FromSeconds(90.0));
            }
            else
            {
                this.WaitForReady(TimeSpan.FromSeconds(90.0));
            }
            if (readBarcode)
            {
                this.CloseGate();
                if (exitOnPlateReady)
                {
                    this.WaitForPlateReadyFlat1815(TimeSpan.FromSeconds(90.0));
                }
                else
                {
                    this.WaitForReady(TimeSpan.FromSeconds(90.0));
                }
                this.EndAccess();
            }
            gotPlate = true;
            if (this.UsePlateDetector && placeOnHandoff && !this.IsPlateInNest())
            {
                gotPlate = false;
            }
            if (!gotPlate)
            {
                gotPlate = true;
                Thread.Sleep(2000);
                if (this.UsePlateDetector && placeOnHandoff && !this.IsPlateInNest())
                {
                    gotPlate = false;
                }
            }
            return result;
        }

        
        internal string ScanBarcodeAt(int stack, int shelf, int pitch, int shelves, TimeSpan timeout, out bool platePresent, int settlingTimeMilliseconds = 0)
        {
            if (!this.UseBarcodeReader)
            {
                throw new Exception("Cannot scan barcodes without barcode reader enabled. Please verify barcode scanner COM port.");
            }
            this.LastScan = string.Empty;
            string text = string.Empty;
            //this.SetBarcodeOffset();
            //this.AdjustPitch(stack, shelves, pitch);
            this.SetStack(stack);
            this.SetShelf(shelf);
            if (settlingTimeMilliseconds > 0)
            {
                Thread.Sleep(settlingTimeMilliseconds);
            }
            this.FastWaitForReady(TimeSpan.FromSeconds(30.0));
            if (this.UseCassettePlatePresenceSensor)
            {
                this.ReadCassettePlatePresenceSensor(out platePresent);
                if (!platePresent)
                {
                    this.Log("No plate is present so barcode scan will be skipped.");
                    return "";
                }
            }
            else
            {
                platePresent = false;
            }
            for (int i = 0; i < 3; i++)
            {
                this.StartBarcodeRead();
                try
                {
                    text = this.FinishBarcode(timeout);
                }
                catch (TimeoutException)
                {
                    if (this.BarcodeSearch)
                    {
                        this.Log("Retrying failed barcode read. Implementing barcode search");
                        this.StartBarcodeRead();
                        this.DoBarcodeScanSweep();
                        text = this.FinishBarcode(timeout);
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
                    this.BarcodeReadFailureCount = 0;
                    break;
                }
                if (this.BarcodeReadFailureCount >= 5)
                {
                    break;
                }
            }
            if (string.IsNullOrEmpty(text))
            {
                this.BarcodeReadFailureCount++;
            }
            this.Log(string.Concat(new string[]
            {
                "Scanning at ",
                stack.ToString(),
                ", ",
                shelf.ToString(),
                " - ",
                text
            }));
            return text;
        }

        
        public void StartBarcodeRead()
        {
            string empty = string.Empty;
            if (this.UseBarcodeReader)
            {
                try
                {
                    while (this.BarcodePort.BytesToRead > 0)
                    {
                        this.BarcodePort.ReadByte();
                        Thread.Sleep(5);
                    }
                    this.Log("Sending Barcode Read Command: LON");
                    this.BarcodePort.WriteLine("LON");
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Could Send barcode read trigger: " + ex.Message);
                }
            }
        }

        
        public string FinishBarcode(TimeSpan timeout)
        {
            string text = string.Empty;
            if (this.UseBarcodeReader)
            {
                try
                {
                    this.BarcodePort.ReadTimeout = (int)timeout.TotalMilliseconds;
                    while (string.IsNullOrWhiteSpace(text))
                    {
                        text = this.BarcodePort.ReadLine();
                        string text2 = text;
                        this.Log("Scan Barcode Results: " + text);
                        if (text.Trim() == "ERROR")
                        {
                            text = string.Empty;
                        }
                        else
                        {
                            text = text2;
                        }
                    }
                }
                catch (TimeoutException)
                {
                    this.BarcodeReadFailureCount++;
                    this.Log("Timeout waiting for barcode read");
                    this.BarcodePort.WriteLine("LOFF");
                    if (this.BarcodeSearch)
                    {
                        throw;
                    }
                    return string.Empty;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Could not read barcode: " + ex.Message);
                }
                return text;
            }
            return text;
        }

        
        public void SendRecvBarcodeReader(string send, double timeoutSec, out string recv)
        {
            recv = string.Empty;
            if (!this.UseBarcodeReader)
            {
                throw new InvalidOperationException("The barcode reader option is not enabled.");
            }
            try
            {
                this.BarcodePort.WriteLine(send);
                Thread.Sleep((int)(timeoutSec * 1000.0));
                recv = this.BarcodePort.ReadLine();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Timeout waiting for barcode response: " + ex.Message);
            }
        }

        
        public List<ShelfRow> InventoryToDataBase(List<ShelfRow> shelvesToScan, Dictionary<string, int> hotelLookup, StorageManager manager, TimeSpan timeout, int settlingTimeMilliseconds)
        {
            if (!this.UseBarcodeReader)
            {
                throw new Exception("Cannot scan barcodes without barcode reader enabled. Please verify barcode scanner COM port.");
            }
            List<ShelfRow> list = new List<ShelfRow>();
            this.StopHasBeenRequested = false;
            this.PositionForBarcodeRead();
            Thread.Sleep(350);
            ShelfRow shelfRow = Enumerable.FirstOrDefault<ShelfRow>(shelvesToScan);
            if (shelfRow != null)
            {
                int hotel_Physical_Position = shelfRow.Hotel_Physical_Position;
                this.SetStack(hotel_Physical_Position);
                this.SetShelf(shelfRow.Shelf);
                this.WaitForReady(TimeSpan.FromSeconds(30.0));
                Thread.Sleep(1000);
            }
            foreach (ShelfRow shelfRow2 in shelvesToScan)
            {
                string barcode = string.Empty;
                try
                {
                    int stack = hotelLookup[shelfRow2.Hotel];
                    int pitch = this.CalculatePitch(manager.GetHotelPitch(shelfRow2));
                    bool flag;
                    barcode = this.ScanBarcodeAt(stack, shelfRow2.Shelf, pitch, manager.GetHotelShelfCount(shelfRow2), timeout, out flag, settlingTimeMilliseconds);
                }
                catch (Exception)
                {
                    barcode = string.Empty;
                }
                list.Add(new ShelfRow
                {
                    Hotel = shelfRow2.Hotel,
                    Shelf = shelfRow2.Shelf,
                    Barcode = barcode
                });
                if (this.StopHasBeenRequested)
                {
                    this.EndPositionForBarcodeRead();
                    return list;
                }
            }
            this.EndPositionForBarcodeRead();
            return list;
        }

        
        public void PositionForBarcodeRead()
        {
            string text = "Position for Barcode Read";
            string text2 = "ST 1910";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void EndPositionForBarcodeRead()
        {
            string text = "End Position for Barcode Read";
            string text2 = "RS 1910";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void EnsureNotInBarcodeReadState()
        {
            string text = "Check if in Barcode Read mode";
            string text2 = "RD 1910";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            if (text3.Trim() == "1")
            {
                this.EndPositionForBarcodeRead();
            }
        }

        
        private void DoBarcodeScanSweep()
        {
            if (!this.BarcodeSearch)
            {
                return;
            }
            string text = "Barcode Sweep";
            string text2 = "ST 1710";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            this.FastWaitForReady(TimeSpan.FromSeconds(15.0));
        }

       
        private void SetBarcodeOffset()
        {
            if (!this.UseOffset)
            {
                return;
            }
            string text = "Set Barcode Z Offset";
            string text2 = "WR DM27 " + this.BarcodeOffset.ToString();
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        private void ReadCassettePlatePresenceSensor(out bool platePresent)
        {
            platePresent = true;
            string text = "Read Plate Presence Sensor";
            if (!this.UseCassettePlatePresenceSensor)
            {
                this.Log("'" + text + "' option is not allowed.");
                return;
            }
            string text2 = "RD 1808";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            int num;
            if (!int.TryParse(text3.Trim(), out num))
            {
                throw new InvalidCastException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Invalid return: ",
                    text3
                }));
            }
            platePresent = (num == 1);
        }

        
        public void SetStack(int stackNumber)
        {
            string text = "Set Stack Number";
            string text2 = "WR DM0 " + stackNumber.ToString();
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

     
        public void SetShelf(int shelfNumber)
        {
            string text = "Set Shelf Number";
            string text2 = "WR DM5 " + shelfNumber.ToString();
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void PerformLoad()
        {
            string text = "Perform Load";
            string text2 = "ST 1904";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void PerformUnLoad()
        {
            string text = "Perform UnLoad";
            string text2 = "ST 1905";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void PerformPick()
        {
            string text = "Perform Pick";
            string text2 = "ST 1908";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void PerformPlace()
        {
            string text = "Perform UnLoad";
            string text2 = "ST 1909";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

      
        public void SendToTransferStation()
        {
            string text = "Send To Transfer Station";
            string text2 = "ST 1906";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void GetFromTransferStation()
        {
            string text = "Get From Transfer Station";
            string text2 = "ST 1907";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void OpenGate()
        {
            string text = "Open Gate";
            string text2 = "ST 1901";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void CloseGate()
        {
            string text = "Close Gate";
            string text2 = "ST 1902";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void EndAccess()
        {
            string text = "End Access";
            string text2 = "ST 1903";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void AdjustPitch(int stack, int shelves, int pitch)
        {
            if (this.SetPitch)
            {
                string text = "Adjust Pitch";
                this.SetStack(stack);
                this.FastWaitForReady(TimeSpan.FromSeconds(30.0));
                string text8 = "WR DM22 15200";
                string text4 = "WR DM24 15050";
                string text5 = "WR DM20 130";
                string text6 = "WR DM48 22";

                string text2 = "WR DM23 " + pitch.ToString();
                this.Log(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    ": SENDING '",
                    text2,
                    "'"
                }));
                string text3 = this.WriteMessage(text2, 50);
                string text81 = this.WriteMessage(text8, 50);
                string text41 = this.WriteMessage(text4, 50);
                string text51 = this.WriteMessage(text5, 50);
                string text61 = this.WriteMessage(text6, 50);
                this.Log(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    ": RECEIVED '",
                    text3,
                    "'"
                }));
                string empty = string.Empty;
                if (this.ParseError(text3, out empty, "ok"))
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        this.ThisDriver,
                        " - ",
                        text,
                        " Received an error: ",
                        empty
                    }));
                }
            }
        }

        
        public double ReadCurrentCO2()
        {
            string text = "Read Current CO2";
            string text2 = "RD DM984";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.01;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public double ReadTargetCO2()
        {
            string text = "Read Target CO2";
            string text2 = "RD DM894";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.01;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public void SetTargetCO2(double targetPercentage)
        {
            string text = "Set Target CO2";
            string str = ((int)(targetPercentage * 100.0)).ToString("D4").Substring(0, 4);
            string text2 = "WR DM894 " + str;
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public double ReadCurrentHumidity()
        {
            string text = "Read Current Humidity";
            string text2 = "RD DM983";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.1;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public double ReadSetHumidity()
        {
            string text = "Read Target Humidity";
            string text2 = "RD DM893";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.1;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public void SetTargetHumidity(double targetPercentage)
        {
            string text = "Set Target Humidity";
            string str = ((int)(targetPercentage * 10.0)).ToString("D4").Substring(0, 4);
            string text2 = "WR DM893 " + str;
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public double ReadCurrentN2()
        {
            string text = "Read Current N2";
            string text2 = "RD DM985";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.01;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public double ReadTargetN2()
        {
            string text = "Read Target N2";
            string text2 = "RD DM895";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.01;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

       
        public void SetTargetN2(double targetPercentage)
        {
            string text = "Set Target N2";
            string str = ((int)(targetPercentage * 100.0)).ToString("D4").Substring(0, 4);
            string text2 = "WR DM895 " + str;
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public double ReadCurrentTemperature()
        {
            string text = "Read Current Temperature";
            string text2 = "RD DM982";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.1;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public double ReadSetTemperature()
        {
            string text = "Read Target Temperature";
            string text2 = "RD DM890";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            double num;
            if (double.TryParse(text3.Trim(), out num))
            {
                return num * 0.1;
            }
            throw new InvalidCastException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Invalid return: ",
                text3
            }));
        }

        
        public void SetTargetTemperature(double targetDegreesCelcius)
        {
            string text = "Set Target Temp";
            string str = ((int)(targetDegreesCelcius * 10.0)).ToString("D4").Substring(0, 4);
            string text2 = "WR DM890 " + str;
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void TurnOnPlateVerification()
        {
            string text = "Turn On Plate Verification";
            string text2 = "ST 1613";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void TurnOffPlateVerification()
        {
            string text = "Turn Off Plate Verification";
            string text2 = "RS 1613";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        private bool IsPlateInNest()
        {
            string text = "Verify Plate Present";
            if (!this.UsePlateDetector)
            {
                throw new InvalidOperationException("Can not detect plate in nest when Use Plate Detector is not selected.");
            }
            string text2 = "RD 1813";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            if (text3.Trim() == "0")
            {
                return false;
            }
            if (text3.Trim() == "1")
            {
                return true;
            }
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
            throw new InvalidOperationException(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                " Received an unexpected response: '",
                text3,
                "'"
            }));
        }

        
        public void TurnOnBarcodeReader()
        {
            string text = "Turn On Barcode Reader";
            string text2 = "ST 1712";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void TurnOffBarcodeReader()
        {
            string text = "Reset/Turn Off Barcode Reader";
            string text2 = "ST 1713";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void TurnShakerOn()
        {
            string text = "Turn Shaker On";
            string text2 = "ST 1907";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void TurnShakerOff()
        {
            string text = "Turn Shaker Off";
            string text2 = "RS 1907";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void ActivateShaker()
        {
            string text = "Activate Shaker";
            string text2 = "ST 1913";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void StopShaker()
        {
            string text = "Stop Shaker";
            string text2 = "RS 1913";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

      
        public void SetShakerSpeed(int speed)
        {
            string text = "Set Shaker Speed";
            if (speed < 1 || speed > 100)
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " must set speed between 1 and 100. Speed argument was: ",
                    speed.ToString()
                }));
            }
            string text2 = "WR DM39 " + speed.ToString();
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "ok"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void InitializePort(string portName, string barcodePort)
        {
            this.PortHasBeenInitialized = false;
            if (this.Port != null)
            {
                this.Port.Dispose();
            }
            this.Port = new SerialPort(portName, 9600, Parity.Even, 8);
            this.Port.NewLine = "\n";
            this.Port.ReadTimeout = this.ReadTimeoutInMS;
            this.Port.DtrEnable = true;
            this.Port.RtsEnable = true;
            this.Port.Open();
            Thread.Sleep(100);
            this.BarcodePort = null;
            if (this.UseBarcodeReader)
            {
                this.BarcodePort = new SerialPort(barcodePort, 9600, Parity.Even, 7, StopBits.One);
                this.BarcodePort.ReadTimeout = 5000;
                this.BarcodePort.NewLine = "\r";
                this.BarcodePort.Open();
            }
            this.LastScan = string.Empty;
            this.PortHasBeenInitialized = true;
            if (this.PortHasBeenInitialized)
            {
                this.Log(this.ThisDriver + " - Port Has Been Initialized");
            }
        }

        
        public void RunStartupConfig()
        {
            if (File.Exists(this.StartupConfigFile))
            {
                this.Log("Loading Startup Configuration File: " + this.StartupConfigFile);
                this.parseAndSendCommandsFromFile();
                return;
            }
            this.Log("Startup Configuration File, " + this.StartupConfigFile + ", does  not exist.");
        }

        
        private void parseAndSendCommandsFromFile()
        {
            foreach (string text in Enumerable.ToList<string>(new StreamReader(this.StartupConfigFile).ReadToEnd().Trim().Split(new char[]
            {
                '\n'
            })))
            {
                string[] array = Enumerable.ToArray<string>(text.Trim().Split(new char[]
                {
                    ','
                }));
                double timeoutSeconds = 60.0;
                if (array.Length > 2)
                {
                    timeoutSeconds = double.Parse(array[2].Trim());
                }
                this.SendCommandAndCheckResponse(array[0], array[1], timeoutSeconds);
            }
        }

        
        private void SendCommandAndCheckResponse(string command, string expectedResponse, double timeoutSeconds)
        {
            this.Log(this.ThisDriver + " - SENDING: " + command);
            this.Port.NewLine = "\r";
            this.Port.WriteLine(command);
            this.Port.NewLine = "\r\n";
            string text = this.Port.ReadLine();
            this.Port.NewLine = "\r";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                command,
                ": RECEIVED '",
                text,
                "'"
            }));
            if (text != expectedResponse)
            {
                this.Log(string.Concat(new string[]
                {
                    "Unexpected Response - RECEIVED: ",
                    text,
                    ". EXPECTED: ",
                    expectedResponse,
                    "."
                }));
            }
            string empty = string.Empty;
            if (this.ParseError(text, out empty, expectedResponse))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    command,
                    " Received an error: ",
                    empty
                }));
            }
            if (timeoutSeconds != -1.0)
            {
                this.WaitForReady(TimeSpan.FromSeconds(timeoutSeconds));
            }
        }

        
        public string WriteMessage(string message, int delayMs = 50)
        {
            string text = "Write Message";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                message,
                "'"
            }));
            this.Port.NewLine = "\r";
            this.Port.WriteTimeout = 30000;
            this.Port.WriteLine(message);
            this.Port.NewLine = "\r\n";
            string text2 = this.Port.ReadLine();
            this.Port.NewLine = "\r";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text2,
                "'"
            }));
            Thread.Sleep(delayMs);
            return text2;
        }

       
        public void OpenCommunication()
        {
            string text = "Open Communications";
            string text2 = "CR";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "CC"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

        
        public void CloseCommunication()
        {
            string text = "Close Communications";
            string text2 = "CQ";
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": SENDING '",
                text2,
                "'"
            }));
            string text3 = this.WriteMessage(text2, 50);
            this.Log(string.Concat(new string[]
            {
                this.ThisDriver,
                " - ",
                text,
                ": RECEIVED '",
                text3,
                "'"
            }));
            string empty = string.Empty;
            if (this.ParseError(text3, out empty, "cf"))
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    this.ThisDriver,
                    " - ",
                    text,
                    " Received an error: ",
                    empty
                }));
            }
        }

       
        public void WaitForReady(TimeSpan timeout)
        {
            DateTime t = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = this.WriteMessage("RD 1915", 50);
            while (text.Trim() != "1")
            {
                if (DateTime.Now > t)
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        this.ThisDriver,
                        " - Wait For Ready has timed out. Last status polled: ",
                        text,
                        " Wait time: ",
                        timeout.ToString()
                    }));
                }
                if (this.StopHasBeenRequested)
                {
                    this.Log("Stop has been requested, ending WaitForReady.");
                    return;
                }
                text = this.WriteMessage("RD 1915", 50);
                Thread.Sleep(450);
            }
        }

       
        public void WaitForPlateReady(TimeSpan timeout)
        {
            DateTime t = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = this.WriteMessage("RD 1815", 50);
            while (text.Trim() != "1")
            {
                if (DateTime.Now > t)
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        this.ThisDriver,
                        " - Wait For Plate Ready has timed out. Last status polled: ",
                        text,
                        " Wait time: ",
                        timeout.ToString()
                    }));
                }
                if (this.StopHasBeenRequested)
                {
                    this.Log("Stop has been requested, ending WaitForPlateReady.");
                    return;
                }
                text = this.WriteMessage("RD 1815", 50);
                Thread.Sleep(200);
            }
        }

        
        public void FastWaitForReady(TimeSpan timeout)
        {
            DateTime t = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = this.WriteMessage("RD 1915", 50);
            while (text.Trim() != "1")
            {
                if (DateTime.Now > t)
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        this.ThisDriver,
                        " - Wait For Ready has timed out. Last status polled: ",
                        text,
                        " Wait time: ",
                        timeout.ToString()
                    }));
                }
                if (this.StopHasBeenRequested)
                {
                    this.Log("Stop has been requested, ending FastWaitForReady.");
                    return;
                }
                text = this.WriteMessage("RD 1915", 50);
                if (text.Trim() != "1")
                {
                    Thread.Sleep(100);
                }
            }
        }

        
        public void WaitForPlateReadyFlat1815(TimeSpan timeout)
        {
            DateTime t = DateTime.Now + timeout;
            Thread.Sleep(250);
            string text = this.WriteMessage("RD 1815", 50);
            while (text.Trim() != "1")
            {
                if (DateTime.Now > t)
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        this.ThisDriver,
                        " - Wait For Ready has timed out. Last status polled: ",
                        text,
                        " Wait time: ",
                        timeout.ToString()
                    }));
                }
                if (this.StopHasBeenRequested)
                {
                    this.Log("Stop has been requested, ending WaitForReadyFlat1815.");
                    return;
                }
                text = this.WriteMessage("RD 1815", 50);
                Thread.Sleep(100);
            }
        }

        
        public bool ParseError(string response, out string error, string expectedResponse)
        {
            error = string.Empty;
            if (response.Trim().ToLower() == expectedResponse.ToLower())
            {
                return false;
            }
            error = error + "Error: " + response + " = ";
            if (response.Trim().ToLower() == "e0")
            {
                error += "Relay Error: Check communications";
            }
            else if (response.Trim().ToLower() == "e1")
            {
                error += "Invalid command: Check communications";
            }
            else if (response.Trim().ToLower() == "e2")
            {
                error += "Program error: Restart device";
            }
            else if (response.Trim().ToLower() == "e3")
            {
                error += "Hardware error: Restart device";
            }
            else if (response.Trim().ToLower() == "e4")
            {
                error += "Write Protected Error";
            }
            else if (response.Trim().ToLower() == "e5")
            {
                error += "Base Unit Error";
            }
            if (string.IsNullOrEmpty(error))
            {
                string text = this.WriteMessage("RD 1814", 50);
                int num = 0;
                if (!int.TryParse(text, out num))
                {
                    error = error + "Unrecognized code: " + text;
                }
                if (num == 0)
                {
                    return false;
                }
                if (num < 200)
                {
                    string str = error;
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str + internalError.ToString();
                }
                else if (num < 300)
                {
                    string str2 = error;
                    string str3 = "Eport Plate error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str2 + str3 + internalError.ToString();
                }
                else if (num < 400)
                {
                    string str4 = error;
                    string str5 = "Exit Plate error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str4 + str5 + internalError.ToString();
                }
                else if (num < 500)
                {
                    string str6 = error;
                    string str7 = "Barcode Reader error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str6 + str7 + internalError.ToString();
                }
                else if (num < 600)
                {
                    string str8 = error;
                    string str9 = "Place Plate error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str8 + str9 + internalError.ToString();
                }
                else if (num < 700)
                {
                    string str10 = error;
                    string str11 = "Enter Plate error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str10 + str11 + internalError.ToString();
                }
                else if (num < 800)
                {
                    string str12 = error;
                    string str13 = "Pick Plate error: ";
                    IncubatorDriver.InternalError internalError = (IncubatorDriver.InternalError)num;
                    error = str12 + str13 + internalError.ToString();
                }
                else
                {
                    error = error + "Unrecognized code: " + text;
                }
            }
            return true;
        }

       
        public void ClosePort()
        {
            try
            {
                if (this.Port != null)
                {
                    try
                    {
                        if (this.Port.IsOpen)
                        {
                            this.Port.Close();
                        }
                    }
                    finally
                    {
                        this.Port.Dispose();
                        this.Port = null;
                    }
                }
                if (this.BarcodePort != null)
                {
                    if (this.BarcodePort.IsOpen)
                    {
                        this.BarcodePort.Close();
                    }
                    this.BarcodePort.Dispose();
                    this.BarcodePort = null;
                }
                this.PortHasBeenInitialized = false;
            }
            catch (Exception ex)
            {
                this.Log(string.Concat(new string[]
                {
                    "Exception while closing port in ",
                    this.ThisDriver,
                    ".ClosePort():",
                    Environment.NewLine,
                    ex.Message
                }));
            }
        }

        
        private void Log(string text)
        {
            if (this.LogAction != null)
            {
                this.LogAction(text);
            }
        }

       
        public void Dispose()
        {
            this.Dispose(true);
        }

        
        public void Close()
        {
            try
            {
                if (this.HasShaker)
                {
                    this.TurnShakerOff();
                    Thread.Sleep(500);
                }
                this.CloseCommunication();
            }
            finally
            {
                this.ClosePort();
            }
        }

        
        protected virtual void Dispose(bool disposing)
        {
            if (!this.HasBeenDisposed && disposing)
            {
                this.Close();
            }
            this.HasBeenDisposed = true;
            this.HasBeenInitialized = false;
        }

        
        public int CalculatePitch(double pitchInMM)
        {
            double num = 34.0;
            return (int)(pitchInMM * num);
        }

        
        private string ThisDriver = "STX Incubator (Serial)";

        
        private bool PortHasBeenInitialized;

        
        private int ReadTimeoutInMS = 3000;

       
        private SerialPort Port;

        
        private SerialPort BarcodePort;

        
        private string LastScan = string.Empty;

        
        private object Locker = new object();

        
        private bool UsePlateDetector = true;

       
        private bool HasShaker;

        
        private bool UseBarcodeReader = true;

        
        private int ShakingSpeed = 10;

        
        public string StackDefinitionFile;

        
        public string StartupConfigFile;

        
        private Action<string> LogAction;

        
        private int BarcodeReadFailureCount;

       
        private string DataRecieved = string.Empty;

        
        private enum InternalError
        {
            
            GeneralHandling = 1,
           
            GateOpen = 7,
           
            GateClose,
            
            GeneralLiftPositioning,
            
            UserAccess,
            
            StackerSlot,
            
            RemoteAccsesLevel,
            
            PlateTransferDetection,
            
            LiftInitialization,
            
            PlateOnShovel,
            
            NoPlateOnShovel,
            
            NoRecovery,
            
            ImportPlateStackerPosition = 100,
            
            ImportPlateHandlerTransferTurnOut,
           
            ImportPlateShovelTransferOuter,
            
            ImportPlateLiftTransfer,
            
            ImportPlateShovelTransferInner,
            
            ImportPlateHandlerTransferTurnIn,
            
            ImportPlateLiftStackerTravel,
            
            ImportPlateShovelStackerFront,
            
            ImportPlateLiftStackerPlace,
            
            ImportPlateShovelStackerInner,
            
            ImportPlateLiftTravelBack,
            
            ImportPlateLiftInit,
            
            LiftStackerTravel = 200,
            
            ShovelStackerFront,
            
            LiftStackerImport,
            
            ShovelStackerInner,
            
            LiftTransferPositioning,
            
            HandlerTransferTurnOut,
            
            ShovelTransferOuter,
            
            LiftTransferPlace,
           
            ShovelTransferInner,
           
            HandlerTransferTurnIn,
           
            LiftTravelBack,
            
            LiftInitializing
        }
    }
}
