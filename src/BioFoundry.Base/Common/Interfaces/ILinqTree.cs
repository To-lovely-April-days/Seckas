using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public interface ILinqTree<T>
    {
        T Parent { get; }

        IEnumerable<T> Children();
    }
}
