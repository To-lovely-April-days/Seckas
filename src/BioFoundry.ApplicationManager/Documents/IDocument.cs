using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Documents
{
    public interface IDocument : IViewable
    {
        string Title { get; }

        string Id { get; }

        bool HasBeenModified { get; }

        bool IsBookmarked { get; set; }

        XRelayCommand Bookmark { get; }

        new object GetView(ViewContext viewContext);

        void Save();

        void Close(bool save);
    }
}
