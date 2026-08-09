using NPOI.SS.Format;
using NPOI.SS.UserModel;
using NPOI.XSSF.Streaming.Values;
using NPOI.XWPF.UserModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Text;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using DocumentFormat.OpenXml.Spreadsheet;
using CellFormat = DocumentFormat.OpenXml.Spreadsheet.CellFormat;
using Border = DocumentFormat.OpenXml.Spreadsheet.Border;
using DocumentFormat.OpenXml;
using Fonts = DocumentFormat.OpenXml.Spreadsheet.Fonts;
using Borders = DocumentFormat.OpenXml.Spreadsheet.Borders;
using StringValue = DocumentFormat.OpenXml.StringValue;
using Italic = DocumentFormat.OpenXml.Spreadsheet.Italic;
using Bold = DocumentFormat.OpenXml.Spreadsheet.Bold;
using CellValue = DocumentFormat.OpenXml.Spreadsheet.CellValue;
using BooleanValue = DocumentFormat.OpenXml.BooleanValue;

namespace BioFoundry.ApplicationManager.Managers
{
    public class OpenXmlCellStyleManager
    {
        internal class ColorEntityConfig
        {
            private KnownColor _defaultColor;

            private string _colorName;

            public KnownColor Color
            {
                get
                {
                    if (_colorName == null)
                    {
                        _colorName = _defaultColor.ToString();
                    }
                    KnownColor result = _defaultColor;
                    Enum.TryParse<KnownColor>(_colorName, out result);
                    return result;
                }
                set
                {
                    _colorName = value.ToString();
                }
            }

            public string ColorName
            {
                get
                {
                    if (_colorName == null)
                    {
                        _colorName = _defaultColor.ToString();
                    }
                    return _colorName;
                }
                set
                {
                    KnownColor result = _defaultColor;
                    _colorName = (Enum.TryParse<KnownColor>(value, out result) ? result.ToString() : _defaultColor.ToString());
                }
            }

            public ColorEntityConfig(KnownColor defaultColor)
            {
                _defaultColor = defaultColor;
            }
        }

        public class FontConfig
        {
            public const string DEFAULT_FONT_NAME = "Calibri";

            private ColorEntityConfig _fontColor = new ColorEntityConfig(KnownColor.Black);

            public string FontName { get; set; }

            public bool Italics { get; set; }

            public bool Bold { get; set; }

            public int FontSz { get; set; }

            public KnownColor FontColor
            {
                get
                {
                    return _fontColor.Color;
                }
                set
                {
                    _fontColor.Color = value;
                }
            }

            public string FontColorName
            {
                get
                {
                    return _fontColor.ColorName;
                }
                set
                {
                    _fontColor.ColorName = value;
                }
            }

            protected FontConfig()
            {
                FontName = "Calibri";
                FontSz = 11;
                Italics = false;
                Bold = false;
            }

            public bool Equals(FontConfig compare)
            {
                if (compare != null && FontName == compare.FontName && FontSz == compare.FontSz && FontColorName == compare.FontColorName && Italics == compare.Italics)
                {
                    return Bold == compare.Bold;
                }
                return false;
            }
        }

        public class BorderConfig
        {
            private ColorEntityConfig _borderColor = new ColorEntityConfig(KnownColor.Black);

            public BorderStyleValues LeftBorderStyle { get; set; }

            public BorderStyleValues RightBorderStyle { get; set; }

            public BorderStyleValues TopBorderStyle { get; set; }

            public BorderStyleValues BottomBorderStyle { get; set; }

            public KnownColor BorderColor
            {
                get
                {
                    return _borderColor.Color;
                }
                set
                {
                    _borderColor.Color = value;
                }
            }

            public string BorderColorName
            {
                get
                {
                    return _borderColor.ColorName;
                }
                set
                {
                    _borderColor.ColorName = value;
                }
            }

            public bool Ignore
            {
                get
                {
                    if (LeftBorderStyle == BorderStyleValues.None && RightBorderStyle == BorderStyleValues.None && TopBorderStyle == BorderStyleValues.None)
                    {
                        return BottomBorderStyle == BorderStyleValues.None;
                    }
                    return false;
                }
            }

            public BorderConfig()
            {
                LeftBorderStyle = BorderStyleValues.None;
                RightBorderStyle = BorderStyleValues.None;
                TopBorderStyle = BorderStyleValues.None;
                BottomBorderStyle = BorderStyleValues.None;
            }

            public BorderConfig(BorderConfig copy)
            {
                BorderColorName = copy.BorderColorName;
                LeftBorderStyle = copy.LeftBorderStyle;
                RightBorderStyle = copy.RightBorderStyle;
                TopBorderStyle = copy.TopBorderStyle;
                BottomBorderStyle = copy.BottomBorderStyle;
            }

            public bool Equals(BorderConfig compare)
            {
                if (compare != null && LeftBorderStyle == compare.LeftBorderStyle && RightBorderStyle == compare.RightBorderStyle && TopBorderStyle == compare.TopBorderStyle && BottomBorderStyle == compare.BottomBorderStyle)
                {
                    return BorderColor == compare.BorderColor;
                }
                return false;
            }
        }

        public class FillConfig
        {
            private ColorEntityConfig _fillColor = new ColorEntityConfig(KnownColor.Transparent);

            public PatternValues FillPattern { get; set; }

            public KnownColor FillColor
            {
                get
                {
                    return _fillColor.Color;
                }
                set
                {
                    _fillColor.Color = value;
                }
            }

            public string FillColorName
            {
                get
                {
                    return _fillColor.ColorName;
                }
                set
                {
                    _fillColor.ColorName = value;
                }
            }
        }

        public class CellStyleConfig : FontConfig
        {
            public enum FormatOptions
            {
                Text = 0,
                NumericF2 = 164,
                NumericF3 = 165,
                StdDateTime = 22,
                Timespan = 46,
                CustomDateTime = 166
            }

            public BorderConfig BorderConfig { get; private set; }

            public FillConfig FillConfig { get; private set; }

            public PatternValues FillPattern
            {
                get
                {
                    return FillConfig.FillPattern;
                }
                set
                {
                    FillConfig.FillPattern = value;
                }
            }

            public KnownColor FillColor
            {
                get
                {
                    return FillConfig.FillColor;
                }
                set
                {
                    FillConfig.FillColor = value;
                }
            }

            public string FillColorName
            {
                get
                {
                    return FillConfig.FillColorName;
                }
                set
                {
                    FillConfig.FillColorName = value;
                }
            }

            public BorderStyleValues LeftBorderStyle
            {
                get
                {
                    return BorderConfig.LeftBorderStyle;
                }
                set
                {
                    BorderConfig.LeftBorderStyle = value;
                }
            }

            public BorderStyleValues RightBorderStyle
            {
                get
                {
                    return BorderConfig.RightBorderStyle;
                }
                set
                {
                    BorderConfig.RightBorderStyle = value;
                }
            }

            public BorderStyleValues TopBorderStyle
            {
                get
                {
                    return BorderConfig.TopBorderStyle;
                }
                set
                {
                    BorderConfig.TopBorderStyle = value;
                }
            }

            public BorderStyleValues BottomBorderStyle
            {
                get
                {
                    return BorderConfig.BottomBorderStyle;
                }
                set
                {
                    BorderConfig.BottomBorderStyle = value;
                }
            }

            public KnownColor BorderColor
            {
                get
                {
                    return BorderConfig.BorderColor;
                }
                set
                {
                    BorderConfig.BorderColor = value;
                }
            }

            public string BorderColorName
            {
                get
                {
                    return BorderConfig.BorderColorName;
                }
                set
                {
                    BorderConfig.BorderColorName = value;
                }
            }

            public bool IgnoreBorder => BorderConfig.Ignore;

            public FormatOptions FormatOption { get; set; }

            public CellStyleConfig()
            {
                FillConfig = new FillConfig();
                FillConfig.FillPattern = PatternValues.None;
                FillConfig.FillColorName = KnownColor.Transparent.ToString();
                BorderConfig = new BorderConfig();
            }

            public CellStyleConfig(CellStyleConfig copy)
            {
                base.FontName = copy.FontName;
                base.FontSz = copy.FontSz;
                base.FontColor = copy.FontColor;
                base.Italics = copy.Italics;
                base.Bold = copy.Bold;
                FillConfig.FillPattern = copy.FillConfig.FillPattern;
                FillConfig.FillColor = copy.FillConfig.FillColor;
                BorderConfig.BorderColor = copy.BorderConfig.BorderColor;
                BorderConfig.RightBorderStyle = copy.BorderConfig.RightBorderStyle;
                BorderConfig.LeftBorderStyle = copy.BorderConfig.LeftBorderStyle;
                BorderConfig.TopBorderStyle = copy.BorderConfig.TopBorderStyle;
                BorderConfig.BottomBorderStyle = copy.BorderConfig.BottomBorderStyle;
                FormatOption = copy.FormatOption;
            }
        }

        internal class CellStyleConfigTracker
        {
            public uint _fontIndex;

            public uint _fillIndex;

            public uint _borderIndex;

            public uint _cellFormatIndex;

            public CellStyleConfig.FormatOptions _cellFormatOption;

            public CellFormat _cellFormat;

            public string Name { get; private set; }

            public CellStyleConfig CellStyleConfig { get; set; }

            public CellStyleConfigTracker(string name)
            {
                Name = name;
            }
        }

        internal class UniqueFont
        {
            public FontConfig _fontConfig;

            public DocumentFormat.OpenXml.Spreadsheet.Font _font;

            public UniqueFont(FontConfig fontConfig)
            {
                _fontConfig = fontConfig;
            }
        }

        internal class UniqueFill
        {
            public FillConfig _fillConfig;

            public Fill _fill;

            public UniqueFill(FillConfig fillConfig)
            {
                _fillConfig = fillConfig;
            }
        }

        internal class UniqueBorder
        {
            public BorderConfig _borderConfig;

            public Border _border;

            public UniqueBorder(BorderConfig borderConfig)
            {
                _borderConfig = borderConfig;
            }
        }

        private const bool TRACE = false;

        private static InstalledFontCollection _fontsCollection = new InstalledFontCollection();

        private List<UniqueFont> _uniqueFonts = new List<UniqueFont>();

        private List<UniqueFill> _uniqueFills = new List<UniqueFill>();

        private List<UniqueBorder> _uniqueBorders = new List<UniqueBorder>();

        private List<CellStyleConfigTracker> _styles = new List<CellStyleConfigTracker>();

        private uint _numDefaultFonts;

        private uint _numDefaultFills;

        private uint _numDefaultBorders;

        private uint _numDefaultCellFormats;

        private uint _cellFormatIndexCnt;

        private Stylesheet _stylesheet;

        public const string DATETIME_FMT = "MM/dd/yy HH:mm:ss";

        private static readonly DateTime _excelBaseTime = DateTime.FromOADate(0.0);

        public UInt32Value this[string index] => GetId(index);

        public OpenXmlCellStyleManager(Stylesheet stylesheet, string customDateFormat = "MM/dd/yy HH:mm:ss")
        {
            _stylesheet = stylesheet;
            _stylesheet.Fonts = new Fonts();
            _stylesheet.Fonts.AppendChild(new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize
            {
                Val = 11.0
            }, new DocumentFormat.OpenXml.Spreadsheet.Color
            {
                Rgb = new HexBinaryValue
                {
                    Value = "000000"
                }
            }, new FontName
            {
                Val = "Calibri"
            }));
            _numDefaultFonts = 1u;
            _stylesheet.Fills = new Fills();
            _stylesheet.Fills.AppendChild(new Fill(new PatternFill
            {
                PatternType = PatternValues.None
            }));
            _stylesheet.Fills.AppendChild(new Fill(new PatternFill
            {
                PatternType = PatternValues.Gray125
            }));
            _numDefaultFills = 2u;
            _stylesheet.Borders = new Borders();
            _stylesheet.Borders.AppendChild(new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()));
            _numDefaultBorders = 1u;
            _stylesheet.NumberingFormats = new NumberingFormats();
            _stylesheet.NumberingFormats.AppendChild(new NumberingFormat
            {
                FormatCode = new StringValue("0.00"),
                NumberFormatId = new UInt32Value(164u)
            });
            _stylesheet.NumberingFormats.AppendChild(new NumberingFormat
            {
                FormatCode = new StringValue("0.000"),
                NumberFormatId = new UInt32Value(165u)
            });
            _stylesheet.NumberingFormats.AppendChild(new NumberingFormat
            {
                FormatCode = new StringValue(customDateFormat),
                NumberFormatId = new UInt32Value(166u)
            });
            _stylesheet.CellFormats = new CellFormats();
            _stylesheet.CellFormats.AppendChild(new CellFormat
            {
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u
            });
            _numDefaultCellFormats = 1u;
            _cellFormatIndexCnt = _numDefaultCellFormats;
        }

        private string ToRGB(KnownColor kColor)
        {
            System.Drawing.Color color = System.Drawing.Color.FromKnownColor(kColor);
            string text = color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
            Trace.WriteLineIf(condition: false, "KnownColor " + kColor.ToString() + ": " + text);
            return text;
        }

        public CellFormat AddCellStyle(string name, CellStyleConfig cellStyleConfig)
        {
            bool flag = false;
            System.Drawing.FontFamily[] families = _fontsCollection.Families;
            for (int i = 0; i < families.Length; i++)
            {
                if (families[i].Name == cellStyleConfig.FontName)
                {
                    flag = true;
                    break;
                }
            }
            if (!flag)
            {
                Trace.WriteLineIf(condition: false, "Font named " + cellStyleConfig.FontName + " is not installed, replacing with Calibri");
                cellStyleConfig.FontName = "Calibri";
            }
            CellStyleConfigTracker styleTracker;
            _styles.Add(styleTracker = new CellStyleConfigTracker(name)
            {
                CellStyleConfig = cellStyleConfig
            });
            UniqueFont uniqueFont = _uniqueFonts.FirstOrDefault((UniqueFont f) => f._fontConfig.Equals(styleTracker.CellStyleConfig));
            if (uniqueFont == null)
            {
                HexBinaryValue rgb = new HexBinaryValue
                {
                    Value = HexBinaryValue.FromString(ToRGB(styleTracker.CellStyleConfig.FontColor))
                };
                DocumentFormat.OpenXml.Spreadsheet.Font font = new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize
                {
                    Val = styleTracker.CellStyleConfig.FontSz
                }, new DocumentFormat.OpenXml.Spreadsheet.Color
                {
                    Rgb = rgb
                }, new FontName
                {
                    Val = styleTracker.CellStyleConfig.FontName
                });
                if (styleTracker.CellStyleConfig.Italics)
                {
                    font.Italic = new Italic();
                }
                if (styleTracker.CellStyleConfig.Bold)
                {
                    font.Bold = new Bold();
                }
                _stylesheet.Fonts.AppendChild(font);
                _uniqueFonts.Add(uniqueFont = new UniqueFont(styleTracker.CellStyleConfig)
                {
                    _font = font
                });
                Trace.WriteLineIf(condition: false, "New _uniqueFonts, count = " + _uniqueFonts.Count);
            }
            styleTracker._fontIndex = (uint)_uniqueFonts.IndexOf(uniqueFont) + _numDefaultFonts;
            if (cellStyleConfig.FillColorName != KnownColor.Transparent.ToString())
            {
                if (cellStyleConfig.FillPattern == PatternValues.None)
                {
                    cellStyleConfig.FillPattern = PatternValues.Solid;
                }
                UniqueFill uniqueFill = _uniqueFills.FirstOrDefault((UniqueFill b) => b._fillConfig.FillPattern == styleTracker.CellStyleConfig.FillPattern && b._fillConfig.FillColor == styleTracker.CellStyleConfig.FillColor);
                if (uniqueFill == null)
                {
                    HexBinaryValue rgb2 = HexBinaryValue.FromString(ToRGB(styleTracker.CellStyleConfig.FillColor));
                    ForegroundColor foregroundColor = new ForegroundColor
                    {
                        Rgb = rgb2
                    };
                    Fill fill = new Fill(new PatternFill(foregroundColor)
                    {
                        PatternType = styleTracker.CellStyleConfig.FillPattern
                    });
                    _stylesheet.Fills.AppendChild(fill);
                    List<UniqueFill> uniqueFills = _uniqueFills;
                    UniqueFill obj = new UniqueFill(new FillConfig
                    {
                        FillColor = styleTracker.CellStyleConfig.FillColor,
                        FillPattern = styleTracker.CellStyleConfig.FillPattern
                    })
                    {
                        _fill = fill
                    };
                    uniqueFill = obj;
                    uniqueFills.Add(obj);
                    Trace.WriteLineIf(condition: false, "New _uniqueFills, count = " + _uniqueFills.Count);
                }
                styleTracker._fillIndex = (uint)_uniqueFills.IndexOf(uniqueFill) + _numDefaultFills;
                Trace.WriteLineIf(condition: false, "  styleTracker._fillIndex = " + styleTracker._fillIndex);
                Trace.WriteLineIf(condition: false, "  Fills count = " + _stylesheet.Fills.Count);
            }
            if (!styleTracker.CellStyleConfig.IgnoreBorder)
            {
                UniqueBorder uniqueBorder = _uniqueBorders.FirstOrDefault((UniqueBorder b) => b._borderConfig == styleTracker.CellStyleConfig.BorderConfig);
                if (uniqueBorder == null)
                {
                    HexBinaryValue rgb3 = HexBinaryValue.FromString(ToRGB(styleTracker.CellStyleConfig.BorderColor));
                    List<OpenXmlElement> list = new List<OpenXmlElement>();
                    if (styleTracker.CellStyleConfig.LeftBorderStyle != 0)
                    {
                        list.Add(new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color
                        {
                            Rgb = rgb3
                        })
                        {
                            Style = styleTracker.CellStyleConfig.LeftBorderStyle
                        });
                    }
                    if (styleTracker.CellStyleConfig.RightBorderStyle != 0)
                    {
                        list.Add(new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color
                        {
                            Rgb = rgb3
                        })
                        {
                            Style = styleTracker.CellStyleConfig.RightBorderStyle
                        });
                    }
                    if (styleTracker.CellStyleConfig.TopBorderStyle != 0)
                    {
                        list.Add(new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color
                        {
                            Rgb = rgb3
                        })
                        {
                            Style = styleTracker.CellStyleConfig.TopBorderStyle
                        });
                    }
                    if (styleTracker.CellStyleConfig.BottomBorderStyle != 0)
                    {
                        list.Add(new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color
                        {
                            Rgb = rgb3
                        })
                        {
                            Style = styleTracker.CellStyleConfig.BottomBorderStyle
                        });
                    }
                    Border border = new Border(list.ToArray());
                    _stylesheet.Borders.AppendChild(border);
                    _uniqueBorders.Add(uniqueBorder = new UniqueBorder(styleTracker.CellStyleConfig.BorderConfig)
                    {
                        _border = border
                    });
                    Trace.WriteLineIf(condition: false, "New _uniqueBorders, count = " + _uniqueBorders.Count);
                }
                styleTracker._borderIndex = (uint)_uniqueBorders.IndexOf(uniqueBorder) + _numDefaultBorders;
                Trace.WriteLineIf(condition: false, "  styleTracker._borderIndex = " + styleTracker._borderIndex);
                Trace.WriteLineIf(condition: false, "  Fills count = " + _stylesheet.Fills.Count);
            }
            styleTracker._cellFormatOption = styleTracker.CellStyleConfig.FormatOption;
            CellFormat cellFormat = new CellFormat
            {
                FontId = new UInt32Value(styleTracker._fontIndex),
                FillId = new UInt32Value(styleTracker._fillIndex),
                BorderId = new UInt32Value(styleTracker._borderIndex),
                ApplyFont = (styleTracker._fontIndex != 0),
                ApplyFill = (styleTracker._fillIndex != 0),
                ApplyBorder = (styleTracker._borderIndex != 0)
            };
            if (styleTracker._cellFormatOption != 0)
            {
                cellFormat.ApplyNumberFormat = true;
                cellFormat.NumberFormatId = (uint)styleTracker._cellFormatOption;
            }
            _stylesheet.CellFormats.AppendChild(cellFormat);
            cellFormat.FormatId = (styleTracker._cellFormatIndex = _cellFormatIndexCnt++);
            styleTracker._cellFormat = cellFormat;
            _stylesheet.Save();
            return cellFormat;
        }

        private CellStyleConfigTracker GetByName(string name)
        {
            return _styles.FirstOrDefault((CellStyleConfigTracker s) => string.Compare(s.Name, name, ignoreCase: true) == 0) ?? throw new ArgumentException("The cell style '" + name + "' does not exist.");
        }

        public UInt32Value GetId(string name)
        {
            CellStyleConfigTracker byName;
            return new UInt32Value(((byName = GetByName(name)) != null) ? byName._cellFormatIndex : 0u);
        }

        public CellFormat GetCellFormat(string name)
        {
            CellStyleConfigTracker byName;
            if ((byName = GetByName(name)) == null)
            {
                return null;
            }
            return byName._cellFormat;
        }

        public Dictionary<string, CellFormat> GetAll()
        {
            Dictionary<string, CellFormat> dictionary = new Dictionary<string, CellFormat>();
            foreach (CellStyleConfigTracker style in _styles)
            {
                dictionary.Add(style.Name, style._cellFormat);
            }
            return dictionary;
        }

        public Cell ConstructCell(string value, string cellStyleName)
        {
            CellStyleConfig.FormatOptions cellFormatOption = GetByName(cellStyleName)._cellFormatOption;
            if (cellFormatOption != 0)
            {
                throw new ArgumentException("The CellFormatOption for a string must be Text (the cell style was '" + cellStyleName + "', " + cellFormatOption.ToString() + ") .");
            }
            return new Cell
            {
                CellValue = new CellValue(value),
                DataType = new EnumValue<CellValues>(CellValues.String),
                StyleIndex = this[cellStyleName]
            };
        }

        public Cell ConstructCell(double value, string cellStyleName, string formula = null)
        {
            CellStyleConfig.FormatOptions cellFormatOption = GetByName(cellStyleName)._cellFormatOption;
            if (cellFormatOption == CellStyleConfig.FormatOptions.Text)
            {
                throw new ArgumentException("The CellFormatOption for a number can not be Text (the cell style was '" + cellStyleName + "', " + cellFormatOption.ToString() + ") .");
            }
            Cell cell = new Cell
            {
                CellValue = new CellValue(value.ToString()),
                DataType = new EnumValue<CellValues>(CellValues.Number),
                StyleIndex = this[cellStyleName]
            };
            if (formula != null)
            {
                cell.CellValue = new CellValue("0");
                CellFormula newChild = new CellFormula
                {
                    Text = formula,
                    CalculateCell = new BooleanValue(value: true)
                };
                cell.InsertAt(newChild, 0);
            }
            return cell;
        }

        public Cell ConstructIntervalCell(TimeSpan timeSpan, string cellStyleName, string formula = null)
        {
            CellStyleConfig.FormatOptions cellFormatOption = GetByName(cellStyleName)._cellFormatOption;
            if (cellFormatOption != CellStyleConfig.FormatOptions.Timespan)
            {
                throw new ArgumentException("The CellFormatOption for an interval must be TimeSpan (the cell style was '" + cellStyleName + "', " + cellFormatOption.ToString() + ") .");
            }
            return ConstructCell(timeSpan.TotalDays, cellStyleName, formula);
        }

        public Cell ConstructDateCell(DateTime dateTime, string cellStyleName, string formula = null)
        {
            CellStyleConfig.FormatOptions cellFormatOption = GetByName(cellStyleName)._cellFormatOption;
            if (cellFormatOption != CellStyleConfig.FormatOptions.StdDateTime && cellFormatOption != CellStyleConfig.FormatOptions.CustomDateTime)
            {
                throw new ArgumentException("The CellFormatOption for a date must be some type of DatTime (the cell style was '" + cellStyleName + "', " + cellFormatOption.ToString() + ") .");
            }
            return ConstructCell(ToExcelDays(dateTime), cellStyleName, formula);
        }

        public static double ToExcelDays(DateTime dt)
        {
            return (dt - _excelBaseTime).TotalDays;
        }
    }
}
