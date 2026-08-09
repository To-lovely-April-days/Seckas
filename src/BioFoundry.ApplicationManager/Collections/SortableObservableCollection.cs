using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Collections
{
    public class SortableObservableCollection<T> : ObservableCollection<T>
    {
        public SortableObservableCollection()
        {
        }

        public SortableObservableCollection(IEnumerable<T> collection)
            : base(collection)
        {
        }

        public void Sort<TKey>(Func<T, TKey> keySelector)
        {
            InternalSort(base.Items.OrderBy(keySelector));
        }

        public void Sort<TKey>(Func<T, TKey> keySelector, IComparer<TKey> comparer)
        {
            InternalSort(base.Items.OrderBy(keySelector, comparer));
        }

        private void InternalSort(IEnumerable<T> sortedItems)
        {
            List<T> list = sortedItems.ToList();
            foreach (T item in list)
            {
                Move(IndexOf(item), list.IndexOf(item));
            }
        }
    }
}
