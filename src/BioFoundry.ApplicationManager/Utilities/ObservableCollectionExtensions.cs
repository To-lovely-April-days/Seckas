using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class ObservableCollectionExtensions
    {
        public static void Sort<T, U>(this ObservableCollection<T> collection, Func<T, U> sortFunction)
        {
            List<T> list = collection.OrderBy(sortFunction).ToList();
            for (int i = 0; i < list.Count(); i++)
            {
                collection.Move(collection.IndexOf(list[i]), i);
            }
        }

        public static void Sort<T>(this ObservableCollection<T> collection) where T : IComparable
        {
            List<T> list = collection.OrderBy((T x) => x).ToList();
            for (int i = 0; i < list.Count(); i++)
            {
                collection.Move(collection.IndexOf(list[i]), i);
            }
        }
    }
}
