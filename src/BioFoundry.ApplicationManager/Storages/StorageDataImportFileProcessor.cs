using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Storages
{
    public static class StorageDataImportFileProcessor
    {
        public static void Process(string fileName, ContentManager contentManager)
        {
            try
            {
                DataTable dataTable = null;
                dataTable = ((!ExcelFileParser.IsExcelFile(fileName)) ? CsvFileParser.ParseToDataTable(fileName) : ExcelFileParser.ParseToDataTable(fileName));
                string text = string.Empty;
                DataColumn dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "barcode" || c.ColumnName.ToLower() == "id");
                if (dataColumn != null)
                {
                    text = dataColumn.ColumnName;
                }
                if (string.IsNullOrEmpty(text))
                {
                    text = dataTable.Columns.Cast<DataColumn>().First().ColumnName;
                }
                string text2 = string.Empty;
                dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "shelf");
                if (dataColumn != null)
                {
                    text2 = dataColumn.ColumnName;
                }
                string text3 = string.Empty;
                dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "hotel" || c.ColumnName.ToLower() == "stack");
                if (dataColumn != null)
                {
                    text3 = dataColumn.ColumnName;
                }
                contentManager.ClearRandomAccessHotels();
                List<RandomAccessHotel> list = contentManager.SelectedConfiguration.PlateSources.Where((PlateSource p) => p is RandomAccessHotel).Cast<RandomAccessHotel>().ToList();
                if (!list.Any())
                {
                    throw new InvalidOperationException("No random access hotels have been defined.");
                }
                int num = 1;
                int num2 = 0;
                int num3 = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    RandomAccessContent content = new RandomAccessContent
                    {
                        Barcode = row[text].ToString(),
                        Shelf = (string.IsNullOrEmpty(text2) ? num : int.Parse(row[text2].ToString())),
                        Name = (string.IsNullOrEmpty(text3) ? list[num2].Name : row[text3].ToString())
                    };
                    RandomAccessContent randomAccessContent = contentManager.RandomAccessContents.FirstOrDefault((RandomAccessContent c) => c.Name == content.Name && c.Shelf == content.Shelf);
                    if (randomAccessContent != null)
                    {
                        randomAccessContent.Barcode = content.Barcode;
                    }
                    else
                    {
                        contentManager.RandomAccessContents[num3].Barcode = content.Barcode;
                    }
                    num++;
                    if (num > list[num2].Shelves)
                    {
                        num = 1;
                        num2++;
                    }
                    num3++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error processing file:") + fileName + " - " + ex.Message);
            }
        }

        public static void Process(string fileName, StorageManager storageManager)
        {
            try
            {
                DataTable dataTable = null;
                dataTable = ((!ExcelFileParser.IsExcelFile(fileName)) ? CsvFileParser.ParseToDataTable(fileName) : ExcelFileParser.ParseToDataTable(fileName));
                string text = string.Empty;
                DataColumn dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "barcode" || c.ColumnName.ToLower() == "id");
                if (dataColumn != null)
                {
                    text = dataColumn.ColumnName;
                }
                if (string.IsNullOrEmpty(text))
                {
                    text = dataTable.Columns.Cast<DataColumn>().First().ColumnName;
                }
                string text2 = string.Empty;
                dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "shelf");
                if (dataColumn != null)
                {
                    text2 = dataColumn.ColumnName;
                }
                string text3 = string.Empty;
                dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "hotel" || c.ColumnName.ToLower() == "stack");
                if (dataColumn != null)
                {
                    text3 = dataColumn.ColumnName;
                }
                storageManager.ClearRandomAccessHotels();
                List<RandomAccessHotel> list = storageManager.SelectedConfiguration.PlateSources.Where((PlateSource p) => p is RandomAccessHotel).Cast<RandomAccessHotel>().ToList();
                if (!list.Any())
                {
                    throw new InvalidOperationException("No random access hotels have been defined.");
                }
                int num = 1;
                int num2 = 0;
                int num3 = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    RandomAccessContent content = new RandomAccessContent
                    {
                        Barcode = row[text].ToString(),
                        Shelf = (string.IsNullOrEmpty(text2) ? num : int.Parse(row[text2].ToString())),
                        Name = (string.IsNullOrEmpty(text3) ? list[num2].Name : row[text3].ToString())
                    };
                  RandomAccessContent randomAccessContent = storageManager.RandomAccessContents.FirstOrDefault((RandomAccessContent c) => c.Name == content.Name && c.Shelf == content.Shelf);
                    if (randomAccessContent != null)
                    {
                        randomAccessContent.Barcode = content.Barcode;
                    }
                    else
                    {
                        storageManager.RandomAccessContents[num3].Barcode = content.Barcode;
                    }
                    num++;
                    if (num > list[num2].Shelves)
                    {
                        num = 1;
                        num2++;
                    }
                    num3++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error processing file:") + fileName + " - " + ex.Message);
            }
        }
    }
}
