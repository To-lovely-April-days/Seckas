
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.LayoutModule.Models;
using BioFoundry.LayoutModule.ViewModels;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unity;

namespace BioFoundry.LayoutModule.Views
{
    public partial class InstrumentPaletteView : UserControl
    {
        private ProgramManager ProgramManager = BootStrapper.GetInstance<ProgramManager>();

        public InstrumentPaletteView()
        {
            InitializeComponent();
        }
        private MouseButtonState MouseState;
        private Point startPoint;

        public ContentControl DragDropContainer
        {
            get
            {
                if (!BootStrapper.HasBeenInitialized)
                {
                    return null;
                }
                return BootStrapper.GetInstance<ContentControl>("DragDropContainer");
            }
        }

        private void DoDrag(object sender, Point mousePosition)
        {
            Grid grid = sender as Grid;
            if (grid == null)
            {
                return;
            }
            Instrument instrument = grid.Tag as Instrument;
            if (instrument == null)
            {
                return;
            }
            try
            {
                if (!string.IsNullOrEmpty(instrument.TopDownImage))
                {
                    DragDropContainer.Content = new Image
                    {
                        Source = new BitmapImage(new Uri(instrument.TopDownImage, UriKind.RelativeOrAbsolute)),
                        Width = 48.0,
                        Height = 48.0,
                        Opacity = 0.8,
                        Margin = new Thickness(-24.0, -24.0, 0.0, 0.0)
                    };
                }
                else
                {
                    DragDropContainer.Content = instrument.Name;
                }
                UIHelper.ForceUIToUpdate();
                LayoutDragContainer data = new LayoutDragContainer
                {
                    Instruments = new List<Instrument> { instrument },
                    Callback = delegate
                    {
                    }
                };
                DataObject data2 = new DataObject(typeof(LayoutDragContainer), data);
                DragDrop.DoDragDrop(grid, data2, DragDropEffects.Copy);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(LangProvider.DragError + ex.Message);
            }
        }

        private void Button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ProgramManager.User.HasPermission("DragDown"))
            {
                MouseState = MouseButtonState.Pressed;
                startPoint = e.GetPosition(null);
            }
        }

        private void Button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProgramManager.User.HasPermission("DragDown"))
            {
                //if (e.ChangedButton == MouseButton.Left && e.ClickCount == 2)
                //{
                //    Grid_MouseUp(sender, e);
                //}
            }

        }
        private void Grid_MouseUp(object sender, MouseButtonEventArgs e)
        {
            MouseState = MouseButtonState.Released; 
            if (ProgramManager.User.HasPermission("DragDown"))
            {
                Instrument instrument = (Instrument)((Grid)sender).DataContext;
                instrument.LayoutPositionLeftInMillimeters = 0.0;
                instrument.LayoutPositionTopInMillimeters = 0.0;
                ((LayoutViewModel)base.DataContext).CreateInstrument.Execute(instrument);
            }
        }

        private void Grid_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseState == MouseButtonState.Pressed)
            {
                double x = Math.Abs(e.GetPosition(null).X - startPoint.X);
                double y = Math.Abs(e.GetPosition(null).Y - startPoint.Y);
                if (x > 5.0 || y > 5.0)
                {
                    DoDrag(sender, e.GetPosition(sender as Button));
                    MouseState = MouseButtonState.Released;
                }
            }
        }


    }
}
