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
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls;

namespace BioFoundry.ApplicationManager.Views
{ 
    public partial class GanttChart : UserControl
    {
        public GanttChart()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (!ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Start"))
            {
                ganttView.Columns.Add(new Telerik.Windows.Controls.GanttView.ColumnDefinition
                {
                    Header = "Start",
                    MemberBinding = new Binding
                    {
                        Path = new PropertyPath("Start")
                    },
                    Width = ColumnLength.FromDouble(150.0)
                });
            }
            if (!ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "End"))
            {
                ganttView.Columns.Add(new Telerik.Windows.Controls.GanttView.ColumnDefinition
                {
                    Header = "End",
                    MemberBinding = new Binding
                    {
                        Path = new PropertyPath("End")
                    },
                    Width = ColumnLength.FromDouble(150.0)
                });
            }
            if (!ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Duration"))
            {
                ganttView.Columns.Add(new Telerik.Windows.Controls.GanttView.ColumnDefinition
                {
                    Header = "Duration",
                    MemberBinding = new Binding
                    {
                        Path = new PropertyPath("Duration")
                    },
                    Width = ColumnLength.FromDouble(150.0)
                });
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Start"))
            {
                ganttView.Columns.Remove(ganttView.Columns.First((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Start"));
            }
            if (ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "End"))
            {
                ganttView.Columns.Remove(ganttView.Columns.First((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "End"));
            }
            if (ganttView.Columns.Any((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Duration"))
            {
                ganttView.Columns.Remove(ganttView.Columns.First((ColumnDefinitionBase c) => (c as Telerik.Windows.Controls.GanttView.ColumnDefinition).Header.ToString() == "Duration"));
            }
        }
    }
}
