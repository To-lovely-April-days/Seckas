
using BioFoundry.Controls.Ctrs;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;

namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor
{
    public partial class TeachPendantWindowView
    //: XWindow
    //, IComponentConnector
    {
        private bool ButtonClose = false;
        //internal Canvas appbar_delete;
        //internal Canvas appbar_add;
        //private bool _contentLoaded;

        private static TeachPendantWindowView CurrentWindow { get; set; }

        public SequenceManager SequenceManager { get; set; }

        public TeachPendantWindowView(SequenceManager sequenceManager)
        {
            //this.InitializeComponent();
            TeachPendantWindowView.CurrentWindow = this;
            this.SequenceManager = sequenceManager;
            ((XWindow)this).Closing += new CancelEventHandler(this.TeachPendantWindowView_Closing);
        }

        private void TeachPendantWindowView_Closing(object sender, CancelEventArgs e)
        {
            if (this.ButtonClose || MessageBox.Show("Discard possible changes?", "Discard Changes?", MessageBoxButton.OKCancel) != MessageBoxResult.Cancel)
                return;
            e.Cancel = true;
        }

        public static void BringBackIntoView()
        {
            if (TeachPendantWindowView.CurrentWindow == null)
                return;
            try
            {
                ((FrameworkElement)TeachPendantWindowView.CurrentWindow).BringIntoView();
            }
            catch
            {
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.ButtonClose = true;
            ((Window)this).Close();
        }

        private void Save_Clicked(object sender, RoutedEventArgs e)
        {
            this.ButtonClose = true;
            ((Window)this).Close();
        }


        //public void InitializeComponent()
        //{
        //    if (this._contentLoaded)
        //        return;
        //    this._contentLoaded = true;
        //    Application.LoadComponent((object)this, new Uri("/BioFoundry.LiquidHandler;component/sequences/sequenceeditor/teachpendantwindowview.xaml", UriKind.Relative));
        //}


        //[EditorBrowsable(EditorBrowsableState.Never)]
        //void IComponentConnector.Connect(int connectionId, object target)
        //{
        //    switch (connectionId)
        //    {
        //        case 1:
        //            this.appbar_delete = (Canvas)target;
        //            break;
        //        case 2:
        //            this.appbar_add = (Canvas)target;
        //            break;
        //        case 3:
        //            ((ButtonBase)target).Click += new RoutedEventHandler(this.Save_Clicked);
        //            break;
        //        case 4:
        //            ((ButtonBase)target).Click += new RoutedEventHandler(this.Cancel_Click);
        //            break;
        //        default:
        //            this._contentLoaded = true;
        //            break;
        //    }
        //}
    }
}
