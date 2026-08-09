using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    [Serializable]
    public class ParsingException : Exception
    {
        private const string SERIALIZATION_COLUMN_NUMBER = "ColumnNumber";

        private const string SERIALIZATION_FILE_ROW_NUMBER = "FileRowNumber";

        private int m_intFileRowNumber;

        private int m_intColumnNumber;

        public int FileRowNumber => m_intFileRowNumber;

        public int ColumnNumber => m_intColumnNumber;

        public ParsingException()
        {
        }

        public ParsingException(string strMessage, int intFileRowNumber, int intColumnNumber)
            : base(strMessage)
        {
            m_intFileRowNumber = intFileRowNumber;
            m_intColumnNumber = intColumnNumber;
        }

        protected ParsingException(SerializationInfo sInfo, StreamingContext sContext)
            : base(sInfo, sContext)
        {
            m_intFileRowNumber = sInfo.GetInt32("FileRowNumber");
            m_intColumnNumber = sInfo.GetInt32("ColumnNumber");
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("FileRowNumber", m_intFileRowNumber);
            info.AddValue("ColumnNumber", m_intColumnNumber);
        }
    }
}
