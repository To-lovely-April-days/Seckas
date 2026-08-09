using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class ExcelFileProcessor
    {
        public static bool IsExcelFile(string fileName)
        {
            return fileName.ToLower().EndsWith("xls") || fileName.ToLower().EndsWith("xlsx");
        }

        public IList<string> GetWorksheetNames(string fileName)
        {
            if (!new FileInfo(fileName).Exists)
            {
                throw new InvalidOperationException("Excel file not found at specified path: " + fileName);
            }
            string[] array = fileName.Split(new char[]
            {
                '.'
            });
            string a = array[array.Length - 1];
            if (a == "xlsx")
            {
                List<string> list = new List<string>();
                using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(fileName)))
                {
                    for (int i = 1; i <= excelPackage.Workbook.Worksheets.Count; i++)
                    {
                        list.Add(excelPackage.Workbook.Worksheets[i].Name);
                    }
                }
                return list;
            }
            if (a == "xls")
            {
                HSSFWorkbook hssfworkbook;
                using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    hssfworkbook = new HSSFWorkbook(fileStream);
                }
                List<string> list2 = new List<string>();
                for (int j = 0; j < hssfworkbook.NumberOfSheets; j++)
                {
                    list2.Add(hssfworkbook.GetSheetAt(j).SheetName);
                }
                return list2;
            }
            return null;
        }

        public static string GetExtensionOfExcelSheet(string fileName)
        {
            if (!new FileInfo(fileName).Exists)
            {
                throw new InvalidOperationException("Excel file not found at specified path: " + fileName);
            }
            string[] array = fileName.Split(new char[]
            {
                '.'
            });
            if (array.Length < 2)
            {
                throw new InvalidOperationException("Excel file does not have a valid extension: " + fileName);
            }
            return array[array.Length - 1].ToLower();
        }

        public IList<string> ReadExcelFile(string fileName, char cellDelimiter)
        {
            string extensionOfExcelSheet = ExcelFileProcessor.GetExtensionOfExcelSheet(fileName);
            if (extensionOfExcelSheet == "xlsx")
            {
                return this.ReadExcelFile(fileName, "xlsx", cellDelimiter, string.Empty, 1);
            }
            if (extensionOfExcelSheet == "xls")
            {
                return this.ReadExcelFile(fileName, "xls", cellDelimiter, string.Empty, 1);
            }
            throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + extensionOfExcelSheet);
        }

        public IList<string> ReadExcelFileAllSheets(string fileName, char cellDelimiter, List<string> sheetNames, bool skipHeaderRow)
        {
            string extensionOfExcelSheet = ExcelFileProcessor.GetExtensionOfExcelSheet(fileName);
            IEnumerable<string> worksheetNames = this.GetWorksheetNames(fileName);
            List<string> list = new List<string>();
            sheetNames.Clear();
            foreach (string text in worksheetNames)
            {
                if (extensionOfExcelSheet != "xlsx" && extensionOfExcelSheet != "xls")
                {
                    throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + extensionOfExcelSheet);
                }
                IEnumerable<string> enumerable = this.ReadExcelFile(fileName, extensionOfExcelSheet, cellDelimiter, text, 0);
                if (skipHeaderRow)
                {
                    enumerable = enumerable.Skip(1);
                }
                list.AddRange(enumerable);
                if (enumerable.Any<string>())
                {
                    foreach (string text2 in enumerable)
                    {
                        sheetNames.Add(text);
                    }
                }
            }
            return list;
        }

        public IList<string> ReadExcelFile(string fileName, char cellDelimiter, string workSheetName)
        {
            string extensionOfExcelSheet = ExcelFileProcessor.GetExtensionOfExcelSheet(fileName);
            if (extensionOfExcelSheet == "xlsx")
            {
                return this.ReadExcelFile(fileName, "xlsx", cellDelimiter, workSheetName, 0);
            }
            if (extensionOfExcelSheet == "xls")
            {
                return this.ReadExcelFile(fileName, "xls", cellDelimiter, workSheetName, 0);
            }
            throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + extensionOfExcelSheet);
        }

        public IList<string> ReadExcelFile(string fileName, char cellDelimiter, int oneBasedWorksheetIndex)
        {
            string extensionOfExcelSheet = ExcelFileProcessor.GetExtensionOfExcelSheet(fileName);
            if (extensionOfExcelSheet == "xlsx")
            {
                return this.ReadExcelFile(fileName, "xlsx", cellDelimiter, string.Empty, oneBasedWorksheetIndex);
            }
            if (extensionOfExcelSheet == "xls")
            {
                return this.ReadExcelFile(fileName, "xls", cellDelimiter, string.Empty, oneBasedWorksheetIndex);
            }
            throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + extensionOfExcelSheet);
        }

        private IList<string> ReadExcelFile(string fileName, string extension, char cellDelimiter, string workSheetName, int oneBasedWorksheetIndex)
        {
            if (extension == "xlsx")
            {
                List<string> list = new List<string>();
                using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(fileName)))
                {
                    ExcelWorksheet excelWorksheet = null;
                    if (string.IsNullOrEmpty(workSheetName))
                    {
                        excelWorksheet = excelPackage.Workbook.Worksheets[oneBasedWorksheetIndex];
                    }
                    else
                    {
                        if (!this.GetWorksheetNames(fileName).Contains(workSheetName))
                        {
                            throw new InvalidOperationException("The Excel workbook does not contain a worksheet named: " + workSheetName);
                        }
                        foreach (ExcelWorksheet excelWorksheet2 in excelPackage.Workbook.Worksheets)
                        {
                            if (excelWorksheet2.Name == workSheetName)
                            {
                                excelWorksheet = excelWorksheet2;
                            }
                        }
                    }
                    if (excelWorksheet.Dimension != null)
                    {
                        for (int i = 1; i <= excelWorksheet.Dimension.End.Row; i++)
                        {
                            string text = string.Empty;
                            for (int j = 1; j <= excelWorksheet.Dimension.End.Column; j++)
                            {
                                if (excelWorksheet.Cells[i, j].Value != null)
                                {
                                    text = text + excelWorksheet.Cells[i, j].Value.ToString() + cellDelimiter.ToString();
                                }
                                else
                                {
                                    text += cellDelimiter.ToString();
                                }
                            }
                            list.Add(text);
                        }
                    }
                    return list;
                }
            }
            if (extension == "xls")
            {
                HSSFWorkbook hssfworkbook;
                using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    hssfworkbook = new HSSFWorkbook(fileStream);
                }
                ISheet sheet = null;
                if (string.IsNullOrEmpty(workSheetName))
                {
                    sheet = hssfworkbook.GetSheetAt(oneBasedWorksheetIndex - 1);
                }
                else
                {
                    if (!this.GetWorksheetNames(fileName).Contains(workSheetName))
                    {
                        throw new InvalidOperationException("The Excel workbook does not contain a worksheet named: " + workSheetName);
                    }
                    for (int k = 0; k < hssfworkbook.NumberOfSheets; k++)
                    {
                        if (hssfworkbook.GetSheetAt(k).SheetName == workSheetName)
                        {
                            sheet = hssfworkbook.GetSheetAt(k);
                        }
                    }
                }
                List<string> list2 = new List<string>();
                for (int l = 0; l <= sheet.LastRowNum; l++)
                {
                    string text2 = string.Empty;
                    for (int m = 0; m < (int)sheet.GetRow(l).LastCellNum; m++)
                    {
                        if (sheet.GetRow(l).GetCell(m, MissingCellPolicy.RETURN_BLANK_AS_NULL) != null)
                        {
                            text2 = text2 + sheet.GetRow(l).GetCell(m, MissingCellPolicy.RETURN_BLANK_AS_NULL).StringCellValue + cellDelimiter.ToString();
                        }
                        else
                        {
                            text2 += cellDelimiter.ToString();
                        }
                    }
                    list2.Add(text2);
                }
                return list2;
            }
            throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + extension);
        }

        public void WriteExcelFile(string fileName, IList<string> data, char cellDelimiter)
        {
            this.WriteExcelFile(fileName, data, cellDelimiter, "Sheet1");
        }

        public void WriteExcelFile(string fileName, IList<string> data, char cellDelimiter, string workSheetName)
        {
            FileInfo newFile = new FileInfo(fileName);
            string[] array = fileName.Split(new char[]
            {
                '.'
            });
            if (array.Length < 2)
            {
                throw new InvalidOperationException("Specified file does not have a valid extension: " + fileName);
            }
            string text = array[array.Length - 1];
            if (text == "xlsx")
            {
                using (ExcelPackage excelPackage = new ExcelPackage(newFile))
                {
                    ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add(workSheetName);
                    for (int i = 0; i < data.Count; i++)
                    {
                        string[] array2 = data[i].Split(new char[]
                        {
                            cellDelimiter
                        });
                        for (int j = 0; j < array2.Length; j++)
                        {
                            if (array2[j] != "")
                            {
                                excelWorksheet.Cells[i + 1, j + 1].Value = array2[j];
                            }
                        }
                    }
                    excelPackage.Save();
                    return;
                }
            }
            if (text == "xls")
            {
                HSSFWorkbook hssfworkbook = new HSSFWorkbook();
                hssfworkbook.CreateSheet(workSheetName);
                ((HSSFSheet)hssfworkbook.GetSheetAt(0)).AlternativeFormula = false;
                ((HSSFSheet)hssfworkbook.GetSheetAt(0)).AlternativeExpression = false;
                ISheet sheetAt = hssfworkbook.GetSheetAt(0);
                for (int k = 0; k < data.Count; k++)
                {
                    string[] array3 = data[k].Split(new char[]
                    {
                        cellDelimiter
                    });
                    sheetAt.CreateRow(k);
                    for (int l = 0; l < array3.Length; l++)
                    {
                        if (array3[l] != "")
                        {
                            sheetAt.GetRow(k).CreateCell(l);
                            sheetAt.GetRow(k).GetCell(l).SetCellValue(array3[l]);
                        }
                    }
                }
                FileStream fileStream = new FileStream(fileName, FileMode.CreateNew);
                hssfworkbook.Write(fileStream);
                fileStream.Close();
                return;
            }
            throw new InvalidOperationException("Unrecognized extension found. Expected: .xlsx or .xls Found: " + text);
        }

        internal const string EmptyCellPlaceHolder = "";
    }
}
