using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager
{
    public class XRelayCommand : DelegateCommand
    {
        public XRelayCommand(Action executeMethode) : base(executeMethode)
        {

        }

        public XRelayCommand(Action executeMethode, Func<bool> canExecuteMethode) : base(executeMethode, canExecuteMethode)
        {

        }

        public override event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    public class XRelayCommand<T> : DelegateCommand<T>
    {

        public XRelayCommand (Action<T> executeMethode) : base(executeMethode)
        {

        }

        public XRelayCommand (Action<T> executeMethode, Func<T,bool> canExecuteMethode) : base(executeMethode, canExecuteMethode)
        {

        }

        public override event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

    }

}
