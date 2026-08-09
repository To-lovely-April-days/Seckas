using IntegratedSolutionsNet60.UI.WPF.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.UI.WPF.Extensions
{
    [TypeConverter(typeof(DescriptiveEnumConverter))]
    public enum SomeEnum
    {
        [Description("Specify an EnumListSource Type property")]
        SomeValue,

        [Description("to display something more meaningful here.")]
        SomeOtherValue
    }
}
