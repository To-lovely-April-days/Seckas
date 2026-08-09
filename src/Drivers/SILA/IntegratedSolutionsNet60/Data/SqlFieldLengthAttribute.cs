using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    [AttributeUsage(AttributeTargets.Field)]
    public class SqlFieldLengthAttribute : Attribute, ISqlLengthAttribute
    {
        public SqlFieldLengthAttribute(string tableName, string fieldName, int defaultLength)
        {
            if (tableName == null)
            {
                tableName = "";
            }
            if (fieldName == null)
            {
                fieldName = "";
            }
            this._TableName = tableName.ToLower();
            this._FieldName = fieldName.ToLower();
            this._DefaultLength = defaultLength;
        }


        public string TableName
        {
            get
            {
                return this._TableName;
            }
        }


        public string FieldName
        {
            get
            {
                return this._FieldName;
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
            return string.Format("Column [{0}].[{1}]", this.TableName, this.FieldName);
        }


        private string _TableName;


        private string _FieldName;


        private int _DefaultLength;
    }
}
