using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    [AttributeUsage(AttributeTargets.Field)]
    public class SqlUserTypeLengthAttribute : Attribute, ISqlLengthAttribute
    {
        public SqlUserTypeLengthAttribute(string typeName, int defaultLength)
        {
            if (typeName == null)
            {
                typeName = "";
            }
            this._TypeName = typeName.ToLower();
            this._DefaultLength = defaultLength;
        }


        public string TypeName
        {
            get
            {
                return this._TypeName;
            }
        }


        public int DefaultLength
        {
            get
            {
                return this._DefaultLength;
            }
        }


        public string AsCheckListItem()
        {
            return string.Format("Type [{0}]", this.TypeName);
        }


        private string _TypeName;


        private int _DefaultLength;
    }
}
