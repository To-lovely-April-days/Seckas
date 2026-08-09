
using BioFoundry.ScheduleModule.Views;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ScheduleModule
{
    public class SchedulesModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // RegionManager
            var regionManager = containerProvider.Resolve<IRegionManager>();
            //regionManager.RegisterViewWithRegion("MainViewRegion", typeof(TableLayoutView));
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<PrescheduleView>();
        }
    }
}
