using BioFoundry.AdvanceModule.Views;
using BioFoundry.ApplicationManager; 
using Prism.Events;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using Prism.Services.Dialogs;
using Prism.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace BioFoundry.AdvanceModule
{
    public class AdvanceModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 把默认显示

            // RegionManager
            var regionManager = containerProvider.Resolve<IRegionManager>();

        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<AdvanceView>();

        }

    }
}
