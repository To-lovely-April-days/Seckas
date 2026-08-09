using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class ExcelFileParser
    {
        public static string DateTimeFormat { get; set; }

        public static bool IsExcelFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return false;
            }
            string text = fileName.ToLower();
            return text.EndsWith("xls") || text.EndsWith("xlsx");
        }

        public static DataTable ParseToDataTable(string fileName)
        {
            return ExcelFileParser.ParseToDataTable(fileName, 0);
        }

        public static DataTable ParseToDataTable(string fileName, string sheetName)
        {
            bool flag = fileName.ToLower().EndsWith("xlsx");
            IWorkbook workbook = null;
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                if (flag)
                {
                    workbook = new XSSFWorkbook(fileStream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fileStream);
                }
            }
            int sheetIndex = 0;
            for (int i = 0; i < workbook.NumberOfSheets; i++)
            {
                if (sheetName == workbook.GetSheetAt(i).SheetName)
                {
                    sheetIndex = i;
                    break;
                }
            }
            return ExcelFileParser.ParseToDataTable(fileName, sheetIndex);
        }

        public static DataTable ParseToDataTable(string fileName, int sheetIndex)
        {
            bool flag = fileName.ToLower().EndsWith("xlsx");
            IWorkbook workbook = null;
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                if (flag)
                {
                    workbook = new XSSFWorkbook(fileStream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fileStream);
                }
            }
            IEnumerator rowEnumerator = workbook.GetSheetAt(sheetIndex).GetRowEnumerator();
            DataTable dataTable = new DataTable();
            while (rowEnumerator.MoveNext())
            {
                object obj = rowEnumerator.Current;
                IRow row = obj as IRow;
                if (dataTable.Columns.Count < (int)row.LastCellNum)
                {
                    for (int i = 0; i < (int)row.LastCellNum; i++)
                    {
                        string name = Convert.ToChar(65 + i).ToString();
                        if (!dataTable.Columns.Cast<DataColumn>().Any((DataColumn c) => c.ColumnName == name))
                        {
                            dataTable.Columns.Add(name);
                        }
                    }
                }
                DataRow dataRow = dataTable.NewRow();
                for (int j = 0; j < (int)row.LastCellNum; j++)
                {
                    ICell cell = row.GetCell(j);
                    if (cell == null)
                    {
                        dataRow[j] = null;
                    }
                    else if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                    {
                        if (string.IsNullOrEmpty(ExcelFileParser.DateTimeFormat))
                        {
                            dataRow[j] = cell.DateCellValue;
                        }
                        else
                        {
                            dataRow[j] = cell.DateCellValue.ToString(ExcelFileParser.DateTimeFormat);
                        }
                    }
                    else if (cell.CellType == CellType.Numeric)
                    {
                        dataRow[j] = cell.NumericCellValue;
                    }
                    else
                    {
                        dataRow[j] = cell.ToString();
                    }
                }
                dataTable.Rows.Add(dataRow);
            }
            return dataTable;
        }

        public static List<List<string>> Parse(string fileName, bool includeHeaders)
        {
            return ExcelFileParser.Parse(fileName, 0, includeHeaders);
        }

        public static List<List<string>> Parse(string fileName, string sheetName, bool includeHeaders)
        {
            bool flag = fileName.ToLower().EndsWith("xlsx");
            IWorkbook workbook = null;
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                if (flag)
                {
                    workbook = new XSSFWorkbook(fileStream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fileStream);
                }
            }
            int sheetIndex = 0;
            for (int i = 0; i < workbook.NumberOfSheets; i++)
            {
                if (sheetName == workbook.GetSheetAt(i).SheetName)
                {
                    sheetIndex = i;
                    break;
                }
            }
            return ExcelFileParser.Parse(fileName, sheetIndex, includeHeaders);
        }

        public static List<List<string>> Parse(string fileName, int sheetIndex, bool includeHeaders)
        {
            bool flag = fileName.ToLower().EndsWith("xlsx");
            IWorkbook workbook = null;
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                if (flag)
                {
                    workbook = new XSSFWorkbook(fileStream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fileStream);
                }
            }
            IEnumerator rowEnumerator = workbook.GetSheetAt(sheetIndex).GetRowEnumerator();
            List<List<string>> list = new List<List<string>>();
            int num = 0;
            while (rowEnumerator.MoveNext())
            {
                object obj = rowEnumerator.Current;
                IRow row = (IRow)obj;
                List<string> list2 = new List<string>();
                num = Math.Max(num, (int)row.LastCellNum);
                for (int i = 0; i < (int)row.LastCellNum; i++)
                {
                    ICell cell = row.GetCell(i);
                    string item = (cell == null) ? string.Empty : cell.ToString();
                    list2.Add(item);
                }
                list.Add(list2);
            }
            foreach (List<string> list3 in list)
            {
                while (list3.Count < num)
                {
                    list3.Add(string.Empty);
                }
            }
            if (!includeHeaders && list.Count > 0)
            {
                list.RemoveAt(0);
            }
            return list;
        }

        public static List<string> ParseHeaders(string fileName)
        {
            return ExcelFileParser.Parse(fileName, true).ElementAt(0);
        }

        public static IEnumerable<string> GetSheetNames(string fileName)
        {
            bool flag = fileName.ToLower().EndsWith("xlsx");
            IWorkbook workbook = null;
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                if (flag)
                {
                    workbook = new XSSFWorkbook(fileStream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fileStream);
                }
            }
            List<string> list = new List<string>();
            for (int i = 0; i < workbook.NumberOfSheets; i++)
            {
                list.Add(workbook.GetSheetAt(i).SheetName);
            }
            return list;
        }
    }
}
