using DriverTest.Base;
using DriverTest.Model;
using DriverTest.Model.LayoutConfig;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DriverTest.ViewModel
{
   public class LayoutConfigViewModel
    {
        public LayoutConfigViewModel()
        {

        }

        // Model的集合
        // OC这个集合在子项增删的过程中可以进行页面通知 
        public ObservableCollection<ComponentInfo> ComponentList { get; set; } =
            new ObservableCollection<ComponentInfo>() {
                new ComponentInfo(){ ComponentType=1},
                new ComponentInfo(){ ComponentType=2}
            };

        public List<ComponentItemModel> ComponentItemList { get; set; } = new List<ComponentItemModel>()
        {
            new ComponentItemModel{ComponenetName="传送带",BackGroundColor="Green",ComponentType=1},
            new ComponentItemModel{ComponenetName="马达",BackGroundColor="Orange",ComponentType=2}
        };


        // 添加   保存状态-》恢复
        private CommandBase _SaveCommand;

        public CommandBase SaveCommand
        {
            get

            {
                if (_SaveCommand == null)
                {
                    _SaveCommand = new CommandBase();
                    _SaveCommand.DoExecute = new Action<object>(obj =>
                    {
                        //保存数据 可以保存数据库 或 Json 序列化到文本文件


                        //Json 序列化  ComponentList


                    });
                }

                return _SaveCommand;
            }
        }

        private CommandBase _RightMenuCommand;

        public CommandBase RightMenuCommand
        {
            get

            {
                if (_RightMenuCommand == null)
                {
                    _RightMenuCommand = new CommandBase();
                    _RightMenuCommand.DoExecute = new Action<object>(obj =>
                    {
                        MessageBox.Show("关联成功");
                    });
                }

                return _RightMenuCommand;
            }
        }

        private RelayCommand<DragEventArgs> _doPointCommand = null;
        public RelayCommand<DragEventArgs> DoPointCommand
        {
            get
            {
                if (_doPointCommand == null)
                {
                    _doPointCommand = new RelayCommand<DragEventArgs>((e)=> ItemsDrop(e));
                }
                return _doPointCommand;
            }
            set { _doPointCommand = value; }
        }

        public void Test()
        {
            MessageBox.Show("关联成功");
        }

        private void ItemsDrop( DragEventArgs e)
        {
            int componentType = (int)e.Data.GetData(typeof(int));
            var sour = e.Source as System.Windows.Controls.ItemsControl;

            Point point = e.GetPosition(sour);

            ComponentInfo component = new ComponentInfo();
            component.Left = point.X - component.Width / 2;
            component.Top = point.Y - component.Height / 2;
            component.ComponentType = componentType;

            // 向ViewModel的集合中添加一个DeviceInfo
            this.ComponentList.Add(component);
        }
    }
}
