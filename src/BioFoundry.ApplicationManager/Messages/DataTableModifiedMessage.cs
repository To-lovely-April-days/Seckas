using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class DataTableModifiedMessage : Message
    {
        private string TableNamePrivate;

        public string TableName
        {
            get
            {
                return TableNamePrivate;
            }
            set
            {
                if (TableNamePrivate != value)
                {
                    TableNamePrivate = value;
                }
            }
        }

        public DataTableModifiedMessage(object sender, string tableName)
            : base(sender)
        {
            TableName = tableName;
        }
    }
}
