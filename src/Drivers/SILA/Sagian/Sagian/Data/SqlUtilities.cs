 
using Sagian.TestingFramework;
using System;
using System.Data.SqlTypes;
using System.IO;
using System.Text; 
namespace Sagian.Data
{
  [Owner("Chris Frolik")]
  public class SqlUtilities
  {
    public static string EscapeSingleQuotes(string str)
    {
      StringBuilder stringBuilder = new StringBuilder();
      for (int index = 0; index < str.Length; ++index)
      {
        if (str[index] == '\'')
          stringBuilder.Append("''");
        else
          stringBuilder.Append(str[index]);
      }
      return stringBuilder.ToString();
    }

    public static string BuildConnectionString(
      string serverName,
      string databaseName,
      string appName)
    {
      return string.Format("Application Name={0};data source={1};initial catalog={2};integrated security=SSPI;persist security info=False", (object) appName, (object) serverName, (object) databaseName);
    }

    public static string BuildConnectionStringUnpooled(
      string serverName,
      string databaseName,
      string appName)
    {
      return string.Format("Application Name={0};data source={1};initial catalog={2};integrated security=SSPI;persist security info=False;Pooling='false'", (object) appName, (object) serverName, (object) databaseName);
    }

    public static string DefaultApplicationName => Path.GetFileNameWithoutExtension(AppContext.BaseDirectory);

    public static SqlString ToSqlString(string s) => !(s == "") ? (SqlString) s : SqlString.Null;

    public static SqlDateTime ToSqlDateTime(string s)
    {
      try
      {
        return s == "" ? SqlDateTime.Null : (SqlDateTime) Convert.ToDateTime(s);
      }
      catch
      {
        return SqlDateTime.Null;
      }
    }
  }
}
