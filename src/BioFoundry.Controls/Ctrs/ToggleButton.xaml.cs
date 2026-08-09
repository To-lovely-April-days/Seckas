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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.Controls.Ctrs
{ 
    public partial class ToggleButton : UserControl
    {
        public bool CommandParameter
        {
            get { return (bool)GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        } 
        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register("CommandParameter", typeof(bool), typeof(ToggleButton), new PropertyMetadata(false));
         
         
        public ICommand ClickCommand
        {
            get { return (ICommand)GetValue(ClickCommandProperty); }
            set { SetValue(ClickCommandProperty, value); }
        } 
        public static readonly DependencyProperty ClickCommandProperty =
            DependencyProperty.Register("ClickCommand", typeof(ICommand), typeof(ToggleButton), new PropertyMetadata(null));


        public ToggleButton()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //命令作用于命令目标
            if (this.ClickCommand != null)
            {
                this.ClickCommand.Execute(btn.IsChecked);
                 
            }
        } 
    }

}
