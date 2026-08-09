using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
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
    internal class RaiseErrorViewModel : BindableBase
    {
        private StringVariable MessagePrivate;

        private ProgramManager ProgramManager;

        private VariableBase PasteVariablePrivate;

        public string Message
        {
            get
            {
                return MessagePrivate.GetValue();
            }
            set
            {
                if (MessagePrivate.GetValue() != value)
                {
                    MessagePrivate.BaseValue = value;
                    RaisePropertyChanged("Message");
                }
            }
        }

        public ObservableCollection<VariableBase> Variables => VariableBase.GetVarsSortedByTypeAndName();

        public VariableBase PasteVariable
        {
            get
            {
                return PasteVariablePrivate;
            }
            set
            {
              SetProperty(ref PasteVariablePrivate, value);
            }
        }

        public RaiseErrorViewModel(Command command)
        {
            MessagePrivate = command.InputParameters.Get("Message") as StringVariable;
        }

        protected  string CheckForError(string propertyName)
        {
            if (propertyName == "Message" && string.IsNullOrEmpty(Message))
            {
                return "Please write the message that this message box will display.";
            }
            return null;
        }

        public void InsertVariableName(int insertionPoint)
        {
            if (PasteVariable != null)
            {
                Message = Message.Insert(insertionPoint, PasteVariable.InsertionName);
            }
        }
    }
}
