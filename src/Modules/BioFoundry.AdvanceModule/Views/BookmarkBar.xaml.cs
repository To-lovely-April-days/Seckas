using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using Prism.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace BioFoundry.AdvanceModule.Views
{
    public partial class BookmarkBar : UserControl, INotifyPropertyChanged  
    {
        private UndoRedoService UndoRedoService;
         
        public ObservableCollection<IDocument> Bookmarks { get; set; }

        public XRelayCommand FindLocation { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public BookmarkBar()
        {
            if (BootStrapper.HasBeenInitialized)
            {
                UndoRedoService = BootStrapper.GetInstance<UndoRedoService>();
                IMessagingService instance = BootStrapper.GetInstance<IMessagingService>();
                instance.Subscribe<ProgramLoadedMessage>(delegate
                {
                    UpdateBookmarks();
                });
                instance.Subscribe<DocumentBookmarkChangedMessage>(delegate
                {
                    UpdateBookmarks();
                });
                FindLocation = new XRelayCommand(delegate
                {
                    BootStrapCache.ProgramManager.Engine.FindCurrenWorkflow();
                });
            }
            else
            {
              //  Bookmarks.Add(new TestDocument());
            }
            InitializeComponent();
            Bookmarks = new ObservableCollection<IDocument>();
            base.DataContext = this;
        }

        private void UpdateBookmarks()
        {
            ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
            Bookmarks.Clear();
         
            //foreach (IDocument item in (from p in instance.CurrentProgram.Procedures
            //                            where p.IsBookmarked
            //                            orderby p.Title
            //                            select p).Cast<IDocument>().Concat((from p in instance.CurrentProgram.Scripts
            //                                                                where p.IsBookmarked
            //                                                                orderby p.Title
            //                                                                select p).Cast<IDocument>().Concat((from p in instance.CurrentProgram.Screens
            //                                                                                                    where p.IsBookmarked
            //                                                                                                    orderby p.Title
            //                                                                                                    select p).Cast<IDocument>())))

                foreach (IDocument item in (from p in instance.CurrentProgram.Procedures
                                        where p.IsBookmarked
                                        orderby p.Title
                                        select p).Cast<IDocument>().Concat((from p in instance.CurrentProgram.Scripts
                                                                            where p.IsBookmarked
                                                                            orderby p.Title
                                                                            select p).Cast<IDocument>()))
            {
                Bookmarks.Add(item);
            }
            OnPropertyChanged("Bookmarks");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                IDocument document = button.Tag as IDocument;
                if (document != null)
                {
                    BootStrapper.GetInstance<DocumentManager>().OpenDocument(document);
                }
            }
        }

        public void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void CloseAllButBookmarkedButton_Click_1(object sender, RoutedEventArgs e)
        {
            DocumentManager instance = BootStrapper.GetInstance<DocumentManager>();
            IDocument[] array = instance.AllOpenDocuments.Where((IDocument d) => !d.IsBookmarked).ToArray();
            foreach (IDocument document in array)
            {
                instance.CloseDocument(document);
            }
        }

        private void CloseAllButton_Click_1(object sender, RoutedEventArgs e)
        {
            BootStrapper.GetInstance<DocumentManager>().CloseAllDocuments(promptForSave: true);
        }

        private void Undo_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (UndoRedoService.UndoCommand.CanExecute())
            {
                e.CanExecute = true;
            }
            else
            {
                e.CanExecute = false;
            }
        }

        private void Undo_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            UndoRedoService.UndoCommand.Execute();
        }

        private void Redo_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (UndoRedoService.RedoCommand.CanExecute())
            {
                e.CanExecute = true;
            }
            else
            {
                e.CanExecute = false;
            }
        }

        private void Redo_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            UndoRedoService.RedoCommand.Execute();
        }

        private void DropDownButton_Click(object sender, RoutedEventArgs e)
        {
            (sender as Button).ContextMenu.IsEnabled = true;
            (sender as Button).ContextMenu.PlacementTarget = sender as Button;
            (sender as Button).ContextMenu.Placement = PlacementMode.Bottom;
            (sender as Button).ContextMenu.IsOpen = true;
        }

    }
}
