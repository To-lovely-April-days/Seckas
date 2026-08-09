using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace IntegratedSolutionsNet60.UI.WPF.Extensions
{
    [MarkupExtensionReturnType(typeof(Array))]
    public class EnumItemsSourceExtension : MarkupExtension
    {
        public Type EnumType { get; set; }


        public EnumItemsSourceExtension(Type enumerationType)
        {
            this.EnumType = enumerationType;
        }


        public EnumItemsSourceExtension() : this(typeof(SomeEnum))
        {
        }

   
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Enum.GetValues(this.EnumType);
        }
    }
}
