using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    internal class MovePlateParametersViewModel : BindableBase
    {
        private ProgramManager ProgramManager;

        private ObservableCollection<string> VariablesPrivate;

        private ObservableCollection<string> VariableNamesPrivate;

        private StringVariable SourceNestPrivate;

        private StringVariable DestinationNestPrivate;

        private Command Command;

        public ObservableCollection<string> Variables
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

        public ObservableCollection<string> VariableNames
        {
            get
            {
                return VariableNamesPrivate;
            }
            set
            { 
                SetProperty(ref VariableNamesPrivate, value);
            }
        }

        public string SourceNest
        {
            get
            {
                return SourceNestPrivate.GetValue();
            }
            set
            {
                if (SourceNestPrivate.GetValue() != value)
                {
                    SourceNestPrivate.BaseValue = value;
                    RaisePropertyChanged("SourceNest");
                }
            }
        }

        public string DestinationNest
        {
            get
            {
                return DestinationNestPrivate.GetValue();
            }
            set
            {
                if (DestinationNestPrivate.GetValue() != value)
                {
                    DestinationNestPrivate.BaseValue = value;
                    RaisePropertyChanged("DestinationNest");
                }
            }
        }

        public MovePlateParametersViewModel(Command command)
        {
            Command = command;
            SourceNestPrivate = command.InputParameters.Get("Source Nest") as StringVariable;
            DestinationNestPrivate = command.InputParameters.Get("Destination Nest") as StringVariable;
            ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            Variables = new ObservableCollection<string>(from v in ProgramManager.CurrentProgram.StringVariables
                                                         orderby v.Name
                                                         select v.InsertionName);
            VariableNames = new ObservableCollection<string>(from v in ProgramManager.CurrentProgram.StringVariables
                                                             orderby v.Name
                                                             select v.Name);
        }

        protected  string CheckForError(string propertyName)
        {
            if (propertyName == "SourceNest" && string.IsNullOrEmpty(SourceNest))
            {
                return "Please enter the name of the source nest.";
            }
            if (propertyName == "DestinationNest" && string.IsNullOrEmpty(DestinationNest))
            {
                return "Please enter the name of the destination nest.";
            }
            return null;
        }

        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            foreach (string item in new List<string>
            {
                CheckForError("SourceNest"),
                CheckForError("DestinationNest")
            })
            {
                if (!string.IsNullOrEmpty(item))
                {
                    errors.Add(new ValidationError(item, Command));
                    result = false;
                }
            }
            return result;
        }
    }
}
