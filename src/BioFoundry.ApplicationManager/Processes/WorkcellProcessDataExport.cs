using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.CustomProperties;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public static class WorkcellProcessDataExport
    {
        internal class CellReferenceTracker
        {
            internal enum ColTypes
            {
                Undefined,
                Start,
                End,
                Duration,
                Active,
                RobotGet,
                RobotPut
            }

            private const string _letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            private string _columnAlpha;

            public string ColumnHeader { get; set; }

            public uint RowIndex { get; set; }

            public uint ColIndex { get; set; }

            public string ColumnAlpha
            {
                get
                {
                    if (_columnAlpha != null)
                    {
                        return _columnAlpha;
                    }
                    return _columnAlpha = GetColumnString((int)(ColIndex - 1));
                }
            }

            public ColTypes ColType { get; set; }

            public string StartCellColAlpha { get; set; }

            public string EndCellColAlphs { get; set; }

            public bool EvenShading { get; set; }

            public bool HasData { get; set; }

            private static string GetColumnString(int value)
            {
                StringBuilder stringBuilder = new StringBuilder();
                do
                {
                    if (stringBuilder.Length > 0)
                    {
                        value--;
                    }
                    stringBuilder.Insert(0, "ABCDEFGHIJKLMNOPQRSTUVWXYZ"[value % "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length]);
                    value /= "ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length;
                }
                while (value > 0);
                return stringBuilder.ToString();
            }

            internal CellReferenceTracker(string columnHeader, uint colIndex, ColTypes colType)
            {
                ColumnHeader = columnHeader;
                ColIndex = colIndex;
                ColType = colType;
                HasData = false;
            }

            internal CellReferenceTracker(string columnHeader, uint colIndex, string startCellColAlpha, string endCellColAlphs, ColTypes colType)
                : this(columnHeader, colIndex, colType)
            {
                EndCellColAlphs = endCellColAlphs;
                StartCellColAlpha = startCellColAlpha;
            }
        }

        public const string DATETIME_FMT = "MM/dd/yy HH:mm:ss";

        public const string TIMESPAN_FMT = "d\\.hh\\:mm\\:ss\\.f";

        public const string DATA_TAG = "WorkcellProcessData:";

        public const string BARCODE_TAG = "Barcode";

        public const string DURATION_HEADER = "Duration";

        public const string ALL_STARTTIMES_HEADER = "All Start Times";

        public const string ALL_ENDTIMES_HEADER = "All End Times";

        public const string MIN_LABEL = "Min.";

        public const string MAX_LABEL = "Max";

        public const string MEDIAN_LABEL = "Median";

        public const string CV_LABEL = "CV (%)";

        public const string TOTAL_LABEL = "Total";

        private static string Format(TimeSpan timeSpan)
        {
            if (timeSpan.TotalSeconds < 0.0)
            {
                throw new InvalidOperationException("Negative timespan.");
            }
            string text = "";
            text = timeSpan.TotalDays > 1.0 ? "d\\.hh\\:mm\\:ss\\.f" : !(timeSpan.TotalHours > 1.0) ? "mm\\:ss\\.f" : "hh\\:mm\\:ss\\.f";
            return timeSpan.ToString(text);
        }

        public static void Export(WorkcellProcessData workcellProcessData, string filename, string dateTimeFormat = "MM/dd/yy HH:mm:ss", bool useCustomTimeSpanFormat = true, bool shrinkEmptySubprocessColumns = true)
        {
            using SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filename, SpreadsheetDocumentType.Workbook);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(WorkcellProcessData));
            string text = null;
            using (StringWriter stringWriter = new StringWriter())
            {
                xmlSerializer.Serialize(stringWriter, workcellProcessData);
                text = stringWriter.ToString();
            }
            CustomDocumentProperty customDocumentProperty = new CustomDocumentProperty();
            customDocumentProperty.VTBString = new VTBString(text);
            customDocumentProperty.Name = "Data" + workcellProcessData.Name;
            customDocumentProperty.PropertyId = 2;
            customDocumentProperty.FormatId = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}";
            CustomFilePropertiesPart customFilePropertiesPart = spreadsheetDocument.CustomFilePropertiesPart;
            if (customFilePropertiesPart == null)
            {
                customFilePropertiesPart = spreadsheetDocument.AddCustomFilePropertiesPart();
                customFilePropertiesPart.Properties = new DocumentFormat.OpenXml.CustomProperties.Properties();
            }
            DocumentFormat.OpenXml.CustomProperties.Properties properties = customFilePropertiesPart.Properties;
            if (properties != null)
            {
                properties.AppendChild(customDocumentProperty);
                properties.Save();
            }
            WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            WorkbookStylesPart workbookStylesPart = spreadsheetDocument.WorkbookPart.AddNewPart<WorkbookStylesPart>();
            workbookStylesPart.Stylesheet = new Stylesheet();
            OpenXmlCellStyleManager openXmlCellStyleManager = new OpenXmlCellStyleManager(workbookStylesPart.Stylesheet, dateTimeFormat);
            openXmlCellStyleManager.AddCellStyle("bioFoundry", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 12,
                FontColor = KnownColor.Green,
                Bold = true
            });
            openXmlCellStyleManager.AddCellStyle("title", new OpenXmlCellStyleManager.CellStyleConfig
            {
                Bold = true
            });
            openXmlCellStyleManager.AddCellStyle("barcode header", new OpenXmlCellStyleManager.CellStyleConfig
            {
                Bold = true,
                BottomBorderStyle = BorderStyleValues.Thick
            });
            openXmlCellStyleManager.AddCellStyle("even header", new OpenXmlCellStyleManager.CellStyleConfig
            {
                Bold = true,
                BottomBorderStyle = BorderStyleValues.Thick,
                FillColor = KnownColor.LightGray,
                FontSz = 8
            });
            openXmlCellStyleManager.AddCellStyle("odd header", new OpenXmlCellStyleManager.CellStyleConfig
            {
                Bold = true,
                BottomBorderStyle = BorderStyleValues.Thick,
                FontSz = 8
            });
            openXmlCellStyleManager.AddCellStyle("barcode", new OpenXmlCellStyleManager.CellStyleConfig());
            openXmlCellStyleManager.AddCellStyle("summary duration", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.Timespan
            });
            openXmlCellStyleManager.AddCellStyle("even", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FillColor = KnownColor.LightGray,
                FontSz = 8
            });
            openXmlCellStyleManager.AddCellStyle("odd", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8
            });
            openXmlCellStyleManager.AddCellStyle("even date", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FillColor = KnownColor.LightGray,
                FontSz = 8,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.CustomDateTime
            });
            openXmlCellStyleManager.AddCellStyle("odd date", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.CustomDateTime
            });
            openXmlCellStyleManager.AddCellStyle("even duration", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FillColor = KnownColor.LightGray,
                FontSz = 8,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.Timespan
            });
            openXmlCellStyleManager.AddCellStyle("odd duration", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.Timespan
            });
            openXmlCellStyleManager.AddCellStyle("placeholder", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FontColor = KnownColor.LightGray
            });
            openXmlCellStyleManager.AddCellStyle("summary duration header green", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FillColor = KnownColor.PaleGreen,
                Bold = true,
                BottomBorderStyle = BorderStyleValues.Thick
            });
            openXmlCellStyleManager.AddCellStyle("summary duration green", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FillColor = KnownColor.PaleGreen,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.Timespan
            });
            openXmlCellStyleManager.AddCellStyle("summary stats green", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FontSz = 8,
                FillColor = KnownColor.PaleGreen,
                FormatOption = OpenXmlCellStyleManager.CellStyleConfig.FormatOptions.NumericF2
            });
            openXmlCellStyleManager.AddCellStyle("blank green", new OpenXmlCellStyleManager.CellStyleConfig
            {
                FillColor = KnownColor.PaleGreen
            });
            UInt32Value uInt32Value = 1u;
            string[] array = new string[5] { "Statistics", "Minimum", "Maximum", "Average", "Median" };
            _ = new string[4] { "Minimum", "Median", "Maximum", "CV" };
            Dictionary<string, string> dictionary = new Dictionary<string, string>
            {
                { "_Start", "Starting Interval" },
                { "_End", "Ending Interval" },
                { "_Duration", "Duration" },
                { "_Active", "Active" },
                { "_RobotGet", "Robot Get Duration" },
                { "_RobotPut", "Robot Put Duration" }
            };
            Dictionary<string, string> dictionary2 = new Dictionary<string, string>
            {
                { "Minimum", "MIN" },
                { "Maximum", "MAX" },
                { "Average", "AVERAGE" },
                { "Median", "MEDIAN" }
            };
            Dictionary<string, DoubleValue> dictionary3 = new Dictionary<string, DoubleValue>
            {
                { "Barcode", 13.0 },
                { "Canceled", 8.0 },
                { "Labware_Type", 15.0 },
                { "Data", 4.5 },
                { "Complete", 9.0 }
            };
            WorkcellProcessData.PlateProcessData[] exportPlateProcesses = workcellProcessData.ExportPlateProcesses;
            foreach (WorkcellProcessData.PlateProcessData plateProcessData in exportPlateProcesses)
            {
                List<CellReferenceTracker> list = new List<CellReferenceTracker>();
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();
                Columns columns = new Columns();
                UInt32Value uInt32Value2 = 1u;
                OpenXmlElement[] array2 = new OpenXmlElement[1];
                Column obj = new Column
                {
                    Min = uInt32Value2
                };
                UInt32Value uInt32Value3 = uInt32Value2;
                uInt32Value2 = (uint)uInt32Value3 + 1;
                obj.Max = uInt32Value3;
                obj.Width = 18.0;
                obj.CustomWidth = true;
                array2[0] = obj;
                columns.Append(array2);
                bool flag = true;
                foreach (List<WorkcellProcessData.PlateSubprocessData> subProcessDatum in plateProcessData.SubProcessData)
                {
                    foreach (WorkcellProcessData.PlateSubprocessData item2 in (IEnumerable<WorkcellProcessData.PlateSubprocessData>)subProcessDatum)
                    {
                        DoubleValue width = item2.TimingData.Length == 0 && shrinkEmptySubprocessColumns ? 4 : 17;
                        DoubleValue width2 = item2.TimingData.Length == 0 && shrinkEmptySubprocessColumns ? 4 : 8;
                        CellReferenceTracker cellReferenceTracker;
                        list.Add(cellReferenceTracker = new CellReferenceTracker(item2.StartColumnHeader, uInt32Value2, CellReferenceTracker.ColTypes.Start)
                        {
                            EvenShading = flag
                        });
                        OpenXmlElement[] array3 = new OpenXmlElement[1];
                        Column obj2 = new Column
                        {
                            Min = uInt32Value2
                        };
                        UInt32Value uInt32Value4 = uInt32Value2;
                        uInt32Value2 = (uint)uInt32Value4 + 1;
                        obj2.Max = uInt32Value4;
                        obj2.Width = width;
                        obj2.CustomWidth = true;
                        array3[0] = obj2;
                        columns.Append(array3);
                        CellReferenceTracker cellReferenceTracker2;
                        list.Add(cellReferenceTracker2 = new CellReferenceTracker(item2.EndColumnHeader, uInt32Value2, CellReferenceTracker.ColTypes.End)
                        {
                            EvenShading = flag
                        });
                        OpenXmlElement[] array4 = new OpenXmlElement[1];
                        Column obj3 = new Column
                        {
                            Min = uInt32Value2
                        };
                        UInt32Value uInt32Value5 = uInt32Value2;
                        uInt32Value2 = (uint)uInt32Value5 + 1;
                        obj3.Max = uInt32Value5;
                        obj3.Width = width;
                        obj3.CustomWidth = true;
                        array4[0] = obj3;
                        columns.Append(array4);
                        list.Add(new CellReferenceTracker(item2.DurationColumnHeader, uInt32Value2, cellReferenceTracker.ColumnAlpha, cellReferenceTracker2.ColumnAlpha, CellReferenceTracker.ColTypes.Duration)
                        {
                            EvenShading = flag
                        });
                        OpenXmlElement[] array5 = new OpenXmlElement[1];
                        Column obj4 = new Column
                        {
                            Min = uInt32Value2
                        };
                        UInt32Value uInt32Value6 = uInt32Value2;
                        uInt32Value2 = (uint)uInt32Value6 + 1;
                        obj4.Max = uInt32Value6;
                        obj4.Width = width2;
                        obj4.CustomWidth = true;
                        array5[0] = obj4;
                        columns.Append(array5);
                        list.Add(new CellReferenceTracker(item2.ActiveColumnHeader, uInt32Value2, cellReferenceTracker.ColumnAlpha, cellReferenceTracker2.ColumnAlpha, CellReferenceTracker.ColTypes.Active)
                        {
                            EvenShading = flag
                        });
                        OpenXmlElement[] array6 = new OpenXmlElement[1];
                        Column obj5 = new Column
                        {
                            Min = uInt32Value2
                        };
                        UInt32Value uInt32Value7 = uInt32Value2;
                        uInt32Value2 = (uint)uInt32Value7 + 1;
                        obj5.Max = uInt32Value7;
                        obj5.Width = width2;
                        obj5.CustomWidth = true;
                        array6[0] = obj5;
                        columns.Append(array6);
                        if (item2.IsRobotGetTimesValid)
                        {
                            list.Add(new CellReferenceTracker(item2.RobotGetColumnHeader, uInt32Value2, cellReferenceTracker.ColumnAlpha, cellReferenceTracker2.ColumnAlpha, CellReferenceTracker.ColTypes.RobotGet)
                            {
                                EvenShading = flag
                            });
                            OpenXmlElement[] array7 = new OpenXmlElement[1];
                            Column obj6 = new Column
                            {
                                Min = uInt32Value2
                            };
                            UInt32Value uInt32Value8 = uInt32Value2;
                            uInt32Value2 = (uint)uInt32Value8 + 1;
                            obj6.Max = uInt32Value8;
                            obj6.Width = width2;
                            obj6.CustomWidth = true;
                            array7[0] = obj6;
                            columns.Append(array7);
                        }
                        if (item2.IsRobotPutTimesValid)
                        {
                            list.Add(new CellReferenceTracker(item2.RobotPutColumnHeader, uInt32Value2, cellReferenceTracker.ColumnAlpha, cellReferenceTracker2.ColumnAlpha, CellReferenceTracker.ColTypes.RobotPut)
                            {
                                EvenShading = flag
                            });
                            OpenXmlElement[] array8 = new OpenXmlElement[1];
                            Column obj7 = new Column
                            {
                                Min = uInt32Value2
                            };
                            UInt32Value uInt32Value9 = uInt32Value2;
                            uInt32Value2 = (uint)uInt32Value9 + 1;
                            obj7.Max = uInt32Value9;
                            obj7.Width = width2;
                            obj7.CustomWidth = true;
                            array8[0] = obj7;
                            columns.Append(array8);
                        }
                        flag = !flag;
                    }
                }
                CellReferenceTracker cellReferenceTracker3 = new CellReferenceTracker("Makespan", uInt32Value2, CellReferenceTracker.ColTypes.Undefined)
                {
                    EvenShading = flag
                };
                worksheetPart.Worksheet.AppendChild(columns);
                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());
                Sheet obj8 = new Sheet
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart)
                };
                UInt32Value uInt32Value10 = uInt32Value;
                uInt32Value = (uint)uInt32Value10 + 1;
                obj8.SheetId = uInt32Value10;
                obj8.Name = plateProcessData.Name + " Data";
                Sheet sheet = obj8;
                sheets.Append(sheet);
                UInt32Value uInt32Value11 = 1u;
                Row row = new Row();
                UInt32Value uInt32Value12 = uInt32Value11;
                uInt32Value11 = (uint)uInt32Value12 + 1;
                row.RowIndex = uInt32Value12;
                Row row2 = row;
                row2.AppendChild(openXmlCellStyleManager.ConstructCell("BioHanlder BioFoundry Plate Timing Report", "bioFoundry"));
                sheetData.AppendChild(row2);
                Row row3 = new Row();
                UInt32Value uInt32Value13 = uInt32Value11;
                uInt32Value11 = (uint)uInt32Value13 + 1;
                row3.RowIndex = uInt32Value13;
                row2 = row3;
                row2.AppendChild(openXmlCellStyleManager.ConstructCell("Program: " + workcellProcessData.ProgramName, "title"));
                sheetData.AppendChild(row2);
                Row row4 = new Row();
                UInt32Value uInt32Value14 = uInt32Value11;
                uInt32Value11 = (uint)uInt32Value14 + 1;
                row4.RowIndex = uInt32Value14;
                row2 = row4;
                row2.AppendChild(openXmlCellStyleManager.ConstructCell("Workcell process: " + workcellProcessData.Name, "title"));
                sheetData.AppendChild(row2);
                int numberOfPlates = plateProcessData.GetNumberOfPlates();
                Row row5 = new Row();
                UInt32Value uInt32Value15 = uInt32Value11;
                uInt32Value11 = (uint)uInt32Value15 + 1;
                row5.RowIndex = uInt32Value15;
                row2 = row5;
                row2.AppendChild(openXmlCellStyleManager.ConstructCell("Total plates: " + numberOfPlates, "title"));
                sheetData.AppendChild(row2);
                Row row6 = new Row();
                UInt32Value uInt32Value16 = uInt32Value11;
                uInt32Value11 = (uint)uInt32Value16 + 1;
                row6.RowIndex = uInt32Value16;
                row2 = row6;
                row2.AppendChild(openXmlCellStyleManager.ConstructCell("Plate process: " + plateProcessData.Name, "title"));
                sheetData.AppendChild(row2);
                string[] allBarcodes = WorkcellProcessData.PlateSubprocessData.GetAllBarcodes(plateProcessData.SubProcessData[0]);
                string[] firstOrphanedBarcodes2 = WorkcellProcessData.PlateSubprocessData.GetAllOrphanedBarcodes(plateProcessData.SubProcessData[0]);
                string[] array9 = allBarcodes.Where((o) => !firstOrphanedBarcodes2.Contains(o)).ToArray();
                if (numberOfPlates == 0)
                {
                    Row row7 = new Row();
                    UInt32Value uInt32Value17 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value17 + 1;
                    row7.RowIndex = uInt32Value17;
                    row2 = row7;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("There were no plates in this process.", "title"));
                    sheetData.AppendChild(row2);
                }
                else if (array9.Length == 0)
                {
                    Row row8 = new Row();
                    UInt32Value uInt32Value18 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value18 + 1;
                    row8.RowIndex = uInt32Value18;
                    row2 = row8;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("All " + allBarcodes.Length + " barcodes failed to finish processing: " + string.Join(", ", firstOrphanedBarcodes2), "title"));
                    sheetData.AppendChild(row2);
                }
                else
                {
                    if (firstOrphanedBarcodes2.Length != 0)
                    {
                        Row row9 = new Row();
                        UInt32Value uInt32Value19 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value19 + 1;
                        row9.RowIndex = uInt32Value19;
                        row2 = row9;
                        row2.AppendChild(openXmlCellStyleManager.ConstructCell($"A total of {firstOrphanedBarcodes2.Length} barcodes failed to finish processing: " + string.Join(", ", firstOrphanedBarcodes2), "title"));
                        sheetData.AppendChild(row2);
                    }
                    Row row10 = new Row();
                    UInt32Value uInt32Value20 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value20 + 1;
                    row10.RowIndex = uInt32Value20;
                    row2 = row10;
                    TimeSpan timeSpan = plateProcessData.LatestEnd - plateProcessData.EarliestStart;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Total run time: " + Format(timeSpan), "title"));
                    sheetData.AppendChild(row2);
                    Row row11 = new Row();
                    UInt32Value uInt32Value21 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value21 + 1;
                    row11.RowIndex = uInt32Value21;
                    row2 = row11;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Exported: " + workcellProcessData.ExportDate.ToString(dateTimeFormat), "title"));
                    sheetData.AppendChild(row2);
                    uInt32Value11 = (uint)uInt32Value11 + 2;
                    Row row12 = new Row();
                    UInt32Value uInt32Value22 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value22 + 1;
                    row12.RowIndex = uInt32Value22;
                    row2 = row12;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Barcode", "barcode header"));
                    bool flag2 = false;
                    foreach (CellReferenceTracker item3 in list)
                    {
                        row2.AppendChild(openXmlCellStyleManager.ConstructCell(item3.ColumnHeader, (flag2 = item3.EvenShading) ? "even header" : "odd header"));
                    }
                    flag2 = !flag2;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Makespan", flag2 ? "even header" : "odd header"));
                    sheetData.AppendChild(row2);
                    uint num = uInt32Value11;
                    Dictionary<string, Dictionary<string, double>> allExcelBarcodeTiming = plateProcessData.GetAllExcelBarcodeTiming();
                    foreach (KeyValuePair<string, Dictionary<string, double>> item4 in allExcelBarcodeTiming)
                    {
                        uint num2 = uInt32Value11;
                        double num3 = double.MaxValue;
                        CellReferenceTracker cellReferenceTracker4 = null;
                        double num4 = double.MinValue;
                        CellReferenceTracker cellReferenceTracker5 = null;
                        Row row13 = new Row();
                        UInt32Value uInt32Value23 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value23 + 1;
                        row13.RowIndex = uInt32Value23;
                        row2 = row13;
                        row2.AppendChild(openXmlCellStyleManager.ConstructCell(item4.Key, "barcode"));
                        foreach (CellReferenceTracker item5 in list)
                        {
                            if (item4.Value.ContainsKey(item5.ColumnHeader))
                            {
                                item5.HasData = true;
                                if (item5.ColType == CellReferenceTracker.ColTypes.Start || item5.ColType == CellReferenceTracker.ColTypes.End)
                                {
                                    double num5 = item4.Value[item5.ColumnHeader];
                                    row2.AppendChild(openXmlCellStyleManager.ConstructCell(num5, item5.EvenShading ? "even date" : "odd date"));
                                    if (item5.ColType == CellReferenceTracker.ColTypes.Start)
                                    {
                                        if (num3 > num5)
                                        {
                                            num3 = num5;
                                            cellReferenceTracker4 = item5;
                                        }
                                    }
                                    else if (item5.ColType == CellReferenceTracker.ColTypes.End && num4 <= num5)
                                    {
                                        num4 = num5;
                                        cellReferenceTracker5 = item5;
                                    }
                                }
                                else if (item5.ColType == CellReferenceTracker.ColTypes.Duration)
                                {
                                    string formula = item5.EndCellColAlphs + num2 + "-" + item5.StartCellColAlpha + num2;
                                    row2.AppendChild(openXmlCellStyleManager.ConstructCell(item4.Value[item5.ColumnHeader], item5.EvenShading ? "even duration" : "odd duration", formula));
                                }
                                else if (item5.ColType == CellReferenceTracker.ColTypes.Active)
                                {
                                    row2.AppendChild(openXmlCellStyleManager.ConstructCell(item4.Value[item5.ColumnHeader], item5.EvenShading ? "even duration" : "odd duration"));
                                }
                                else if (item5.ColType == CellReferenceTracker.ColTypes.RobotGet || item5.ColType == CellReferenceTracker.ColTypes.RobotPut)
                                {
                                    TimeSpan timeSpan2 = TimeSpan.FromDays(item4.Value[item5.ColumnHeader]);
                                    row2.AppendChild(openXmlCellStyleManager.ConstructIntervalCell(timeSpan2, item5.EvenShading ? "even duration" : "odd duration"));
                                }
                                else
                                {
                                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Error: Unhandled column type" + item5.ColType, item5.EvenShading ? "even" : "odd"));
                                }
                            }
                            else
                            {
                                row2.AppendChild(openXmlCellStyleManager.ConstructCell("", item5.EvenShading ? "even" : "odd"));
                            }
                        }
                        Cell cell = null;
                        if (cellReferenceTracker5 != null && cellReferenceTracker4 != null)
                        {
                            string formula2 = cellReferenceTracker5.ColumnAlpha + num2 + "-" + cellReferenceTracker4.ColumnAlpha + num2;
                            cell = openXmlCellStyleManager.ConstructCell(0.0, flag2 ? "even duration" : "odd duration", formula2);
                        }
                        else
                        {
                            cell = new Cell();
                        }
                        row2.AppendChild(cell);
                        sheetData.AppendChild(row2);
                    }
                    uint num6 = (uint)uInt32Value11 - 1;
                    for (int j = 0; j < 2; j++)
                    {
                        Row row14 = new Row();
                        UInt32Value uInt32Value24 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value24 + 1;
                        row14.RowIndex = uInt32Value24;
                        row2 = row14;
                        row2.AppendChild(openXmlCellStyleManager.ConstructCell("", "barcode"));
                        foreach (CellReferenceTracker item6 in list)
                        {
                            row2.AppendChild(openXmlCellStyleManager.ConstructCell("", item6.EvenShading ? "even" : "odd"));
                        }
                        sheetData.AppendChild(row2);
                    }
                    Dictionary<string, Dictionary<string, double>> allExcelSummaryStats = plateProcessData.GetAllExcelSummaryStats();
                    string[] array10 = array;
                    foreach (string text2 in array10)
                    {
                        string cellStyleName = text2 == "Statistics" ? "barcode header" : "barcode";
                        Row row15 = new Row();
                        UInt32Value uInt32Value25 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value25 + 1;
                        row15.RowIndex = uInt32Value25;
                        row2 = row15;
                        row2.AppendChild(openXmlCellStyleManager.ConstructCell(text2, cellStyleName));
                        foreach (CellReferenceTracker item7 in list)
                        {
                            Cell newChild = null;
                            if (text2 == "Statistics")
                            {
                                string value = null;
                                foreach (KeyValuePair<string, string> item8 in dictionary)
                                {
                                    if (item7.ColumnHeader.EndsWith(item8.Key))
                                    {
                                        value = item8.Value;
                                        break;
                                    }
                                }
                                newChild = openXmlCellStyleManager.ConstructCell(value, item7.EvenShading ? "even header" : "odd header");
                            }
                            else
                            {
                                Dictionary<string, double> dictionary4 = allExcelSummaryStats[text2];
                                if (!item7.HasData)
                                {
                                    newChild = openXmlCellStyleManager.ConstructCell("", item7.EvenShading ? "even" : "odd");
                                }
                                else if (item7.ColumnHeader.EndsWith("_Start") || item7.ColumnHeader.EndsWith("_End"))
                                {
                                    double num7 = dictionary4[item7.ColumnHeader];
                                    newChild = num7 == -1.0 ? openXmlCellStyleManager.ConstructCell("na", item7.EvenShading ? "even" : "odd") : openXmlCellStyleManager.ConstructCell(num7, item7.EvenShading ? "even duration" : "odd duration");
                                }
                                else if (item7.ColumnHeader.EndsWith("_Active") || item7.ColumnHeader.EndsWith("_Duration"))
                                {
                                    string formula3 = dictionary2[text2] + "(" + item7.ColumnAlpha + num + ":" + item7.ColumnAlpha + num6 + ")";
                                    newChild = openXmlCellStyleManager.ConstructCell(0.0, item7.EvenShading ? "even duration" : "odd duration", formula3);
                                }
                                else if (item7.ColumnHeader.EndsWith("_RobotGet") || item7.ColumnHeader.EndsWith("_RobotPut"))
                                {
                                    string formula4 = dictionary2[text2] + "(" + item7.ColumnAlpha + num + ":" + item7.ColumnAlpha + num6 + ")";
                                    newChild = openXmlCellStyleManager.ConstructCell(0.0, item7.EvenShading ? "even duration" : "odd duration", formula4);
                                }
                                else
                                {
                                    openXmlCellStyleManager.ConstructCell("Unknown column header.", item7.EvenShading ? "even" : "odd");
                                }
                            }
                            row2.AppendChild(newChild);
                        }
                        if (text2 == "Statistics")
                        {
                            row2.AppendChild(openXmlCellStyleManager.ConstructCell("Makespan", flag2 ? "even header" : "odd header"));
                        }
                        else
                        {
                            string formula5 = dictionary2[text2] + "(" + cellReferenceTracker3.ColumnAlpha + num + ":" + cellReferenceTracker3.ColumnAlpha + num6 + ")";
                            row2.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, flag2 ? "even duration" : "odd duration", formula5));
                        }
                        sheetData.AppendChild(row2);
                    }
                    uInt32Value11 = (uint)uInt32Value11 + 2;
                    Row row16 = new Row();
                    UInt32Value uInt32Value26 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value26 + 1;
                    row16.RowIndex = uInt32Value26;
                    row2 = row16;
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Summary", "barcode header"));
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Minimum", "barcode header"));
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Maximum", "barcode header"));
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Average", "barcode header"));
                    row2.AppendChild(openXmlCellStyleManager.ConstructCell("Median", "barcode header"));
                    sheetData.AppendChild(row2);
                    if (allExcelBarcodeTiming.Keys.Count > 1 && plateProcessData.StartingIntervalSummaryStats.Average != -1.0 && plateProcessData.EndingIntervalSummaryStats.Average != -1.0)
                    {
                        Row row17 = new Row();
                        UInt32Value uInt32Value27 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value27 + 1;
                        row17.RowIndex = uInt32Value27;
                        sheetData.AppendChild(AddSummaryRow(openXmlCellStyleManager, row17, "Starting interval", plateProcessData.StartingIntervalSummaryStats, "barcode", "summary duration"));
                        Row row18 = new Row();
                        UInt32Value uInt32Value28 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value28 + 1;
                        row18.RowIndex = uInt32Value28;
                        sheetData.AppendChild(AddSummaryRow(openXmlCellStyleManager, row18, "Ending interval", plateProcessData.EndingIntervalSummaryStats, "barcode", "summary duration"));
                    }
                    else
                    {
                        Row row19 = new Row();
                        UInt32Value uInt32Value29 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value29 + 1;
                        row19.RowIndex = uInt32Value29;
                        sheetData.AppendChild(AddNASummaryRow(openXmlCellStyleManager, row19, "Starting interval", "barcode"));
                        Row row20 = new Row();
                        UInt32Value uInt32Value30 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value30 + 1;
                        row20.RowIndex = uInt32Value30;
                        sheetData.AppendChild(AddNASummaryRow(openXmlCellStyleManager, row20, "Ending interval", "barcode"));
                    }
                    Row row21 = new Row();
                    UInt32Value uInt32Value31 = uInt32Value11;
                    uInt32Value11 = (uint)uInt32Value31 + 1;
                    row21.RowIndex = uInt32Value31;
                    sheetData.AppendChild(AddSummaryRow(openXmlCellStyleManager, row21, "Time per plate", plateProcessData.PlateTimeSummaryStats, "barcode", "summary duration"));
                    WorkcellProcessData.SummaryStats[] incubationSummaryStats = plateProcessData.IncubationSummaryStats;
                    foreach (WorkcellProcessData.SummaryStats summaryStats in incubationSummaryStats)
                    {
                        Row row22 = new Row();
                        UInt32Value uInt32Value32 = uInt32Value11;
                        uInt32Value11 = (uint)uInt32Value32 + 1;
                        row22.RowIndex = uInt32Value32;
                        sheetData.AppendChild(AddSummaryRow(openXmlCellStyleManager, row22, summaryStats.SourceName, summaryStats, "barcode", "summary duration"));
                    }
                }
                worksheetPart.Worksheet.Save();
            }
            WorkcellProcessData.PlateProcessData[] array11 = workcellProcessData.ExportPlateProcesses.Where((p) => p.GetNumberOfPlates() != 0).ToArray();
            List<GraphSeriesData> list2 = new List<GraphSeriesData>();
            exportPlateProcesses = array11;
            foreach (WorkcellProcessData.PlateProcessData plateProcessData2 in exportPlateProcesses)
            {
                string[] allBarcodes2 = WorkcellProcessData.PlateSubprocessData.GetAllBarcodes(plateProcessData2.SubProcessData[0]);
                string[] firstOrphanedBarcodes = WorkcellProcessData.PlateSubprocessData.GetAllOrphanedBarcodes(plateProcessData2.SubProcessData[0]);
                if (allBarcodes2.Where((o) => !firstOrphanedBarcodes.Contains(o)).Count() == 0 || plateProcessData2.GetNumberOfPlates() == 0)
                {
                    continue;
                }
                DoubleValue width3 = 8.0;
                DoubleValue width4 = 17.0;
                WorksheetPart worksheetPart2 = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart2.Worksheet = new Worksheet();
                Columns columns2 = new Columns();
                UInt32Value uInt32Value33 = 1u;
                List<GraphSeriesData> list3 = new List<GraphSeriesData>();
                foreach (KeyValuePair<string, DoubleValue> item9 in dictionary3)
                {
                    OpenXmlElement[] array12 = new OpenXmlElement[1];
                    Column obj9 = new Column
                    {
                        Min = uInt32Value33
                    };
                    UInt32Value uInt32Value34 = uInt32Value33;
                    uInt32Value33 = (uint)uInt32Value34 + 1;
                    obj9.Max = uInt32Value34;
                    obj9.Width = item9.Value;
                    obj9.CustomWidth = true;
                    array12[0] = obj9;
                    columns2.Append(array12);
                }
                List<CellReferenceTracker> list4 = new List<CellReferenceTracker>();
                foreach (List<WorkcellProcessData.PlateSubprocessData> subProcessDatum2 in plateProcessData2.SubProcessData)
                {
                    foreach (WorkcellProcessData.PlateSubprocessData item10 in (IEnumerable<WorkcellProcessData.PlateSubprocessData>)subProcessDatum2)
                    {
                        CellReferenceTracker cellReferenceTracker6;
                        list4.Add(cellReferenceTracker6 = new CellReferenceTracker(item10.StartColumnHeader, uInt32Value33, CellReferenceTracker.ColTypes.Start));
                        OpenXmlElement[] array13 = new OpenXmlElement[1];
                        Column obj10 = new Column
                        {
                            Min = uInt32Value33
                        };
                        UInt32Value uInt32Value35 = uInt32Value33;
                        uInt32Value33 = (uint)uInt32Value35 + 1;
                        obj10.Max = uInt32Value35;
                        obj10.Width = width4;
                        obj10.CustomWidth = true;
                        array13[0] = obj10;
                        columns2.Append(array13);
                        CellReferenceTracker cellReferenceTracker7;
                        list4.Add(cellReferenceTracker7 = new CellReferenceTracker(item10.EndColumnHeader, uInt32Value33, CellReferenceTracker.ColTypes.End));
                        OpenXmlElement[] array14 = new OpenXmlElement[1];
                        Column obj11 = new Column
                        {
                            Min = uInt32Value33
                        };
                        UInt32Value uInt32Value36 = uInt32Value33;
                        uInt32Value33 = (uint)uInt32Value36 + 1;
                        obj11.Max = uInt32Value36;
                        obj11.Width = width4;
                        obj11.CustomWidth = true;
                        array14[0] = obj11;
                        columns2.Append(array14);
                        if (item10.NameRoot.Contains("Incubate"))
                        {
                            list4.Add(new CellReferenceTracker(item10.DurationColumnHeader, uInt32Value33, cellReferenceTracker6.ColumnAlpha, cellReferenceTracker7.ColumnAlpha, CellReferenceTracker.ColTypes.Duration));
                            OpenXmlElement[] array15 = new OpenXmlElement[1];
                            Column obj12 = new Column
                            {
                                Min = uInt32Value33
                            };
                            UInt32Value uInt32Value37 = uInt32Value33;
                            uInt32Value33 = (uint)uInt32Value37 + 1;
                            obj12.Max = uInt32Value37;
                            obj12.Width = width3;
                            obj12.CustomWidth = true;
                            array15[0] = obj12;
                            columns2.Append(array15);
                        }
                    }
                }
                CellReferenceTracker cellReferenceTracker8 = new CellReferenceTracker("Duration", uInt32Value33, CellReferenceTracker.ColTypes.Start);
                OpenXmlElement[] array16 = new OpenXmlElement[1];
                Column obj13 = new Column
                {
                    Min = uInt32Value33
                };
                UInt32Value uInt32Value38 = uInt32Value33;
                uInt32Value33 = (uint)uInt32Value38 + 1;
                obj13.Max = uInt32Value38;
                obj13.Width = width3;
                obj13.CustomWidth = true;
                array16[0] = obj13;
                columns2.Append(array16);
                OpenXmlElement[] array17 = new OpenXmlElement[1];
                Column obj14 = new Column
                {
                    Min = uInt32Value33
                };
                UInt32Value uInt32Value39 = uInt32Value33;
                uInt32Value33 = (uint)uInt32Value39 + 1;
                obj14.Max = uInt32Value39;
                obj14.Width = 10.0;
                array17[0] = obj14;
                columns2.Append(array17);
                CellReferenceTracker cellReferenceTracker9 = new CellReferenceTracker("All Start Times", uInt32Value33, CellReferenceTracker.ColTypes.Undefined);
                OpenXmlElement[] array18 = new OpenXmlElement[1];
                Column obj15 = new Column
                {
                    Min = uInt32Value33
                };
                UInt32Value uInt32Value40 = uInt32Value33;
                uInt32Value33 = (uint)uInt32Value40 + 1;
                obj15.Max = uInt32Value40;
                obj15.Width = 1.0;
                array18[0] = obj15;
                columns2.Append(array18);
                CellReferenceTracker cellReferenceTracker10 = new CellReferenceTracker("All End Times", uInt32Value33, CellReferenceTracker.ColTypes.Undefined);
                OpenXmlElement[] array19 = new OpenXmlElement[1];
                Column obj16 = new Column
                {
                    Min = uInt32Value33
                };
                UInt32Value uInt32Value41 = uInt32Value33;
                uInt32Value33 = (uint)uInt32Value41 + 1;
                obj16.Max = uInt32Value41;
                obj16.Width = 1.0;
                array19[0] = obj16;
                columns2.Append(array19);
                worksheetPart2.Worksheet.AppendChild(columns2);
                SheetData sheetData2 = worksheetPart2.Worksheet.AppendChild(new SheetData());
                Sheet obj17 = new Sheet
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart2)
                };
                UInt32Value uInt32Value42 = uInt32Value;
                uInt32Value = (uint)uInt32Value42 + 1;
                obj17.SheetId = uInt32Value42;
                obj17.Name = plateProcessData2.Name + " Summary";
                Sheet sheet2 = obj17;
                sheets.Append(sheet2);
                UInt32Value uInt32Value43 = 1u;
                Row row23 = new Row();
                UInt32Value uInt32Value44 = uInt32Value43;
                uInt32Value43 = (uint)uInt32Value44 + 1;
                row23.RowIndex = uInt32Value44;
                Row row24 = row23;
                foreach (KeyValuePair<string, DoubleValue> item11 in dictionary3)
                {
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(item11.Key, item11.Key == "Barcode" ? "barcode header" : "odd header"));
                }
                foreach (CellReferenceTracker item12 in list4)
                {
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(item12.ColumnHeader, "odd header"));
                }
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("Duration", "summary duration header green"));
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("", "odd header"));
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("All Start Times", "odd header"));
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("All End Times", "odd header"));
                sheetData2.AppendChild(row24);
                _ = DateTime.MaxValue;
                _ = DateTime.MinValue;
                uint num8 = 2u;
                Dictionary<string, Dictionary<string, double>> allExcelBarcodeTiming2 = plateProcessData2.GetAllExcelBarcodeTiming();
                new Dictionary<string, double>();
                double num9 = double.MaxValue;
                double num10 = double.MinValue;
                foreach (KeyValuePair<string, Dictionary<string, double>> item13 in allExcelBarcodeTiming2)
                {
                    string barcode = item13.Key;
                    double num11 = double.MaxValue;
                    CellReferenceTracker cellReferenceTracker11 = null;
                    double num12 = double.MinValue;
                    CellReferenceTracker cellReferenceTracker12 = null;
                    num8 = uInt32Value43;
                    WorkcellProcessData.PlateStatusFlags plateStatusFlags = workcellProcessData.StatusFlags.FirstOrDefault((b) => b.Barcode == barcode);
                    Row row25 = new Row();
                    UInt32Value uInt32Value45 = uInt32Value43;
                    uInt32Value43 = (uint)uInt32Value45 + 1;
                    row25.RowIndex = uInt32Value45;
                    row24 = row25;
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(barcode, "odd"));
                    foreach (string key in dictionary3.Keys)
                    {
                        if (key == "Barcode")
                        {
                            continue;
                        }
                        string text3 = null;
                        if (plateStatusFlags != null)
                        {
                            switch (key)
                            {
                                case "Canceled":
                                    text3 = plateStatusFlags.Canceled.ToString();
                                    break;
                                case "Labware_Type":
                                    text3 = plateStatusFlags.LabwareType.ToString();
                                    break;
                                case "Data":
                                    text3 = plateStatusFlags.Data.ToString();
                                    break;
                                case "Complete":
                                    text3 = plateStatusFlags.Complete.ToString();
                                    break;
                            }
                        }
                        if (text3 != null)
                        {
                            row24.AppendChild(openXmlCellStyleManager.ConstructCell(text3, "odd"));
                        }
                        else
                        {
                            row24.AppendChild(openXmlCellStyleManager.ConstructCell(key, "placeholder"));
                        }
                    }
                    foreach (CellReferenceTracker item14 in list4)
                    {
                        if (item13.Value.ContainsKey(item14.ColumnHeader))
                        {
                            item14.HasData = true;
                            if (item14.ColType == CellReferenceTracker.ColTypes.Start || item14.ColType == CellReferenceTracker.ColTypes.End)
                            {
                                double num13 = item13.Value[item14.ColumnHeader];
                                row24.AppendChild(openXmlCellStyleManager.ConstructCell(num13, item14.EvenShading ? "even date" : "odd date"));
                                if (item14.ColType == CellReferenceTracker.ColTypes.Start)
                                {
                                    if (num11 > num13)
                                    {
                                        num11 = num13;
                                        cellReferenceTracker11 = item14;
                                        if (num9 > num11)
                                        {
                                            num9 = num11;
                                        }
                                    }
                                }
                                else if (item14.ColType == CellReferenceTracker.ColTypes.End && num12 <= num13)
                                {
                                    num12 = num13;
                                    cellReferenceTracker12 = item14;
                                    if (num10 > num12)
                                    {
                                        num10 = num12;
                                    }
                                }
                            }
                            else if (item14.ColType == CellReferenceTracker.ColTypes.Duration)
                            {
                                string formula6 = item14.EndCellColAlphs + num8 + "-" + item14.StartCellColAlpha + num8;
                                row24.AppendChild(openXmlCellStyleManager.ConstructCell(item13.Value[item14.ColumnHeader], "summary duration green", formula6));
                            }
                        }
                        else
                        {
                            row24.AppendChild(openXmlCellStyleManager.ConstructCell("", "odd"));
                        }
                    }
                    Cell cell2 = null;
                    if (cellReferenceTracker12 != null && cellReferenceTracker11 != null)
                    {
                        string formula7 = cellReferenceTracker12.ColumnAlpha + num8 + "-" + cellReferenceTracker11.ColumnAlpha + num8;
                        cell2 = openXmlCellStyleManager.ConstructCell(0.0, "summary duration green", formula7);
                        GraphSeriesData item = new GraphSeriesData
                        {
                            Barcode = barcode,
                            StartTime = num11,
                            Duration = num12 - num11
                        };
                        list3.Add(item);
                        list2.Add(item);
                    }
                    else
                    {
                        cell2 = new Cell();
                    }
                    row24.AppendChild(cell2);
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell("", "odd"));
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, "odd date", cellReferenceTracker11.ColumnAlpha + num8));
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, "odd date", cellReferenceTracker12.ColumnAlpha + num8));
                    sheetData2.AppendChild(row24);
                }
                worksheetPart2.Worksheet.Save();
                Row row26 = new Row();
                UInt32Value uInt32Value46 = uInt32Value43;
                uInt32Value43 = (uint)uInt32Value46 + 1;
                row26.RowIndex = uInt32Value46;
                row24 = row26;
                foreach (KeyValuePair<string, DoubleValue> item15 in dictionary3)
                {
                    _ = item15;
                    row24.AppendChild(new Cell());
                }
                foreach (CellReferenceTracker item16 in list4)
                {
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell("", item16.ColType == CellReferenceTracker.ColTypes.Duration ? "blank green" : "odd"));
                }
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("", "blank green"));
                sheetData2.AppendChild(row24);
                foreach (KeyValuePair<string, string> item17 in new Dictionary<string, string>
                {
                    { "Min.", "MIN({0})" },
                    { "Median", "MEDIAN({0})" },
                    { "Max", "MAX({0})" },
                    { "CV (%)", "STDEVP({0})/AVERAGE({0})*100" }
                })
                {
                    Row row27 = new Row();
                    UInt32Value uInt32Value47 = uInt32Value43;
                    uInt32Value43 = (uint)uInt32Value47 + 1;
                    row27.RowIndex = uInt32Value47;
                    row24 = row27;
                    foreach (KeyValuePair<string, DoubleValue> item18 in dictionary3)
                    {
                        _ = item18;
                        row24.AppendChild(new Cell());
                    }
                    for (int l = 0; l < list4.Count; l++)
                    {
                        bool flag3 = false;
                        if (list4[l].ColType != CellReferenceTracker.ColTypes.Duration && l == list4.Count - 1)
                        {
                            flag3 = true;
                        }
                        else if (list4[l].ColType == CellReferenceTracker.ColTypes.Duration)
                        {
                            string formula8 = string.Format(item17.Value, list4[l].ColumnAlpha + "2:" + list4[l].ColumnAlpha + num8);
                            row24.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, item17.Value == "STDEVP({0})/AVERAGE({0})*100" ? "summary stats green" : "summary duration green", formula8));
                        }
                        else if (list4[l].ColType == CellReferenceTracker.ColTypes.End && l < list4.Count - 1 && list4[l + 1].ColType == CellReferenceTracker.ColTypes.Duration)
                        {
                            flag3 = true;
                        }
                        else
                        {
                            row24.AppendChild(new Cell());
                        }
                        if (flag3)
                        {
                            row24.AppendChild(openXmlCellStyleManager.ConstructCell(item17.Key, "odd"));
                        }
                    }
                    string formula9 = string.Format(item17.Value, cellReferenceTracker8.ColumnAlpha + "2:" + cellReferenceTracker8.ColumnAlpha + num8);
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, item17.Value.StartsWith("STDEV") ? "summary stats green" : "summary duration green", formula9));
                    sheetData2.AppendChild(row24);
                }
                Row row28 = new Row();
                UInt32Value uInt32Value48 = uInt32Value43;
                uInt32Value43 = (uint)uInt32Value48 + 1;
                row28.RowIndex = uInt32Value48;
                row24 = row28;
                foreach (KeyValuePair<string, DoubleValue> item19 in dictionary3)
                {
                    _ = item19;
                    row24.AppendChild(new Cell());
                }
                foreach (CellReferenceTracker item20 in list4)
                {
                    _ = item20;
                    row24.AppendChild(new Cell());
                }
                row24.AppendChild(openXmlCellStyleManager.ConstructCell("", "blank green"));
                sheetData2.AppendChild(row24);
                Row row29 = new Row();
                UInt32Value uInt32Value49 = uInt32Value43;
                uInt32Value43 = (uint)uInt32Value49 + 1;
                row29.RowIndex = uInt32Value49;
                row24 = row29;
                foreach (KeyValuePair<string, DoubleValue> item21 in dictionary3)
                {
                    _ = item21;
                    row24.AppendChild(new Cell());
                }
                int num14 = 0;
                foreach (CellReferenceTracker item22 in list4)
                {
                    _ = item22;
                    num14++;
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(num14 == list4.Count ? "Total" : "", "odd"));
                }
                CellReferenceTracker cellReferenceTracker13 = list4.LastOrDefault((t) => t.ColType == CellReferenceTracker.ColTypes.End);
                CellReferenceTracker cellReferenceTracker14 = list4.FirstOrDefault((t) => t.ColType == CellReferenceTracker.ColTypes.Start);
                if (cellReferenceTracker13 != null && cellReferenceTracker14 != null)
                {
                    string formula10 = cellReferenceTracker10.ColumnAlpha + num8 + "-" + cellReferenceTracker9.ColumnAlpha + "2";
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell(0.0, "summary duration green", formula10));
                }
                else
                {
                    row24.AppendChild(openXmlCellStyleManager.ConstructCell("No makespan data", "odd"));
                }
                sheetData2.AppendChild(row24);
                uint num15 = 2u;
                string labelsFormula = string.Concat("'", sheet2.Name, "'!$A", num15.ToString(), ":$A$", num8.ToString());
                string startFormula = string.Concat("'", sheet2.Name, "'!$", cellReferenceTracker9.ColumnAlpha, "$2:$", cellReferenceTracker9.ColumnAlpha, "$", num8.ToString());
                string durationFormula = string.Concat("'", sheet2.Name, "'!$", cellReferenceTracker8.ColumnAlpha, "$2:$", cellReferenceTracker8.ColumnAlpha, "$", num8.ToString());
                DrawingsPart part = worksheetPart2.AddNewPart<DrawingsPart>();
                TimingChart.CreateDrawingsPart(part, labelsFormula, startFormula, durationFormula, list3, 2u, (uint)(list3.Count + 10));
                worksheetPart2.Worksheet.Append(new Drawing
                {
                    Id = worksheetPart2.GetIdOfPart(part)
                });
                worksheetPart2.Worksheet.Save();
            }
            Dictionary<string, DoubleValue> dictionary5 = new Dictionary<string, DoubleValue>
            {
                { "Barcode", 13.0 },
                { "Start Time", 15.0 },
                { "Duration", 15.0 }
            };
            list2.Sort((x, y) => x.StartTime.CompareTo(y.StartTime));
            if (list2.Count != 0)
            {
                List<CellReferenceTracker> list5 = new List<CellReferenceTracker>();
                WorksheetPart worksheetPart3 = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart3.Worksheet = new Worksheet();
                Columns columns3 = new Columns();
                UInt32Value uInt32Value50 = 1u;
                foreach (KeyValuePair<string, DoubleValue> item23 in dictionary5)
                {
                    list5.Add(new CellReferenceTracker(item23.Key, uInt32Value50, CellReferenceTracker.ColTypes.Start));
                    OpenXmlElement[] array20 = new OpenXmlElement[1];
                    Column obj18 = new Column
                    {
                        Min = uInt32Value50
                    };
                    UInt32Value uInt32Value51 = uInt32Value50;
                    uInt32Value50 = (uint)uInt32Value51 + 1;
                    obj18.Max = uInt32Value51;
                    obj18.Width = item23.Value;
                    obj18.CustomWidth = true;
                    array20[0] = obj18;
                    columns3.Append(array20);
                }
                worksheetPart3.Worksheet.AppendChild(columns3);
                SheetData sheetData3 = worksheetPart3.Worksheet.AppendChild(new SheetData());
                Sheet obj19 = new Sheet
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart3)
                };
                UInt32Value uInt32Value52 = uInt32Value;
                uInt32Value = (uint)uInt32Value52 + 1;
                obj19.SheetId = uInt32Value52;
                obj19.Name = "All Plates Summary";
                Sheet sheet3 = obj19;
                sheets.Append(sheet3);
                UInt32Value uInt32Value53 = 1u;
                Row row30 = new Row();
                UInt32Value uInt32Value54 = uInt32Value53;
                uInt32Value53 = (uint)uInt32Value54 + 1;
                row30.RowIndex = uInt32Value54;
                Row row31 = row30;
                foreach (KeyValuePair<string, DoubleValue> item24 in dictionary5)
                {
                    row31.AppendChild(openXmlCellStyleManager.ConstructCell(item24.Key, item24.Key == "Barcode" ? "barcode header" : "odd header"));
                }
                sheetData3.AppendChild(row31);
                foreach (GraphSeriesData item25 in list2)
                {
                    Row row32 = new Row();
                    UInt32Value uInt32Value55 = uInt32Value53;
                    uInt32Value53 = (uint)uInt32Value55 + 1;
                    row32.RowIndex = uInt32Value55;
                    row31 = row32;
                    row31.AppendChild(openXmlCellStyleManager.ConstructCell(item25.Barcode, "barcode"));
                    row31.AppendChild(openXmlCellStyleManager.ConstructCell(item25.StartTime, "even date"));
                    row31.AppendChild(openXmlCellStyleManager.ConstructCell(item25.Duration, "summary duration green"));
                    sheetData3.AppendChild(row31);
                }
                uint num16 = (uint)(list2.Count + 2);
                string labelsFormula2 = string.Concat("'", sheet3.Name, "'!$A2:$A$", num16.ToString());
                string startFormula2 = string.Concat("'", sheet3.Name, "'!$B$2:$B$", num16.ToString());
                string durationFormula2 = string.Concat("'", sheet3.Name, "'!$C$2:$C$", num16.ToString());
                DrawingsPart part2 = worksheetPart3.AddNewPart<DrawingsPart>();
                TimingChart.CreateDrawingsPart(part2, labelsFormula2, startFormula2, durationFormula2, list2, 5u, 2u);
                worksheetPart3.Worksheet.Append(new Drawing
                {
                    Id = worksheetPart3.GetIdOfPart(part2)
                });
                worksheetPart3.Worksheet.Save();
            }
            workbookPart.Workbook.Save();
            spreadsheetDocument.Close();
        }

        private static Row AddSummaryRow(OpenXmlCellStyleManager cellStyleManager, Row currentRow, string rowTitle, WorkcellProcessData.SummaryStats stats, string labelCellStyle, string numericCellStyle)
        {
            currentRow.AppendChild(cellStyleManager.ConstructCell(rowTitle, labelCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell(stats.Minimum / 86400.0, numericCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell(stats.Maximum / 86400.0, numericCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell(stats.Average / 86400.0, numericCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell(stats.Median / 86400.0, numericCellStyle));
            return currentRow;
        }

        private static Row AddNASummaryRow(OpenXmlCellStyleManager cellStyleManager, Row currentRow, string rowTitle, string labelCellStyle)
        {
            currentRow.AppendChild(cellStyleManager.ConstructCell(rowTitle, labelCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell("na", labelCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell("na", labelCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell("na", labelCellStyle));
            currentRow.AppendChild(cellStyleManager.ConstructCell("na", labelCellStyle));
            return currentRow;
        }

        private static Dictionary<string, string> FormatDurationSummaryStats(List<double> durations)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            double mean = durations.Average();
            TimeSpan timeSpan = TimeSpan.FromSeconds(durations.Max());
            TimeSpan timeSpan2 = TimeSpan.FromSeconds(durations.Min());
            TimeSpan timeSpan3 = TimeSpan.FromSeconds(WorkcellProcessData.PlateProcessData.ComputeMedian(durations));
            double num = Math.Sqrt(durations.Average((v) => Math.Pow(v - mean, 2.0))) / mean * 100.0;
            dictionary.Add("Min.", Format(timeSpan2));
            dictionary.Add("Median", Format(timeSpan3));
            dictionary.Add("Max", Format(timeSpan));
            dictionary.Add("CV (%)", num.ToString("F2"));
            return dictionary;
        }

        public static WorkcellProcessData Import(string filename)
        {
            string text = null;
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(filename, isEditable: false))
            {
                CustomFilePropertiesPart customFilePropertiesPart = spreadsheetDocument.CustomFilePropertiesPart;
                if (customFilePropertiesPart != null)
                {
                    DocumentFormat.OpenXml.CustomProperties.Properties properties = customFilePropertiesPart.Properties;
                    if (properties != null)
                    {
                        foreach (CustomDocumentProperty item in properties)
                        {
                            if ((int)item.PropertyId == 2)
                            {
                                text = item.InnerText;
                                break;
                            }
                        }
                    }
                }
            }
            if (text != null)
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(WorkcellProcessData));
                object obj;
                using (TextReader textReader = new StringReader(text))
                {
                    obj = xmlSerializer.Deserialize(textReader);
                }
                return (WorkcellProcessData)obj;
            }
            return null;
        }
    }
}
