using BioFoundry.ApplicationManager.UI;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.LiquidHandler.Deck
{
    /// <summary>
    /// DeckView2.xaml 的交互逻辑
    /// </summary>
    public partial class DeckView2 : UserControl
    //, IStyleConnector
    {
        public DeckView2()
        {
            InitializeComponent();

        }
        private bool MouseIsDown;
        private System.Windows.Point MouseDownLocation;
        private Nest MovingNest;
        private Canvas RootCanvas;


        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            //if (this.RootCanvas != null)
                //this.RootCanvas.ReleaseMouseCapture();
            this.MouseIsDown = false;
            this.MovingNest = (Nest)null;
        }

        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
            if (!this.MouseIsDown || this.MovingNest == null)
                return;
            System.Windows.Point position = Mouse.GetPosition((IInputElement)this.RootCanvas);
            double num1 = this.MouseDownLocation.X - position.X;
            double num2 = this.MouseDownLocation.Y - position.Y;
            this.MouseDownLocation = position;
            this.MovingNest.X -= num1;
            this.MovingNest.Y -= num2;
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.RootCanvas = UIHelper.FindChild<Canvas>((DependencyObject)this.itemsControl, "NestCanvas");
            if (this.RootCanvas == null || !(sender is ContentControl contentControl))
                return;
            this.MovingNest = contentControl.Tag as Nest;
            if (this.MovingNest == null)
                return;
            this.MouseIsDown = true;
            this.MouseDownLocation = Mouse.GetPosition((IInputElement)this.RootCanvas);
            //this.RootCanvas.CaptureMouse();
        }

        //void IStyleConnector.Connect(int connectionId, object target)
        //{
        //    ((UIElement)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(this.Image_MouseLeftButtonDown);

        //    ((UIElement)target).PreviewMouseMove += new MouseEventHandler(this.Image_MouseMove);
        //    ((UIElement)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(this.Image_MouseLeftButtonUp);


        //    //switch (connectionId)
        //    //{
        //    //    case 4:
        //    //        ((UIElement)target).PreviewMouseMove += new MouseEventHandler(this.Image_MouseMove);
        //    //        ((UIElement)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(this.Image_MouseLeftButtonUp);
        //    //        break;
        //    //    case 5:
        //    //        ((UIElement)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(this.Image_MouseLeftButtonUp);
        //    //        ((UIElement)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(this.Image_MouseLeftButtonDown);
        //    //        break;
        //    //}
        //}
    }
}
