using Prism.Commands;
using Prism.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    internal class PlateProcessTimingImportPromptVM : BindableBase
    {
        public enum ApplyTimingEnum
        {
            Minimum,
            Maximum,
            Average,
            Median
        }

        private string _message;

        private string _dlgTitle;

        public ApplyTimingEnum ApplyTiming { get; private set; }

        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
                RaisePropertyChanged("Message");
            }
        }

        public string DlgTitle
        {
            get
            {
                return _dlgTitle;
            }
            set
            {
                _dlgTitle = value;
                RaisePropertyChanged("DlgTitle");
            }
        }

        public XRelayCommand UseMinimumCommand { get; private set; }

        public XRelayCommand UseMaximumCommand { get; private set; }

        public XRelayCommand UseAverageCommand { get; private set; }

        public XRelayCommand UseMedianCommand { get; private set; }

        public PlateProcessTimingImportPromptVM()
        {
            UseMinimumCommand = new XRelayCommand(delegate
            {
                ApplyTiming = ApplyTimingEnum.Minimum;
            }, null);
            UseMaximumCommand = new XRelayCommand(delegate
            {
                ApplyTiming = ApplyTimingEnum.Maximum;
            }, null);
            UseAverageCommand = new XRelayCommand(delegate
            {
                ApplyTiming = ApplyTimingEnum.Average;
            }, null);
            UseMedianCommand = new XRelayCommand(delegate
            {
                ApplyTiming = ApplyTimingEnum.Median;
            }, null);
        }
    }
}
