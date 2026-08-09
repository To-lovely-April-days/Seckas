using BioFoundry.ApplicationManager.UI;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Loggers
{
    [Export]
    public class LogMonitor : BindableBase
    {  
        public bool IsEnabled { get; set; }
         
        private string _ProgramChangeLogText;
        public string ProgramChangeLogText
        {
            get
            {
                return _ProgramChangeLogText;
            }
            set
            {
               SetProperty(ref _ProgramChangeLogText, value);
            }
        }

        private string _DiagnosticsLogText;
        public string DiagnosticsLogText
        {
            get
            {
                return _DiagnosticsLogText;
            }
            set
            {
                SetProperty(ref _DiagnosticsLogText, value);
            }
        }


        private string _InstrumentTraceLogText;
        public string InstrumentTraceLogText
        {
            get
            {
                return _InstrumentTraceLogText;
            }
            set
            {
              SetProperty(ref _InstrumentTraceLogText, value);
            }
        }

        private string _ExceptionsLogText;
        public string ExceptionsLogText
        {
            get
            {
                return _ExceptionsLogText;
            }
            set
            {
                SetProperty(ref _ExceptionsLogText, value);
            }
        }

        public XRelayCommand ClearProgramChangeLog { get; set; } 
        public XRelayCommand ClearInstrumentTraceLog { get; set; } 
        public XRelayCommand ClearDiagnosticsLog { get; set; } 
        public XRelayCommand ClearExceptionsLog { get; set; }

        public LogMonitor()
        {
            ClearProgramChangeLog = new XRelayCommand(delegate
            {
                ProgramChangeLogText = string.Empty;
            });
            ClearInstrumentTraceLog = new XRelayCommand(delegate
            {
                InstrumentTraceLogText = string.Empty;
            });
            ClearDiagnosticsLog = new XRelayCommand(delegate
            {
                DiagnosticsLogText = string.Empty;
            });
            ClearExceptionsLog = new XRelayCommand(delegate
            {
                ExceptionsLogText = string.Empty;
            });
        }

        public void AddToProgramChangeLog(string text)
        {
            if (IsEnabled)
            {
                UIHelper.QueueOnGuiThread(delegate
                {
                    ProgramChangeLogText += text;
                });
            }
        }

        public void AddToInstrumentTraceLog(string text)
        {
            if (IsEnabled)
            {
                UIHelper.QueueOnGuiThread(delegate
                {
                    InstrumentTraceLogText += text;
                });
            }
        }

        public void AddToDiagnosticsLog(string text)
        {
            if (IsEnabled)
            {
                UIHelper.QueueOnGuiThread(delegate
                {
                    DiagnosticsLogText += text;
                });
            }
        }

        public void AddToExceptionsLog(string text)
        {
            if (IsEnabled)
            {
                UIHelper.QueueOnGuiThread(delegate
                {
                    ExceptionsLogText += text;
                });
            }
        }
    }
}
