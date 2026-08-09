using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.LayoutModule.Models;
using BioFoundry.LayoutModule.ViewModels;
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

namespace BioFoundry.LayoutModule.Views
{ 
    public partial class LayoutSurfaceView : UserControl
    {
        public LayoutSurfaceView()
        {
            InitializeComponent();
             
        }

        private Point? lastDragPoint;

        private bool ItemIsOver;

        public static double Scale = 10;
 
        private void IntegrationSurfaceGrid_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            double scaleX = scaleTransform.ScaleX;
            double num = (e.Delta > 0) ? 0.1 : (-0.1);
            scaleX += num;
            if (scaleX < 0.2)
            {
                scaleX = 0.2;
            }
            if (scaleX > 1.5)
            {
                scaleX = 1.5;
            }
            scaleTransform.ScaleX = scaleTransform.ScaleY = scaleX;
            e.Handled = true;
        }
         
        private void IntegrationSurfaceCanvas_MouseEnter(object sender, MouseEventArgs e)
        {
            ((ContentControl)sender).Focus();
            ItemIsOver = true;
        }

        private void IntegrationSurfaceCanvas_MouseLeave(object sender, MouseEventArgs e)
        {
            _ = (ContentControl)sender;
            scrollviewer.Focus();
            ItemIsOver = false;
        }



        private void ScrollViewer_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!ItemIsOver)
            {
                Point position = e.GetPosition(scrollviewer);
                if (position.X <= scrollviewer.ViewportWidth && position.Y < scrollviewer.ViewportHeight)
                {
                    scrollviewer.Cursor = Cursors.ScrollAll;
                    lastDragPoint = position;
                    Mouse.Capture(scrollviewer);
                }
            }
        }

        private void ScrollViewer_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!ItemIsOver)
            {
                scrollviewer.Cursor = Cursors.Arrow;
                scrollviewer.ReleaseMouseCapture();
                lastDragPoint = null;
            }
        }

        private void ScrollViewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (!ItemIsOver && lastDragPoint.HasValue)
            {
                Point position = e.GetPosition(scrollviewer);
                double num = position.X - lastDragPoint.Value.X;
                double num2 = position.Y - lastDragPoint.Value.Y;
                lastDragPoint = position;
                scrollviewer.ScrollToHorizontalOffset(scrollviewer.HorizontalOffset - num);
                scrollviewer.ScrollToVerticalOffset(scrollviewer.VerticalOffset - num2);
            }
        }
         
        private void scrollviewer_Drop(object sender, DragEventArgs e)
        {
            LayoutDragContainer layoutDragContainer = e.Data.GetData(typeof(LayoutDragContainer)) as LayoutDragContainer;
            if (layoutDragContainer == null)
            {
                return;
            }
            LayoutViewModel layoutDesignerViewModel = (LayoutViewModel)base.DataContext;
            Point position = e.GetPosition(IntegrationSurfaceGrid);
            foreach (Instrument instrument in layoutDragContainer.Instruments)
            { 
                instrument.LayoutPositionLeftInMillimeters = CalculateDimension(position.X) - instrument.WidthInMillimeters / 2.0;
                instrument.LayoutPositionTopInMillimeters = CalculateDimension(position.Y) - instrument.HeithInMillimeters / 2.0;
                layoutDesignerViewModel.CreateInstrument.Execute(instrument);
            }
        }

        public static double CalculateDimension(double pixels)
        {
            double num = 0.04;// 0.03937007874015748;
            return pixels / (num * Scale);
        }


    }
}
