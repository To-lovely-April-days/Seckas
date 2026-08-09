using DriverTest.Base;
using DriverTest.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DriverTest.ViewModel
{
   public class MainViewModel
    {
        public MainModel MainModel { get; set; }

        #region 关闭按钮命令
        private CommandBase _CloseCommand;
        public CommandBase CloseCommand
        {
            get
            {
                if (_CloseCommand == null)
                {
                    _CloseCommand = new CommandBase();
                    _CloseCommand.DoExecute = new Action<object>(obj =>
                      {
                          //以下2个都可以 
                            (obj as Window).Close();
                          //(obj as Window).DialogResult = true;

                      });
                }
                return _CloseCommand;
            } 
        }
        #endregion

        #region 左侧菜单命令
        private CommandBase _MenuItemCommand;
        public CommandBase MenuItemCommand
        {
            get
            {
                if (_MenuItemCommand == null)
                {
                    _MenuItemCommand = new CommandBase();
                    _MenuItemCommand.DoExecute = new Action<object>(obj =>
                    {
                        string nameSpace = obj as string;
                      
                       if( ! string.IsNullOrEmpty(nameSpace))
                        {
                            //反射获取命令传过来的参数，参数即为View文件夹下UserControl的命名空间字符串
                            //Type type = Type.GetType(nameSpace);
                            //this.MainModel.MainContent =(UIElement) Activator.CreateInstance(type);
                            NavPage(nameSpace);
                        }
                    });
                }
                return _MenuItemCommand;
            }
        }
        #endregion

        private void NavPage(string pageName)
        {
            Type type = Type.GetType(pageName);
            if(type !=null)
                this.MainModel.MainContent = (UIElement)Activator.CreateInstance(type);
        }
        public MainViewModel()
        {
            MainModel = new MainModel()
            { 
            };
            NavPage("DriverTest.View.JAKARobotView");
            Trace.Assert(true);
            Task.Run(async () =>
            {
                while(true)
                {
                    await Task.Delay(1000);
                    MainModel.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                }
            });
        }
    }
}
