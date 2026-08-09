using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public static class IEnumerableExtensions
    {
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (T item in source)
            {
                action(item);
            }
        }

        public static int IndexOf<TSource>(this IEnumerable<TSource> source, TSource item)
        {
            return source.IndexOf(item, null);
        }

        public static int IndexOf<TSource>(this IEnumerable<TSource> source, TSource item, IEqualityComparer<TSource> itemComparer)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            IList<TSource>? list = source as IList<TSource>;
            if (list != null)
            {
                return list.IndexOf(item);
            }

            IList? list2 = source as IList;
            if (list2 != null)
            {
                return list2.IndexOf(item);
            }

            int num = 0;
            foreach (TSource item2 in source)
            {
                if (itemComparer.Equals(item, item2))
                {
                    return num;
                }

                num++;
            }

            return -1;
        }
    }
}
