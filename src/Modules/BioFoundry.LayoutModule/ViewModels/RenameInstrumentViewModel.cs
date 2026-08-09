using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.LayoutModule.Views;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class RenameInstrumentViewModel : BindableBase
    {
        private string InstrumentNamePrivate;

        private bool VariablesPrivate = true;

        private bool TeachPointsPrivate = true;

        private bool SequencesPrivate = true;

        private bool ProceduresPrivate = true;

        private bool CommandsPrivate = true;

        private bool ProcessesPrivate = true;

        private bool TablesPrivate = true;

        private RenameInstrumentWindow window;

        private Instrument Instrument { get; set; }

        public string InstrumentName
        {
            get
            {
                return InstrumentNamePrivate;
            }
            set
            {
              SetProperty(ref InstrumentNamePrivate, value);
            }
        }

        public bool Variables
        {
            get
            {
                return VariablesPrivate;
            }
            set
            {
               SetProperty(ref VariablesPrivate, value);
            }
        }

        public bool TeachPoints
        {
            get
            {
                return TeachPointsPrivate;
            }
            set
            {
               SetProperty(ref TeachPointsPrivate, value);
            }
        }

        public bool Sequences
        {
            get
            {
                return SequencesPrivate;
            }
            set
            {
                SetProperty(ref SequencesPrivate, value);
            }
        }

        public bool Procedures
        {
            get
            {
                return ProceduresPrivate;
            }
            set
            {
               SetProperty(ref ProceduresPrivate, value);
            }
        }

        public bool Commands
        {
            get
            {
                return CommandsPrivate;
            }
            set
            {
              SetProperty(ref CommandsPrivate, value);
            }
        }

        public bool Processes
        {
            get
            {
                return ProcessesPrivate;
            }
            set
            {
               SetProperty(ref ProcessesPrivate, value);
            }
        }

        public bool Tables
        {
            get
            {
                return TablesPrivate;
            }
            set
            {
               SetProperty(ref TablesPrivate, value);
            }
        }

        public XRelayCommand Save { get; private set; }

        public XRelayCommand Cancel { get; private set; }

        public RenameInstrumentViewModel(Instrument instrument)
        {
            Instrument = instrument;
            InstrumentName = instrument.InstanceName;
            Save = new XRelayCommand(delegate
            {
                string instanceName = Instrument.InstanceName;
                string newName = InstrumentName;
                if (BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Instruments.Any((Instrument i) => i.InstanceName.ToLower() == newName.ToLower().Trim()))
                {
                    MessageBox.Show("An instrument with that name already exists");
                }
                else
                {
                    if (instanceName.ToLower().Trim() != newName.ToLower().Trim())
                    {
                        try
                        {
                            Instrument.OnInstrumentRenamed(instanceName, newName, Variables, Sequences, TeachPoints, Procedures, Commands, Processes, Tables);
                        }
                        catch (Exception ex)
                        {
                            Log.LogException(ex, "Renaming " + instanceName + " to " + newName);
                            MessageBox.Show("Error while renaming instrument: " + ex.Message);
                        }
                    }
                    window.Close();
                }
            });
            Cancel = new XRelayCommand(delegate
            {
                window.Close();
            });
            window = new RenameInstrumentWindow();
            window.Owner = Application.Current.MainWindow;
            window.DataContext = this;
            window.ShowDialog();
        }
    }
}
