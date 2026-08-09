using BioFoundry.Controls.Common.MessageSentEvent;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager.CommonModels
{
    public class MenuItemModel : BindableBase
    {

        public string MenuIcon { get; set; }

        public string MenuName { get; set; }

        public string ToolTip { get; set; }


        private readonly string _regionName;
        private readonly string _targetView;// 击中、选中---这个节点的时候打开的页面

        private readonly IRegionManager _regionManager;
        private IEventAggregator _eventAggregator;
        private Func<bool> _func;
        /// <summary>
        /// 切换后导航后、 触发此事件
        /// </summary>
        public Func<bool> Func { get => _func; set => _func = value; }
        // 不是由IoC容器创建的，所以不能做注入
        public MenuItemModel(IRegionManager regionManager, string regionName, string targetView)
        {
            _regionManager = regionManager;
            _regionName = regionName;
            _targetView = targetView;
        }

        public ICommand _openNaviGateViewCommand;

        public ICommand OpenNaviGateViewCommand
        {
            get
            {
                if (_openNaviGateViewCommand == null)
                    _openNaviGateViewCommand = new XRelayCommand<MenuItemModel>(DoOpenViewCommand);
                return _openNaviGateViewCommand;
            }
        }


        private void DoOpenViewCommand(MenuItemModel model)
        {
            _regionManager.RequestNavigate(model._regionName, model._targetView);
            if (model.Func != null)
            {
                Func();
            }

        }
    }
}
