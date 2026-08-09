
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using BioFoundry.ProcessModule.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace BioFoundry.ProcessModule.Views
{
    public partial class ProcessPalette : UserControl
    {
        private ContentControl DragDropContainer => BootStrapCache.ProcessDragDropContainer;
        public ProcessPalette()
        {
            InitializeComponent();
        }

        private void border_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
             ProgramManager ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            if (ProgramManager.User.HasPermission("ProcessIsEnabled"))
            { 
                DoDrag(sender, e.GetPosition(sender as StackPanel));
            }
        }

        private void DoDrag(object sender, Point mousePosition)
        {
            Border stackPanel = sender as Border;
            if (stackPanel == null) return;

            Process process = stackPanel.Tag as Process;
            if (process == null) return;

            Process process2 = process.Clone(isMove: false);

            try
            {
                if (!string.IsNullOrEmpty(process2.ImageSource))
                {
                    DragDropContainer.Content = new Image
                    {
                        Source = new BitmapImage(new Uri(process2.ImageSource, UriKind.RelativeOrAbsolute)),
                        Width = 48.0,
                        Height = 48.0,
                        Opacity = 0.6,
                        Margin = new Thickness(-24.0, -24.0, 0.0, 0.0)
                    };
                }
                else
                {
                    DragDropContainer.Content = process2.Name;
                }
                UIHelper.ForceUIToUpdate();
                ProcessDragContainer data = new ProcessDragContainer
                {
                    Workflows = new List<Process> { process2 },
                    Callback = delegate
                    {
                    },
                    DragType = DragType.New
                };
                DataObject data2 = new DataObject(typeof(ProcessDragContainer), data);
                DragDrop.DoDragDrop(stackPanel, data2, DragDropEffects.Copy);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Could not do drag and drop. Error: " + ex.Message);
            }
        }


        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
