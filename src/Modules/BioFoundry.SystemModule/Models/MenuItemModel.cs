using BioFoundry.ApplicationManager.Validates;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using BioFoundry.ApplicationManager;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.SystemModule.Models
{
    public class MenuItemModel   : BindableBase
    {
        public string MenuIcon { get; set; }
        public string Name { get; set; }
        public string TargetView { get; set; }// 双击这个节点的时候打开的页面

        public string FrontColor { get; set; } //字体颜色

        private bool _navState;
        public bool NavState
        {
            get { return _navState; }
            set { SetProperty(ref _navState, value); }
        }

        IRegionManager _regionManager = null;
        // 不是由IoC容器创建的，所以不能做注入
        public MenuItemModel(IRegionManager regionManager)
        {
            _regionManager = regionManager; 
        }

        private ICommand _openViewCommand;

        public virtual ICommand OpenViewCommand
        {
            get
            {
                if (_openViewCommand == null)
                    _openViewCommand = new XRelayCommand<MenuItemModel>(DoOpenViewCommand);
                return _openViewCommand;
            }
            set
            {
                _openViewCommand = value;
            }
        }
        private void DoOpenViewCommand(MenuItemModel model)
        { 
            _regionManager.RequestNavigate("MainViewRegion", model.TargetView);
        }
    }
}
