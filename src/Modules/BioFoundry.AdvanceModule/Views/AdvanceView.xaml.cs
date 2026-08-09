using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BioFoundry.AdvanceModule.Views
{

    public partial class AdvanceView : UserControl   
    {
        private IMessagingService MessagingService;

        private AdvanceViewModel ViewModel;

        private Dictionary<IDocument, Grid> DocumentGridLookup = new Dictionary<IDocument, Grid>();



        public AdvanceView()
        {
            InitializeComponent();
            LeftSplitter.DragCompleted += delegate
            {
                if (PropertiesGrid.ActualWidth > 150.0)
                {
                    PropertiesNameTextBlock.Width = PropertiesGrid.ActualWidth - 150.0;
                }
            };
            if (!BootStrapper.HasBeenInitialized)
            {
                return;
            }
            ViewModel = BootStrapper.GetInstance<AdvanceViewModel>();
            base.DataContext = ViewModel;
            ViewModel.PropertyChanged += viewModel_PropertyChanged;
            MessagingService = BootStrapper.GetInstance<IMessagingService>();
            MessagingService.Subscribe(delegate (DocumentOpenedMessage m)
            {
                OnDocumentOpened(m.Document);
            });
            ProgramManager programManager = BootStrapper.GetInstance<ProgramManager>();
            double orDefault = programManager.GlobalConfigurationManager.GetOrDefault("ProcessDesigner.CommandPaletteColumnWidth", 370.0);
            double orDefault2 = programManager.GlobalConfigurationManager.GetOrDefault("ProcessDesigner.ProgramExplorerColumnWidth", 240.0);
            programManager.GlobalConfigurationManager.GetOrDefault("ProcessDesigner.PropertiesHeight", 300.0);
            CommandPaletteColumn.Width = new GridLength(orDefault, GridUnitType.Pixel);
            ProgramExplorerColumn.Width = new GridLength(orDefault2, GridUnitType.Pixel);
            MessagingService.Subscribe<ProgramClosedMessage>(delegate
            {
                if (CommandPaletteColumn.ActualWidth > 0.0)
                {
                    programManager.GlobalConfigurationManager.Set("ProcessDesigner.CommandPaletteColumnWidth", CommandPaletteColumn.ActualWidth);
                    programManager.GlobalConfigurationManager.Set("ProcessDesigner.ProgramExplorerColumnWidth", ProgramExplorerColumn.ActualWidth);
                    programManager.GlobalConfigurationManager.Set("ProcessDesigner.PropertiesHeight", PropertiesRow.ActualHeight);
                }
            });
            MessagingService.Subscribe(delegate (DocumentUpdatedMessage m)
            {
                UpdateDocumentWidth(m.Document);
            });
            //GridSplitter.DragCompleted += delegate
            //{
            //    UpdateClipboardMaxWidth();
            //};
            //GridSplitter.DragDelta += delegate
            //{
            //    UpdateClipboardMaxWidth();
            //};
        }

        private void viewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ShowLog")
            {
                if (!ViewModel.ShowLog)
                {
                    lowerRow.Height = new GridLength(0.0, GridUnitType.Auto);
                }
                else
                {
                    lowerRow.Height = new GridLength(400.0, GridUnitType.Pixel);
                }
            }
            if (e.PropertyName == "ShowSearch")
            {
                if (!ViewModel.ShowSearch)
                {
                    lowerRow.Height = new GridLength(0.0, GridUnitType.Auto);
                }
                else
                {
                    lowerRow.Height = new GridLength(400.0, GridUnitType.Pixel);
                }
            }
        }

        private void OnDocumentOpened(IDocument document)
        {
            (DocumentItemsControl.ItemContainerGenerator.ContainerFromItem(document) as FrameworkElement)?.BringIntoView();
        }

        private void UpdateClipboardMaxWidth()
        {
            //ClipboardView.MaxWidth = Math.Max(ClipboardViewerGrid.ActualWidth, ClipboardView.MinWidth);
        }

        private void ClipboardViewerGrid_LayoutUpdated(object sender, EventArgs e)
        {
            //if (ClipboardViewerGrid.Visibility == Visibility.Collapsed)
            //{
            //    GridSplitter.Visibility = Visibility.Collapsed;
            //    ClipboardColumn.Width = new GridLength(0.0, GridUnitType.Auto);
            //}
            //else
            //{
            //    GridSplitter.Visibility = Visibility.Visible;
            //}
        }

        private void DocumentScrollViewer_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            Grid grid = sender as Grid;
            if (grid != null && grid.ColumnDefinitions.Count > 1)
            {
                if (grid.Tag is IDocument && !DocumentGridLookup.ContainsKey(grid.Tag as IDocument))
                {
                    DocumentGridLookup.Add(grid.Tag as IDocument, grid);
                }
                grid.ColumnDefinitions[0].Width = new GridLength(grid.ColumnDefinitions[0].ActualWidth, GridUnitType.Pixel);
            }
        }

        private void UpdateDocumentWidth(IDocument document)
        {
            if (DocumentGridLookup.ContainsKey(document))
            {
                Grid grid = DocumentGridLookup[document];
                if (grid != null && grid.ColumnDefinitions.Count > 1)
                {
                    grid.ColumnDefinitions[0].Width = new GridLength(1.0, GridUnitType.Auto);
                }
            }
        }


    }
}
