using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.IO;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BioFoundry.ApplicationManager.Views
{
    /// <summary>
    /// ScriptView.xaml 的交互逻辑
    /// </summary>
    public partial class ScriptView : UserControl
    {
        public ScriptView()
        {
            InitializeComponent();
        }

        public ScriptView(ScriptLanguage language)
        {
            InitializeComponent();
            
        }

        public void SetText(string text)
        { 
        }
        public void InsertTextAtCarrot(string text)
        {
           
        }
    }
}
