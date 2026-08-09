using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class CsvFileParser
    {
        public static DataTable ParseToDataTable(string fileName)
        {
            return ParseToDataTable(fileName, includeHeaders: false);
        }

        public static DataTable ParseToDataTable(string fileName, bool includeHeaders)
        {
            return new GenericParserAdapter(fileName)
            {
                IncludeFileLineNumber = false,
                ColumnDelimiter = ',',
                FirstRowHasHeader = !includeHeaders,
                FirstRowSetsExpectedColumnCount = true,
                TextFieldType = FieldType.Delimited,
                TextQualifier = '"',
                TrimResults = true
            }.GetDataTable();
        }

        public static List<List<string>> Parse(string fileName, bool includeHeaders)
        {
            return new GenericParserAdapter(fileName)
            {
                IncludeFileLineNumber = false,
                ColumnDelimiter = ',',
                FirstRowHasHeader = !includeHeaders,
                FirstRowSetsExpectedColumnCount = true,
                TextFieldType = FieldType.Delimited,
                TextQualifier = '"',
                TrimResults = true
            }.GetRawData();
        }

        public static List<string> ParseHeaders(string fileName)
        {
            return Parse(fileName, includeHeaders: true).ElementAt(0);
        }

        public static void WriteDataTableToCsvFile(string fileName, DataTable table)
        {
            StringBuilder stringBuilder = new StringBuilder();
            IEnumerable<string> values = from DataColumn column in table.Columns
                                         select column.ColumnName;
            stringBuilder.AppendLine(string.Join(",", values));
            foreach (DataRow row in table.Rows)
            {
                IEnumerable<string> values2 = row.ItemArray.Select(delegate (object field)
                {
                    string text = field.ToString();
                    if (text.Contains(','))
                    {
                        text = "\"" + text + "\"";
                    }

                    return text;
                });
                stringBuilder.AppendLine(string.Join(",", values2));
            }

            File.WriteAllText(fileName, stringBuilder.ToString());
        }
    }
}
