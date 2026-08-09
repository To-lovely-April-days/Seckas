using BioFoundry.ApplicationManager.Hardware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class DefaultInstrumentDeckView : DeckViewControl //, IComponentConnector
    {
        private Point centerPoint;

        private Vector startVector;

        private double initialAngle;

        private RotateTransform rotateTransform;


        public DefaultInstrumentDeckView()
        {
            InitializeComponent();
        }

        private void Rectangle_DragStarted(object sender, DragStartedEventArgs e)
        {
            if (!BootStrapCache.ProgramManager.CurrentProgram.AreInstrumentsLockedFromNewAdditions)
            {
                centerPoint = Border.TranslatePoint(new Point(Border.ActualWidth * Border.RenderTransformOrigin.X, Border.ActualHeight * Border.RenderTransformOrigin.Y), this);
                Point position = Mouse.GetPosition(this);
                startVector = Point.Subtract(position, centerPoint);
                rotateTransform = borderTransform;
                if (rotateTransform == null)
                {
                    borderTransform = new RotateTransform(0.0);
                    initialAngle = 0.0;
                }
                if (borderTransform != null)
                {
                    initialAngle = rotateTransform.Angle;
                }
            }
        }

        private void Rectangle_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (!BootStrapCache.ProgramManager.CurrentProgram.AreInstrumentsLockedFromNewAdditions && this != null && Border != null)
            {
                Vector vector = Point.Subtract(Mouse.GetPosition(this), centerPoint);
                double value = Vector.AngleBetween(startVector, vector);
                double num = initialAngle + Math.Round(value, 0);
                if (num < 0.0)
                {
                    num += 360.0;
                }
                borderTransform.Angle = num;
                Border.InvalidateMeasure();
            }
        }

    }
}
