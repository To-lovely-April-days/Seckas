using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.ViewModels
{ 
    public interface INotifyPropertyChangedWithRaise : INotifyPropertyChanged
    {
        void RaisePropertyChanged(string propertyName);
    }

    [DataContract]
    public class BaseViewModel : INotifyPropertyChangedWithRaise, INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected Dictionary<string, Func<string>> ErrorCheckFunctions { get; private set; }

        [DataMember]
        public virtual string Error { get; set; }

        public string this[string columnName] => this.CheckForError(columnName);

        public BaseViewModel()
        {
            this.ErrorCheckFunctions = new Dictionary<string, Func<string>>();
            if (BootStrapper.HasBeenInitialized)
                this.InitializeForRunTime();
            else
                this.InitializeForDesignTime();
        }

        public virtual void RegisterModel(object model)
        {
        }

        protected virtual void InitializeForDesignTime()
        {
        }

        protected virtual void InitializeForRunTime()
        {
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged == null)
                return;
            this.PropertyChanged((object)this, new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged<T>(Expression<Func<T>> propertyExpression)
        {
            if (propertyExpression.Body.NodeType != ExpressionType.MemberAccess)
                return;
            this.OnPropertyChanged((propertyExpression.Body as MemberExpression).Member.Name);
        }

        public void RaisePropertyChanged(string propertyName) => this.OnPropertyChanged(propertyName);

        public void RaisePropertyChanged<T>(Expression<Func<T>> propertyExpression) => this.OnPropertyChanged<T>(propertyExpression);

        protected virtual string CheckForError(string propertyName)
        {
            Func<string> func;
            return this.ErrorCheckFunctions != null && this.ErrorCheckFunctions.TryGetValue(propertyName, out func) ? func() : (string)null;
        }
    }
}
