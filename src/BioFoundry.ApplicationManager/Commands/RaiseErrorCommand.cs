using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.ApplicationManager.ViewModels;

namespace BioFoundry.ApplicationManager.Commands
{
    [Export(typeof(Command))]
    public class RaiseErrorCommand : Command
    {
        public RaiseErrorCommand()
        {
            base.Name = "Raise Error";
            base.InputParameters.Variables.Add(new StringVariable("Message"));
            base.ImageLocation = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/ErrorImage48.png";
            PaletteIndex = double.MaxValue;
            base.Info = "Shows an error message. This can be used to notify the user of an error that is logical or software in nature rather than an error related to hardware. Place the name of a {variable} in the message to display it's value. Braces must surround the variable name.";
            foreach (VariableBase variable in base.InputParameters.Variables)
            {
                variable.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
                {
                    OnPropertyChanged(e.PropertyName);
                };
            }
            base.ViewKey = GetType().ToString();
            BootStrapper.GetInstance<ViewProvider>().RegisterViewBuilder(base.ViewKey, delegate (ViewContext v, object c)
            {
                if (v == ViewContext.Properties)
                {
                    RaiseErrorParametersView raiseErrorParametersView = new RaiseErrorParametersView();
                    RaiseErrorViewModel raiseErrorViewModel2 = (RaiseErrorViewModel)(raiseErrorParametersView.DataContext = new RaiseErrorViewModel(c as Command));
                    return new CommandPropertiesTabControlView(raiseErrorParametersView, c as Command);
                }
                return (c as Command).Name;
            });
        }

        public override void Execute()
        {
            string value = base.InputParameters.GetValue<string>("Message");
            SystemSounds.Exclamation.Play();
            throw new InvalidOperationException("Error presented by Raise Error Command: " + Environment.NewLine + value);
        }

        public override void SimulateExecution()
        {
            if (base.Clock.IsRealTime)
            {
                Execute();
            }
        }

        public override Command CreateNewInstance()
        {
            return new RaiseErrorCommand();
        }

        public override string ToString()
        {
            string text = base.InputParameters.GetValue<string>("Message");
            if (text.Length > 50)
            {
                text = text.Remove(50);
                text += "...";
            }
            return base.Name + " " + text;
        }
    }
}
