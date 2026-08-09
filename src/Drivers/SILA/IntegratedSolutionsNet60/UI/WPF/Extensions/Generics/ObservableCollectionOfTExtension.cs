using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace IntegratedSolutionsNet60.UI.WPF.Extensions.Generics
{
    [ContentProperty("Items")]
    public class ObservableCollectionOfTExtension : CollectionOfTExtensionBase<IList>
    {
        protected override Type GetCollectionType(Type typeArgument)
        {
            return typeof(ObservableCollection<>).MakeGenericType(new Type[]
            {
                typeArgument
            });
        }
    }
}
