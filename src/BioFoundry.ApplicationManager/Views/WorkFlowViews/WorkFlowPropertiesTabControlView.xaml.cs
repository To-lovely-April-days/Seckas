using BioFoundry.ApplicationManager.Engine;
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
    public partial class WorkFlowPropertiesTabControlView : UserControl
    {
        public static readonly DependencyProperty PropertiesViewProperty = DependencyProperty.Register("PropertiesView", typeof(object), typeof(WorkFlowPropertiesTabControlView), new PropertyMetadata(null));

        public static readonly DependencyProperty AdvancedPropertiesViewProperty = DependencyProperty.Register("AdvancedPropertiesView", typeof(object), typeof(WorkFlowPropertiesTabControlView), new PropertyMetadata(null));

        public static readonly DependencyProperty SimulationPropertiesViewProperty = DependencyProperty.Register("SimulationPropertiesView", typeof(object), typeof(WorkFlowPropertiesTabControlView), new PropertyMetadata(null));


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

        public object AdvancedPropertiesView
        {
            get
            {
                return GetValue(AdvancedPropertiesViewProperty);
            }
            set
            {
                SetValue(AdvancedPropertiesViewProperty, value);
            }
        }

        public object SimulationPropertiesView
        {
            get
            {
                return GetValue(SimulationPropertiesViewProperty);
            }
            set
            {
                SetValue(SimulationPropertiesViewProperty, value);
            }
        }

        public WorkFlowPropertiesTabControlView()
        {
            InitializeComponent();
        }

        public WorkFlowPropertiesTabControlView(object propertiesView, WorkFlow workFlow)
            : this()
        {
            PropertiesView = propertiesView;
            base.DataContext = workFlow;
        }

        public WorkFlowPropertiesTabControlView(object propertiesView, object advancedPropertiesView, object simulationPropertiesView, WorkFlow workFlow)
            : this()
        {
            PropertiesView = propertiesView;
            AdvancedPropertiesView = advancedPropertiesView;
            SimulationPropertiesView = simulationPropertiesView;
            base.DataContext = workFlow;
        }
    }
}
