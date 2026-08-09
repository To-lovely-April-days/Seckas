using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class LogPlateData
    {
        public string TableName { get; set; }

        public InstrumentProcess ProcessName { get; set; }

        public string VariableName { get; set; }

        public LogPlateStatus Status { get; set; }

        public string LogTimeString { get; set; }

        public TimeHolder TimeHolder { get; set; }

        public BarcodeHolder BarcodeHolder { get; set; }

        public bool ClearVariable { get; set; }

        public int CallingLineNumber { get; set; }

        public LogPlateData(string tableName, InstrumentProcess processName, string variableName, LogPlateStatus status, string logTime = "", bool clearVariable = false, TimeHolder timeHolder = null, BarcodeHolder barcodeHolder = null)
        {
            TableName = tableName;
            ProcessName = processName;
            VariableName = variableName;
            Status = status;
            LogTimeString = logTime;
            ClearVariable = clearVariable;
            TimeHolder = timeHolder;
            BarcodeHolder = barcodeHolder;
        }
    }
}
