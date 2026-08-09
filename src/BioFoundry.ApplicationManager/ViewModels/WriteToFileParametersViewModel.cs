using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using Microsoft.Win32;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{
    public class WriteToFileParametersViewModel: Command
    {

        public string FileName
        {
            get
            {
                return this.FileNamePrivate.GetValue();
            }
            set
            {
                if (this.FileNamePrivate.GetValue() != value)
                {
                    this.FileNamePrivate.BaseValue = value;
                    this.OnPropertyChanged("FileName");
                }
            }
        }


        public string Text
        {
            get
            {
                return this.TextPrivate.GetValue();
            }
            set
            {
                if (this.TextPrivate.GetValue() != value)
                {
                    this.TextPrivate.BaseValue = value;
                    this.OnPropertyChanged("Text");
                }
            }
        }


        public bool OverwriteFile
        {
            get
            {
                return this.OverwriteFilePrivate.GetValue();
            }
            set
            {
                if (this.OverwriteFilePrivate.GetValue() != value)
                {
                    this.OverwriteFilePrivate.BaseValue = value.ToString();
                    this.OnPropertyChanged("OverwriteFile");
                }
            }
        }


        public bool AppendNewLine
        {
            get
            {
                return this.AppendNewLinePrivate.GetValue();
            }
            set
            {
                if (this.AppendNewLinePrivate.GetValue() != value)
                {
                    this.AppendNewLinePrivate.BaseValue = value.ToString();
                    this.OnPropertyChanged("AppendNewLine");
                }
            }
        }


        public DelegateCommand<object> Browse { get; set; }


        public ObservableCollection<VariableBase> Variables
        {
            get
            {
                return VariableBase.GetVarsSortedByTypeAndName();
            }
        }


        public ObservableCollection<string> StringVariableNames
        {
            get
            {
                return this.StringVariableNamesPrivate;
            }
            set
            {
                if (this.StringVariableNamesPrivate != value)
                {
                    this.StringVariableNamesPrivate = value;
                    this.OnPropertyChanged("StringVariableNames");
                }
            }
        }


        public VariableBase PasteVariable
        {
            get
            {
                return this.PasteVariablePrivate;
            }
            set
            {
                if (this.PasteVariablePrivate != value)
                {
                    this.PasteVariablePrivate = value;
                    this.OnPropertyChanged("PasteVariable");
                }
            }
        }


        public WriteToFileParametersViewModel(Command command)
        {
            this.Command = command;
            this.FileNamePrivate = (command.InputParameters.Get("File Name") as StringVariable);
            this.TextPrivate = (command.InputParameters.Get("Text") as StringVariable);
            this.OverwriteFilePrivate = (command.InputParameters.Get("Overwrite File") as BooleanVariable);
            this.AppendNewLinePrivate = (command.InputParameters.Get("Go to Next Line") as BooleanVariable);
            if (this.ProgramManager == null)
            {
                this.ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            this.StringVariableNames = this.ProgramManager.CurrentProgram.StringVariableInsertionNames;
            this.StringVariableNames.CollectionChanged += new NotifyCollectionChangedEventHandler(this.StringVariableNames_CollectionChanged);
            this.Browse = new DelegateCommand<object>(delegate (object o)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "All Files (*.*)|*.*|CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt";
                bool? flag = openFileDialog.ShowDialog();
                if (flag != null && flag.Value)
                {
                    this.FileName = openFileDialog.FileName;
                }
            });
        }


        private void StringVariableNames_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            this.OnPropertyChanged("StringVariableNames");
        }


        public void InsertVariableName(int insertionPoint)
        {
            if (this.PasteVariable != null)
            {
                this.Text = this.Text.Insert(insertionPoint, this.PasteVariable.InsertionName);
            }
        }


        protected virtual string CheckForError(string propertyName)
        {
            if (propertyName == "FileName" && string.IsNullOrEmpty(this.FileName))
            {
                return "Please enter the path and name of the file that will be written.";
            }
            return null;
        }


        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            bool result = true;
            foreach (string text in new List<string>
            {
                this.CheckForError("FileName")
            })
            {
                if (!string.IsNullOrEmpty(text))
                {
                    errors.Add(new ValidationError(text, this.Command));
                    result = false;
                }
            }
            return result;
        }


        private StringVariable FileNamePrivate;


        private StringVariable TextPrivate;


        private BooleanVariable OverwriteFilePrivate;


        private BooleanVariable AppendNewLinePrivate;


        private ProgramManager ProgramManager;


        private ObservableCollection<string> StringVariableNamesPrivate;


        private VariableBase PasteVariablePrivate;


        private Command Command;
    }
}
