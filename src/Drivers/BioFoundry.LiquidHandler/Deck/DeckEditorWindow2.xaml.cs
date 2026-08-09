using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager;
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

namespace BioFoundry.LiquidHandler.Deck
{
    /// <summary>
    /// DeckEditorWindow2.xaml 的交互逻辑
    /// </summary>
    public partial class DeckEditorWindow2 : Window
    {
        public DeckEditorWindow2()
        {
            InitializeComponent();
        }

        private void OkayButton_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this).DialogResult = new bool?(true);
            ((Window)this).Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this).DialogResult = new bool?(false);
            ((Window)this).Close();
        }
    }
}
