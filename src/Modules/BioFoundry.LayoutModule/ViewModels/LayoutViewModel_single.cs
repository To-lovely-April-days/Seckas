using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class LayoutViewModel : BindableBase
    {
        public ICommand SearchCommand { get; set; }

        public LayoutViewModel()
        {
            SearchCommand = new DelegateCommand<object>(t =>
            {
                var obj = t;
            });
        }
    }
}
