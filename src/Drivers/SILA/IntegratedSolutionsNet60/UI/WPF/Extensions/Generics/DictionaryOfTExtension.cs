using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.UI.WPF.Extensions.Generics
{
    public class DictionaryOfTExtension : CollectionOfTExtensionBase<IDictionary>
    {
        protected override Type GetCollectionType(Type typeArgument)
        {
            return typeof(Dictionary<,>).MakeGenericType(new Type[]
            {
                typeof(object),
                typeArgument
            });
        }

        protected virtual void CopyItems(IDictionary oldItems)
        {
            IDictionary items = base.Items;
            foreach (object obj in oldItems)
            {
                DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
                items[dictionaryEntry.Key] = oldItems[dictionaryEntry.Key];
            }
        }
    }
}
