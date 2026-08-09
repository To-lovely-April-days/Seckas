using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public interface IHelpMarkdownProvider
    {
        Stream ZipResource { get; }

        string Name { get; }

        string Category { get; }

        string Subcategory { get; }
    }
}
