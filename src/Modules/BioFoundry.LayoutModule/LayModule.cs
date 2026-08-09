using BioFoundry.LayoutModule.Views;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.LayoutModule
{
    public class LayModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 把默认显示

            // RegionManager
            var regionManager = containerProvider.Resolve<IRegionManager>();
           
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {  
             containerRegistry.RegisterForNavigation<LayoutView>();
 
        }

    }
}
