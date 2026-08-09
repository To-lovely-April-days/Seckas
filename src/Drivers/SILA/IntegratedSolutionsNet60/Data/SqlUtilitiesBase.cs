using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    public class SqlUtilitiesBase
    {
        public static string EscapeSingleQuotes(string str)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '\'')
                {
                    stringBuilder.Append("''");
                }
                else
                {
                    stringBuilder.Append(str[i]);
                }
            }
            return stringBuilder.ToString();
        }


        public static string BuildConnectionString(string serverName, string databaseName, string appName)
        {
            return string.Format("Application Name={0};data source={1};initial catalog={2};integrated security=SSPI;persist security info=False", appName, serverName, databaseName);
        }


        public static string BuildConnectionStringUnpooled(string serverName, string databaseName, string appName)
        {
            return string.Format("Application Name={0};data source={1};initial catalog={2};integrated security=SSPI;persist security info=False;Pooling='false'", appName, serverName, databaseName);
        }


        public static string DefaultApplicationName
        {
            get
            {
                return Path.GetFileNameWithoutExtension(AppContext.BaseDirectory);
            }
        }

        public static SqlString ToSqlString(string s)
        {
            return (s == "") ? SqlString.Null : s;
        }

        public static SqlDateTime ToSqlDateTime(string s)
        {
            SqlDateTime result;
            try
            {
                if (s == "")
                {
                    result = SqlDateTime.Null;
                }
                else
                {
                    result = Convert.ToDateTime(s);
                }
            }
            catch
            {
                result = SqlDateTime.Null;
            }
            return result;
        }
    }
}
