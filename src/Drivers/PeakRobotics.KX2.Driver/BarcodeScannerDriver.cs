
using BioFoundry.ApplicationManager.Loggers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Windows; 

namespace PeakRobotics.KX2.Driver
{
    internal class BarcodeScannerDriver
    {
        private string LastScan = string.Empty;

        private object Locker = new object();

        private SerialPort Port;

        private Dictionary<string, string> TerminationCharacters = new Dictionary<string, string>
        {
            { "CR", "\r" },
            { "LF", "\n" },
            { "CR LF", "\r\n" },
            { "Tab", "\t" }
        };

        public string TerminationCharacter = "\r";

        private string DataRecieved = string.Empty;

        public string Trigger { get; set; }

        public BarcodeScannerDriver()
        {
            Trigger = "LON";
        }

        public string ScanBarcode(bool errorIfNotScanned, double timeoutSeconds)
        {
            LastScan = string.Empty;
            while (Port.BytesToRead > 0)
            {
                Port.ReadByte();
            }
            Log.Trace("Sending barcode read trigger character: " + Trigger);
            Port.WriteLine(Trigger);
            Port.ReadTimeout = (int)TimeSpan.FromSeconds(timeoutSeconds).TotalMilliseconds;
            try
            {
                LastScan = Port.ReadLine();
            }
            catch (Exception exception)
            {
                //ExceptionSwallower.Swallow(exception);
                LastScan = "ERROR";
                if (errorIfNotScanned)
                {
                    throw new InvalidOperationException("Barcode Read timed out.  No barcode was scanned.");
                }
            }
            if (LastScan.ToUpper() == "ERROR" && errorIfNotScanned)
            {
                throw new InvalidOperationException("Error reading barcode.");
            }
            Log.Trace("Read barcode: " + LastScan);
            return LastScan;
        }

        public void Initialize(string comPort, int baudRate)
        {
            if (Port != null && Port.IsOpen)
            {
                try
                {
                    Port.Close();
                    GC.ReRegisterForFinalize(Port.BaseStream);
                }
                catch
                {
                }
            }
            Port = null;
            Port = new SerialPort(comPort, baudRate);
            Port.NewLine = TerminationCharacter;
            LastScan = string.Empty;
            Port.Open();
            GC.SuppressFinalize(Port.BaseStream);
        }

        public void Shutdown()
        {
            try
            {
                if (Port != null && Port.IsOpen)
                {
                    Port.Close();
                }
                Port = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error shutting down Barcode Scanner: " + ex.Message);
            }
        }
    }
}
