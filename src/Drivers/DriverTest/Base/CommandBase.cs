using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DriverTest.Base
{
    public  class CommandBase2 : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            DoExecute?.Invoke(parameter);
        }

        public Action<object> DoExecute { get; set; }
    }

    public class CommandBase : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            this.DoExecute?.Invoke(parameter);
        }
        public Action<object> DoExecute { get; set; }

        public CommandBase() { }
        public CommandBase(Action<object> action)
        {
            DoExecute = action;
        }
    }


    public class RelayCommand<T> : ICommand
    {
        /*---------------------------------------- Fields ---------------------------------------*/
        /// <summary>
        /// 干活的方法
        /// </summary>
        private readonly Action<T> _ExecuteMethod;
        /// <summary>
        /// 判断可以干活的方法
        /// </summary>
        private readonly Func<T, bool> _CanExecuteMethod;
        /// <summary>
        /// 命令正在执行标记
        /// </summary>
        private bool _IsExecuting = false;

        /*------------------------------------- Constructors ------------------------------------*/
        /// <summary>
        /// 主构造器
        /// </summary>
        /// <param name="executeMethod">干活的方法</param>
        /// <param name="canExecuteMethod">判断可以干活的方法</param>
        public RelayCommand(Action<T> executeMethod, Func<T, bool> canExecuteMethod)
        {
            _ExecuteMethod = executeMethod ?? throw new ArgumentNullException("execute 不能为空");
            _CanExecuteMethod = canExecuteMethod;
        }

        /// <summary>
        /// 简化判断方法的构造器
        /// </summary>
        /// <param name="execute">干活的方法</param>
        public RelayCommand(Action<T> execute) : this(execute, null) { }

        /*-------------------------------------- Properties -------------------------------------*/
        /// <summary>
        /// 可执行改变事件
        /// </summary>
        public event EventHandler CanExecuteChanged;


        /*------------------------------------ Public Methods -----------------------------------*/
        /// <summary>
        /// 检查是否可以执行命令
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanExecute(object parameter)
        {
            if (_CanExecuteMethod != null)
                return !_IsExecuting && _CanExecuteMethod((T)parameter);
            return true;
        }

        /// <summary>
        /// 执行命令操作
        /// </summary>
        /// <param name="parameter"></param>
        public void Execute(object parameter)
        {
            _IsExecuting = true;
            try
            {
                RaiseCanExecuteChanged();
                _ExecuteMethod((T)parameter);
            }
            finally
            {
                _IsExecuting = false;
                RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// 引发可执行改变事件
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    }

}
