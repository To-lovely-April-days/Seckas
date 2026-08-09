using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace BioFoundry.Controls.Ctrs
{
    /// <summary>
    /// WindowTitleCtr.xaml 的交互逻辑
    /// </summary>
    public partial class WindowTitleCtr : UserControl
    {
        public string Title { get; set; }
        //static
        public static readonly RoutedEvent Click1Event =
        EventManager.RegisterRoutedEvent(
            "Click1",
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(WindowTitleCtr));
         
        public event RoutedEventHandler Click1
        {
            add => this.AddHandler(Click1Event, value);
            remove => this.RemoveHandler(Click1Event, value);
        }


        public ICommand WindowStatusCommand
        {
            get { return (ICommand)GetValue(WindowStatusCommandProperty); }
            set { SetValue(WindowStatusCommandProperty, value); }
        }
        public static readonly DependencyProperty WindowStatusCommandProperty =
            DependencyProperty.Register("WindowStatusCommand", typeof(ICommand), typeof(WindowTitleCtr), new PropertyMetadata(null));

 
        public WindowTitleCtr()
        {
            InitializeComponent();
             
        }

 
    }
}
