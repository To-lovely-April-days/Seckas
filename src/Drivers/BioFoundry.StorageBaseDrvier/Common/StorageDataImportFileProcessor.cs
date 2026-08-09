using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows; 

namespace BioFoundry.StorageBaseDrvier
{
	public static class StorageDataImportFileProcessor
	{
		public static void Process(string fileName, StorageManager storageManager, bool promptOnUnknownLabware = false)
		{
			try
			{
				List<string> list = (from l in BootStrapper.GetInstance<LabwareManager>().Labware
				select l.Name).ToList<string>();
				DataTable dataTable = null;
				if (ExcelFileParser.IsExcelFile(fileName))
				{
					dataTable = ExcelFileParser.ParseToDataTable(fileName);
				}
				else
				{
					dataTable = CsvFileParser.ParseToDataTable(fileName);
				}

				List<string> list2 = new ShelfRow().GetDataByHeaderMap().Keys.ToList<string>();
				list2.Remove(ShelfRow.HOTEL_HEADER);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					string fileColName = dataColumn.ColumnName;
					string text = list2.FirstOrDefault((string s) => string.Compare(s.ToLower(), fileColName.ToLower(), true) == 0);
					if (text != null)
					{
						dictionary.Add(dataColumn.ColumnName, text);
					}
				}

				List<string> list3 = new List<string>();
				if (dictionary.ContainsValue("Labware"))
				{
					string key = dictionary.First((KeyValuePair<string, string> l) => l.Value == "Labware").Key;
					foreach (object obj2 in dataTable.Rows)
					{
						string text2 = ((DataRow)obj2)[key].ToString();
						if (!string.IsNullOrEmpty(text2) && !list.Contains(text2) && !list3.Contains(text2))
						{
							list3.Add(text2);
						}
					}
				}
				if (list3.Count != 0)
				{
					string text3 = "";
					foreach (string str in list3)
					{
						text3 = text3 + "   " + str + Environment.NewLine;
					}
					string text4 = "The file '" + fileName + "' cannot be imported because it includes the following labware which are not defined in the BioFoundry Labware Editor:" + Environment.NewLine;
					text4 += text3;
					if (!promptOnUnknownLabware)
					{
						Log.WriteLine(EventType.Error, text4);
						throw new InvalidOperationException(text4);
					}
					if (MessageBox.Show(text4 + Environment.NewLine + "To import the file but ignore the undefined labware select [OK], otherwise select [Cancel] and then create the labware in the BioFoundry Labware Editor.", "Unknown Labware", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
					{
						return;
					}
				}
				if (dictionary.Values.FirstOrDefault((string s) => s == ShelfRow.BARCODE_HEADER) == null)
				{
					DataColumn dataColumn2 = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "id");
					string key2 = (dataColumn2 != null) ? dataColumn2.ColumnName : dataTable.Columns.Cast<DataColumn>().First<DataColumn>().ColumnName;
					dictionary.Add(key2, ShelfRow.BARCODE_HEADER);
				}
				string text5 = string.Empty;
				DataColumn dataColumn3 = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "shelf");
				if (dataColumn3 != null)
				{
					text5 = dataColumn3.ColumnName;
				}
				string text6 = string.Empty;
				DataColumn dataColumn4 = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == ShelfRow.HOTEL_HEADER.ToLower() || c.ColumnName.ToLower() == "stack");
				if (dataColumn4 != null)
				{
					text6 = dataColumn4.ColumnName;
				}

				storageManager.DataTableHelper.ClearRandomAccessHotels();
				List<RandomAccessHotel> list4 = (from p in storageManager.SelectedStorageConfiguration.PlateSources
				where p is RandomAccessHotel
				select p).Cast<RandomAccessHotel>().ToList<RandomAccessHotel>();
				if (!list4.Any<RandomAccessHotel>())
				{
					throw new InvalidOperationException("No random access hotels have been defined.");
				}
				int num = 1;
				int num2 = 0;
				int num3 = 0;
				foreach (object obj3 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj3;
					int shelfIndex = string.IsNullOrEmpty(text5) ? num : int.Parse(dataRow[text5].ToString());
					string hotelName = string.IsNullOrEmpty(text6) ? list4[num2].Name : dataRow[text6].ToString();
					ShelfRow shelfRow = storageManager.AllShelves.FirstOrDefault((ShelfRow c) => c.Hotel == hotelName && c.Shelf == shelfIndex);
					if (shelfRow == null)
					{
						shelfRow = storageManager.AllShelves[num3];
					}
					Dictionary<string, Action<string>> dataByHeaderMap = shelfRow.GetDataByHeaderMap();
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						string item = dataRow[keyValuePair.Key].ToString();
						string obj4 = (keyValuePair.Value == "Labware" && list3.Contains(item)) ? "" : dataRow[keyValuePair.Key].ToString();
						dataByHeaderMap[keyValuePair.Value](obj4);
					}
					num++;
					if (num > list4[num2].Shelves)
					{
						num = 1;
						num2++;
					}
					num3++;
				}
			}
			catch (InvalidOperationException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error importing storage data file") + fileName + "': " + ex2.Message, ex2);
			}
		}

		public static void ProcessForLIFO(string fileName, StorageManager storageManager)
		{
			try
			{
				DataTable dataTable;
				if (ExcelFileParser.IsExcelFile(fileName))
				{
					dataTable = ExcelFileParser.ParseToDataTable(fileName);
				}
				else
				{
					dataTable = CsvFileParser.ParseToDataTable(fileName);
				}
				string text = string.Empty;
				DataColumn dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "stack");
				if (dataColumn != null)
				{
					text = dataColumn.ColumnName;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = dataTable.Columns.Cast<DataColumn>().First<DataColumn>().ColumnName;
				}
				string text2 = string.Empty;
				dataColumn = dataTable.Columns.Cast<DataColumn>().FirstOrDefault((DataColumn c) => c.ColumnName.ToLower() == "plates in stack" || c.ColumnName.ToLower() == "plates_in_stack");
				if (dataColumn != null)
				{
					text2 = dataColumn.ColumnName;
				}
				storageManager.DataTableHelper.ClearLIFOStacks();
				if (!(from p in storageManager.SelectedStorageConfiguration.PlateSources
				where p is LIFOStack
				select p).Cast<LIFOStack>().ToList<LIFOStack>().Any<LIFOStack>())
				{
					throw new InvalidOperationException("No LIFO stacks have been defined.");
				}
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int platesInStack = 0;
					if (string.IsNullOrWhiteSpace(text2))
					{
						throw new InvalidOperationException("Could not find column 'Plates in Stack'");
					}
					string text3 = dataRow[text2].ToString();
					if (!int.TryParse(text3, out platesInStack))
					{
						throw new InvalidOperationException("Could not parse 'Plates in Stack' column from value '" + text3 + "'");
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						throw new InvalidOperationException("Could not find column 'Stack'");
					}
					string name = dataRow[text].ToString();
					LIFOContent content = new LIFOContent
					{
						PlatesInStack = platesInStack,
						Name = name
					};
					StackContentRow stackContentRow = storageManager.AllStackContents.FirstOrDefault((StackContentRow c) => c.Stack == content.Name);
					if (stackContentRow != null)
					{
						stackContentRow.Plates_In_Stack = content.PlatesInStack;
					}
					else
					{
						storageManager.AllStackContents[num].Plates_In_Stack = content.PlatesInStack;
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(LanguageManager.Instance.GetLangValue("Error processing file:") + fileName + " - " + ex.Message);
			}
		}

		public static void WriteLIFOStorageToFile(string fileName, StorageManager storageManager)
		{
			try
			{
				string stackTableName = storageManager.DataTableHelper.StackTableName;
				DataTable table = storageManager.RuntimeDataManager.GetTable(stackTableName);
				CsvFileParser.WriteDataTableToCsvFile(fileName, table);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error writing LIFO storage file:") + fileName + " - " + ex.Message);
			}
		}

		public static void WriteRandomAccessStorageToFile(string fileName, StorageManager storageManager)
		{
			try
			{
				string hotelTableName = storageManager.DataTableHelper.HotelTableName;
				DataTable table = storageManager.RuntimeDataManager.GetTable(hotelTableName);
				CsvFileParser.WriteDataTableToCsvFile(fileName, table);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Error writing Random Access storage file:") + fileName + " - " + ex.Message);
			}
		}
	}
}
