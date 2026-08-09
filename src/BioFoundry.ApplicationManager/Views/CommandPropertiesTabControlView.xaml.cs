using BioFoundry.ApplicationManager.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class CommandPropertiesTabControlView : UserControl//, IComponentConnector
    {
        public static readonly DependencyProperty PropertiesViewProperty = DependencyProperty.Register("PropertiesView", typeof(object), typeof(CommandPropertiesTabControlView), new PropertyMetadata(null));


        public object PropertiesView
        {
            get
            {
                return GetValue(PropertiesViewProperty);
            }
            set
            {
                SetValue(PropertiesViewProperty, value);
            }
        }

        public CommandPropertiesTabControlView()
        {
            InitializeComponent();
        }

        public CommandPropertiesTabControlView(object propertiesView, Command command)
            : this()
        {
            if (!command.Loaded)
            {
                command.OnLoaded();
            }
            PropertiesView = propertiesView;
            base.DataContext = command;
        }

        public CommandPropertiesTabControlView(object propertiesView, object simulationPropertiesView, Command command)
            : this()
        {
            if (!command.Loaded)
            {
                command.OnLoaded();
            }
            PropertiesView = propertiesView;
            base.DataContext = command;
            //CustomSimulationControl.Content = simulationPropertiesView;
        }

        public void DisableAdvancedAndSimulationTabs()
        {
            //AdvancedTab.IsEnabled = false;
            //SimulationTab.IsEnabled = false;
        }

        public void CollapseAdvancedAndSimulationTabs()
        {
            //AdvancedTab.Visibility = Visibility.Collapsed;
            //SimulationTab.Visibility = Visibility.Collapsed;
        }

    }
}
