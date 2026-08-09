using BioFoundry.ProcessModule.Views;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;

namespace BioFoundry.ProcessModule
{

    public class ProcessesModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 把默认显示

            // RegionManager
            var regionManager = containerProvider.Resolve<IRegionManager>();

        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<ProcessView>();
        }

    }
}
