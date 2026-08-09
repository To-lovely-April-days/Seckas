using BioFoundry.Controls.Common;
using Prism.Events;
using Prism.Services.Dialogs;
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
using System.Windows.Shapes;

namespace BioFoundry.Shell.Views
{ 
    public partial class LoginWindow : Window 
    {
        //public LoginWindow()
        //{
        //    InitializeComponent();
            
        //}

        public LoginWindow(IEventAggregator ea)
        {
            InitializeComponent();
            ea.GetEvent<CloseWindowEvent>().Subscribe(MessageReceived, ThreadOption.UIThread);
        }


        private void MessageReceived()
        {
            this.Close();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
