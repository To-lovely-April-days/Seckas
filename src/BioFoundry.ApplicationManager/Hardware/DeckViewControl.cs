using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;
using BioFoundry.ApplicationManager.Converts;

namespace BioFoundry.ApplicationManager.Hardware
{
    public class DeckViewControl : UserControl
    {
        private bool MouseIsDown;

        private Point LastMousePosition;

        private SelectionManager SelectionManager;

        private UndoRedoService UndoRedoService;

        private Border border;

        public WorkcellItem Item => base.DataContext as WorkcellItem;

        public DeckViewControl()
        {
            if (BootStrapper.HasBeenInitialized)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
                UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
                base.Loaded += MovableUserControl_Loaded;
            }
        }

        private void MovableUserControl_Loaded(object sender, RoutedEventArgs e)
        {
            UIElement obj = base.Content as UIElement;
            obj.MouseLeftButtonDown += element_MouseLeftButtonDown;
            obj.MouseLeftButtonUp += element_MouseLeftButtonUp;
        }

        private void element_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseIsDown)
            {
                Point position = e.GetPosition(border);
                double pixels = position.X - LastMousePosition.X;
                double pixels2 = position.Y - LastMousePosition.Y;
                LastMousePosition = position;
                if (Item != null && !BootStrapCache.ProgramManager.CurrentProgram.AreInstrumentsLockedFromNewAdditions)
                {
                    Item.LayoutPositionLeftInMillimeters = Math.Max(0.0, Math.Round(Item.LayoutPositionLeftInMillimeters + DimensionAndScaleConverter.CalculateDimension(pixels, Dimension.mm), 2));
                    Item.LayoutPositionTopInMillimeters = Math.Max(0.0, Math.Round(Item.LayoutPositionTopInMillimeters + DimensionAndScaleConverter.CalculateDimension(pixels2, Dimension.mm), 2));
                }
            }
        }

        private void element_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UndoRedoService.EndGroupAction();
            e.Handled = true;
            MouseIsDown = false;
            (sender as UIElement).ReleaseMouseCapture();
            (sender as UIElement).MouseMove -= element_MouseMove;
        }

        private void element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (SelectionManager == null)
            {
                SelectionManager = BootStrapper.GetInstance<SelectionManager>();
            }
            SelectionManager.Select(this, Item);
            UndoRedoService.BeginGroupAction();
            e.Handled = true;
            MouseIsDown = true;
            (sender as UIElement).CaptureMouse();
            (sender as UIElement).MouseMove += element_MouseMove;
            border = UIHelper.FindVisualParent<Border>(this);
            LastMousePosition = e.GetPosition(border);
        }
    }
}
