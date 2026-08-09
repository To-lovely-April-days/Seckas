using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Controls.Ctrs;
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
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{ 
    public partial class GenericRenameMetroView : XWindow
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public GenericRenameMetroView()
        {
            InitializeComponent();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = false;
            Close();
        }

        private void NameBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
             GenericPromptWithFilterVM.ApplyRegexForPreviewTextInput(this, e);
        }

        private void MetroWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
             GenericPromptWithFilterVM.ConfigureRegexForPastingHandler(this, UserInputCtrl);
        }
    }
}
