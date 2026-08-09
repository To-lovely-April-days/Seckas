using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class DocumentManager
    {
        [Import]
        private IMessagingService MessagingService;

        private ObservableCollection<IDocument> OpenDocuments = new ObservableCollection<IDocument>();

        public IDocument CurrentDocument;

        public IEnumerable<IDocument> AllOpenDocuments => OpenDocuments;

        public IDocument PreviousDocument { get; set; }

        public ObservableCollection<string> Bookmarks { get; private set; }

        public DocumentManager()
        {
            Bookmarks = new ObservableCollection<string>();
        }

        public void Bookmark(IDocument document)
        {
            document.IsBookmarked = !document.IsBookmarked;
            MessagingService.Publish(new DocumentBookmarkChangedMessage(this, document));
        }

        public void ShiftLeft(IDocument document)
        {
            int num = OpenDocuments.IndexOf(document);
            if (num > 0)
            {
                OpenDocuments.Remove(document);
                OpenDocuments.Insert(num - 1, document);
            }
        }

        public void ShiftRight(IDocument document)
        {
            int num = OpenDocuments.IndexOf(document);
            if (num >= 0 && num < OpenDocuments.Count - 1)
            {
                OpenDocuments.Remove(document);
                OpenDocuments.Insert(num + 1, document);
            }
        }

        public void OpenDocument(IDocument document)
        {
            if (Application.Current.Dispatcher.CheckAccess())
            {
                PreviousDocument = CurrentDocument;
                OpenDocumentSafe(document);
                CurrentDocument = document;
                return;
            }

            Application.Current.Dispatcher.Invoke(delegate
            {
                PreviousDocument = CurrentDocument;
                OpenDocumentSafe(document);
                CurrentDocument = document;
            });
        }

        public void SwitchToPreviousDocument()
        {
            if (PreviousDocument != null)
            {
                OpenDocument(PreviousDocument);
            }
        }

        private void OpenDocumentSafe(IDocument document)
        {
            try
            {
                if (!OpenDocuments.Contains(document))
                {
                    OpenDocuments.Add(document);
                }

                MessagingService.Publish(new DocumentOpenedMessage(this, document));
            }
            catch (Exception exception)
            {
                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not open document:") + exception.FormatException());
            }
        }

        public void CloseDocument(IDocument document)
        {
            if (CurrentDocument == document)
            {
                CurrentDocument = null;
            }

            if (PreviousDocument == document)
            {
                PreviousDocument = null;
            }

            UIHelper.RunOnGuiThread(delegate
            {
                OpenDocuments.Remove(document);
            });
            MessagingService.Publish(new DocumentClosedMessage(this, document));
        }

        public bool AnyUnSavedDocuments()
        {
            return OpenDocuments.Any((IDocument d) => d.HasBeenModified);
        }

        public bool CloseAllDocuments(bool promptForSave)
        {
            if (promptForSave && AnyUnSavedDocuments())
            {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("The following documents have been modified: " + Environment.NewLine + string.Join("", from d in OpenDocuments
                                                                                                                                                                          where d.HasBeenModified
                                                                                                                                                                          select "\t" + d.Title + Environment.NewLine) + "Save all?", "Save all?", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (messageBoxResult == MessageBoxResult.Yes)
                {
                    foreach (IDocument openDocument in OpenDocuments)
                    {
                        openDocument.Save();
                    }
                }

                _ = 7;
                if (messageBoxResult == MessageBoxResult.Cancel)
                {
                    return false;
                }
            }

            IDocument[] array = OpenDocuments.ToArray();
            foreach (IDocument document in array)
            {
                CloseDocument(document);
                CurrentDocument = null;
            }

            PreviousDocument = null;
            return true;
        }
    }
}
