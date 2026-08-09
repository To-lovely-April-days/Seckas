using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class WriteToFileCommand:Command
    {
        public WriteToFileCommand()
        {
            base.Name = "Write To File";
            this.PaletteIndex = 10.0;
            base.Info = "Use to record data. Provide a file path or use a variable which can easily be set using the User Input command or a screen.";
            StringVariable item = new StringVariable("File Name")
            {
                BaseValue = "{User's Log File}"
            };
            StringVariable item2 = new StringVariable("Text");
            BooleanVariable booleanVariable = new BooleanVariable("Go to Next Line");
            booleanVariable.Value = true;
            BooleanVariable item3 = new BooleanVariable("Overwrite File");
            base.InputParameters.Variables.Add(item);
            base.InputParameters.Variables.Add(item3);
            base.InputParameters.Variables.Add(item2);
            base.InputParameters.Variables.Add(booleanVariable);
            foreach (VariableBase variableBase in base.InputParameters.Variables)
            {
                variableBase.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
                {
                    this.OnPropertyChanged(e.PropertyName);
                };
            }
            base.ImageLocation = "/BioFoundry.ApplicationManager;component/Images/WriteFile.png";
            base.ViewKey = base.GetType().ToString();
            BootStrapper.GetInstance<ViewProvider>().RegisterViewBuilder(base.ViewKey, delegate (ViewContext v, object c)
            {
                //if (v == ViewContext.Properties)
                //{
                //    WriteToFileParametersView writeToFileParametersView = new WriteToFileParametersView();
                //    WriteToFileParametersViewModel dataContext = new WriteToFileParametersViewModel(c as Command);
                //    writeToFileParametersView.DataContext = dataContext;
                //    return new CommandPropertiesTabControlView(writeToFileParametersView, c as Command);
                //}
                //return (c as Command).Name;
                return null;
            });
        }


        public override void Execute()
        {
            string text = base.InputParameters.GetValue<string>("Text");
            string value = base.InputParameters.GetValue<string>("File Name");
            bool value2 = base.InputParameters.GetValue<bool>("Go to Next Line");
            bool value3 = base.InputParameters.GetValue<bool>("Overwrite File");
            if (value2)
            {
                text += Environment.NewLine;
            }
            if (value3)
            {
                File.WriteAllText(value, text);
                return;
            }
            File.AppendAllText(value, text);
        }


        public override string ToString()
        {
            return base.Name + ": " + base.InputParameters.GetValue<string>("File Name");
        }


        public override void SimulateExecution()
        {
            this.Execute();
        }


        public override Command CreateNewInstance()
        {
            return new WriteToFileCommand();
        }


        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (base.IsDisabled)
            {
                return true;
            }
            bool result = true;
            if (!new WriteToFileParametersViewModel(this).IsValid(program, errors))
            {
                result = false;
            }
            if (!base.IsValid(program, errors))
            {
                result = false;
            }
            return result;
        }


        public const string FileName = "File Name";


        public const string Text = "Text";


        public const string AppendNewLine = "Go to Next Line";


        public const string OverwriteFile = "Overwrite File";
    }
}
