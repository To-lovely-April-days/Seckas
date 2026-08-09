using BioFoundry.Base.Common;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class GenericParser : IDisposable
    {
        private enum RowType
        {
            Unknown,
            CommentRow,
            HeaderRow,
            SkippedRow,
            DataRow
        }

        public const int DefaultMaxBufferSize = 4096;

        public const int DefaultMaxRows = 0;

        public const int DefaultSkipStartingDataRows = 0;

        public const int DefaultExpectedColumnCount = 0;

        public const bool DefaultFirstRowHasHeader = false;

        public const bool DefaultTrimResults = false;

        public const bool DefaulStripControlCharacters = false;

        public const bool DefaulSkipEmptyRows = true;

        public const FieldType DefaultTextFieldType = FieldType.Delimited;

        public const bool DefaultFirstRowSetsExpectedColumnCount = false;

        public const char DefaultColumnDelimiter = ',';

        public const char DefaultTextQualifier = '"';

        public const char DefaultCommentCharacter = '#';

        private const string XML_ROOT_NODE = "GenericParser";

        private const string XML_COLUMN_WIDTH = "ColumnWidth";

        private const string XML_COLUMN_WIDTHS = "ColumnWidths";

        private const string XML_MAX_BUFFER_SIZE = "MaxBufferSize";

        private const string XML_MAX_ROWS = "MaxRows";

        private const string XML_SKIP_STARTING_DATA_ROWS = "SkipStartingDataRows";

        private const string XML_EXPECTED_COLUMN_COUNT = "ExpectedColumnCount";

        private const string XML_FIRST_ROW_HAS_HEADER = "FirstRowHasHeader";

        private const string XML_TRIM_RESULTS = "TrimResults";

        private const string XML_STRIP_CONTROL_CHARS = "StripControlChars";

        private const string XML_SKIP_EMPTY_ROWS = "SkipEmptyRows";

        private const string XML_TEXT_FIELD_TYPE = "TextFieldType";

        private const string XML_FIRST_ROW_SETS_EXPECTED_COLUMN_COUNT = "FirstRowSetsExpectedColumnCount";

        private const string XML_COLUMN_DELIMITER = "ColumnDelimiter";

        private const string XML_TEXT_QUALIFIER = "TextQualifier";

        private const string XML_ESCAPE_CHARACTER = "EscapeCharacter";

        private const string XML_COMMENT_CHARACTER = "CommentCharacter";

        private const string XML_SAFE_STRING_DELIMITER = ",";

        protected ParserState m_ParserState;

        protected List<string> m_lstData;

        protected List<string> m_lstColumnNames;

        private FieldType m_textFieldType;

        private int[] m_iaColumnWidths;

        private int m_intMaxBufferSize;

        private int m_intMaxRows;

        private int m_intSkipStartingDataRows;

        private int m_intExpectedColumnCount;

        private bool m_blnFirstRowHasHeader;

        private bool m_blnTrimResults;

        private bool m_blnStripControlChars;

        private bool m_blnSkipEmptyRows;

        private bool m_blnFirstRowSetsExpectedColumnCount;

        private char? m_chColumnDelimiter;

        private char? m_chTextQualifier;

        private char? m_chEscapeCharacter;

        private char? m_chCommentCharacter;

        private TextReader m_txtReader;

        private bool m_blnIsCurrentRowEmpty;

        private bool m_blnHeaderRowFound;

        private bool m_blnFoundTextQualifierAtStart;

        private bool m_blnContainsEscapedCharacters;

        private int m_intStartIndexOfNewData;

        private int m_intNumberOfCharactersInBuffer;

        private int m_intDataRowNumber;

        private int m_intFileRowNumber;

        private int m_intReadIndex;

        private int m_intStartOfCurrentColumnIndex;

        private char m_chCurrentChar;

        private char[] m_caBuffer;

        private RowType m_RowType;

        private object m_objLock;

        private bool m_blnDisposed;

        public bool IsDisposed => m_blnDisposed;

        public int[] ColumnWidths
        {
            get
            {
                return CloneArray(m_iaColumnWidths);
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_iaColumnWidths = CloneArray(value);
                if (value == null)
                {
                    m_textFieldType = FieldType.Delimited;
                    m_intExpectedColumnCount = 0;
                    return;
                }

                if (m_iaColumnWidths.Length < 1)
                {
                    throw new ArgumentOutOfRangeException("value", "ColumnWidths cannot be an empty array.");
                }

                for (int i = 0; i < m_iaColumnWidths.Length; i++)
                {
                    if (m_iaColumnWidths[i] < 1)
                    {
                        throw new ArgumentOutOfRangeException("value", "ColumnWidths cannot contain a number less than one.");
                    }
                }

                m_textFieldType = FieldType.FixedWidth;
                m_intExpectedColumnCount = m_iaColumnWidths.Length;
            }
        }

        public int MaxBufferSize
        {
            get
            {
                return m_intMaxBufferSize;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                if (value > 0)
                {
                    m_intMaxBufferSize = value;
                    return;
                }

                throw new ArgumentOutOfRangeException("value", value, "The MaxBufferSize must be greater than 0.");
            }
        }

        public int MaxRows
        {
            get
            {
                return m_intMaxRows;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_intMaxRows = value;
                if (m_intMaxRows < 0)
                {
                    m_intMaxRows = 0;
                }
            }
        }

        public int SkipStartingDataRows
        {
            get
            {
                return m_intSkipStartingDataRows;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_intSkipStartingDataRows = value;
                if (m_intSkipStartingDataRows < 0)
                {
                    m_intSkipStartingDataRows = 0;
                }
            }
        }

        public int DataRowNumber => m_intDataRowNumber;

        public int FileRowNumber => m_intFileRowNumber;

        public int ExpectedColumnCount
        {
            get
            {
                return m_intExpectedColumnCount;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_intExpectedColumnCount = value;
                if (m_intExpectedColumnCount < 0)
                {
                    m_intExpectedColumnCount = 0;
                }

                if (m_textFieldType == FieldType.FixedWidth && m_iaColumnWidths != null && m_iaColumnWidths.Length != m_intExpectedColumnCount)
                {
                    m_iaColumnWidths = null;
                    m_textFieldType = FieldType.Delimited;
                }
            }
        }

        public bool FirstRowHasHeader
        {
            get
            {
                return m_blnFirstRowHasHeader;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnFirstRowHasHeader = value;
            }
        }

        public bool TrimResults
        {
            get
            {
                return m_blnTrimResults;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnTrimResults = value;
            }
        }

        public bool StripControlChars
        {
            get
            {
                return m_blnStripControlChars;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnStripControlChars = value;
            }
        }

        public bool SkipEmptyRows
        {
            get
            {
                return m_blnSkipEmptyRows;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnSkipEmptyRows = value;
            }
        }

        public bool IsCurrentRowEmpty => m_blnIsCurrentRowEmpty;

        public FieldType TextFieldType
        {
            get
            {
                return m_textFieldType;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_textFieldType = value;
                if (m_textFieldType == FieldType.FixedWidth)
                {
                    m_chColumnDelimiter = null;
                    m_blnFirstRowSetsExpectedColumnCount = false;
                }
                else
                {
                    m_iaColumnWidths = null;
                }
            }
        }

        public bool FirstRowSetsExpectedColumnCount
        {
            get
            {
                return m_blnFirstRowSetsExpectedColumnCount;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnFirstRowSetsExpectedColumnCount = value;
                if (value)
                {
                    TextFieldType = FieldType.Delimited;
                }
            }
        }

        public ParserState State => m_ParserState;

        public char? ColumnDelimiter
        {
            get
            {
                return m_chColumnDelimiter;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_chColumnDelimiter = value;
                m_textFieldType = ((!value.HasValue) ? FieldType.FixedWidth : FieldType.Delimited);
            }
        }

        public char? TextQualifier
        {
            get
            {
                return m_chTextQualifier;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_chTextQualifier = value;
            }
        }

        public char? EscapeCharacter
        {
            get
            {
                return m_chEscapeCharacter;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_chEscapeCharacter = value;
            }
        }

        public char? CommentCharacter
        {
            get
            {
                return m_chCommentCharacter;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_chCommentCharacter = value;
            }
        }

        public string this[int intColumnIndex]
        {
            get
            {
                if (intColumnIndex > -1 && intColumnIndex < m_lstData.Count)
                {
                    return m_lstData[intColumnIndex];
                }

                return null;
            }
        }

        public string this[string strColumnName] => this[_GetColumnIndex(strColumnName)];

        public int ColumnCount => m_lstData.Count;

        public int LargestColumnCount => m_lstColumnNames.Count;

        public event EventHandler Disposed;

        private static T[] CloneArray<T>(T[] array)
        {
            T[] array2;
            if (array != null)
            {
                array2 = new T[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    array2[i] = array[i];
                }
            }
            else
            {
                array2 = null;
            }

            return array2;
        }

        public GenericParser()
        {
            m_ParserState = ParserState.NoDataSource;
            m_txtReader = null;
            m_blnDisposed = false;
            m_objLock = new object();
            _InitializeConfigurationVariables();
        }

        public GenericParser(string strFileName)
            : this()
        {
            SetDataSource(strFileName);
        }

        public GenericParser(string strFileName, Encoding encoding)
            : this()
        {
            SetDataSource(strFileName, encoding);
        }

        public GenericParser(TextReader txtReader)
            : this()
        {
            SetDataSource(txtReader);
        }

        public void SetDataSource(string strFileName)
        {
            SetDataSource(strFileName, Encoding.UTF8);
        }

        public void SetDataSource(string strFileName, Encoding encoding)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            if (strFileName == null)
            {
                throw new ArgumentNullException("strFileName", "The filename cannot be a null value.");
            }

            if (!File.Exists(strFileName))
            {
                throw new ArgumentException($"File, {strFileName}, does not exist.", "strFileName");
            }

            if (encoding == null)
            {
                throw new ArgumentNullException("encoding", "The encoding cannot be a null value.");
            }

            if (m_txtReader != null)
            {
                m_txtReader.Dispose();
            }

            m_ParserState = ParserState.Ready;
            m_txtReader = new StreamReader(strFileName, encoding, detectEncodingFromByteOrderMarks: true);
        }

        public void SetDataSource(TextReader txtReader)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            if (txtReader == null)
            {
                throw new ArgumentNullException("txtReader", "The text reader cannot be a null value.");
            }

            if (m_txtReader != null)
            {
                m_txtReader.Dispose();
            }

            m_ParserState = ParserState.Ready;
            m_txtReader = txtReader;
        }

        public bool Read()
        {
            _InitializeParse();
            if (m_ParserState == ParserState.Finished)
            {
                return false;
            }

            while (_GetNextCharacter())
            {
                if (m_RowType == RowType.Unknown)
                {
                    _ParseRowType();
                    if (m_ParserState == ParserState.Finished)
                    {
                        return false;
                    }
                }

                if (m_textFieldType == FieldType.Delimited)
                {
                    if (m_chCurrentChar == m_chEscapeCharacter)
                    {
                        m_blnContainsEscapedCharacters = true;
                        if (!_GetNextCharacter())
                        {
                            break;
                        }

                        continue;
                    }

                    if (m_intReadIndex - 1 == m_intStartOfCurrentColumnIndex && m_chCurrentChar == m_chTextQualifier)
                    {
                        _SkipToEndOfText();
                        continue;
                    }
                }

                if ((m_chCurrentChar == '\r' && m_chColumnDelimiter != '\r') || m_chCurrentChar == '\n')
                {
                    _HandleEndOfRow(m_intReadIndex - 2);
                    if (_GetNextCharacter() && (m_chCurrentChar != '\r' || m_chColumnDelimiter == '\r') && m_chCurrentChar != '\n')
                    {
                        m_intReadIndex--;
                    }

                    if (m_RowType == RowType.DataRow && (m_lstData.Count > 0 || !m_blnSkipEmptyRows))
                    {
                        return true;
                    }

                    m_RowType = RowType.Unknown;
                }
                else
                {
                    if ((m_textFieldType != 0 || m_chCurrentChar != m_chColumnDelimiter) && (m_textFieldType != FieldType.FixedWidth || m_lstData.Count >= m_iaColumnWidths.Length || m_intReadIndex - m_intStartOfCurrentColumnIndex < m_iaColumnWidths[m_lstData.Count]))
                    {
                        continue;
                    }

                    if (m_RowType == RowType.DataRow || m_RowType == RowType.HeaderRow)
                    {
                        if (m_textFieldType == FieldType.Delimited)
                        {
                            _ExtractColumn(m_intReadIndex - 2);
                        }
                        else
                        {
                            _ExtractColumn(m_intReadIndex - 1);
                        }
                    }

                    m_blnIsCurrentRowEmpty = false;
                    m_blnFoundTextQualifierAtStart = false;
                    m_blnContainsEscapedCharacters = false;
                    m_intStartOfCurrentColumnIndex = m_intReadIndex;
                }
            }

            _HandleEndOfRow(m_intReadIndex - 1);
            if (m_lstData.Count <= 0 && m_blnSkipEmptyRows)
            {
                if (m_blnHeaderRowFound)
                {
                    return m_RowType == RowType.HeaderRow;
                }

                return false;
            }

            return true;
        }

        public void Load(XmlReader xrConfigXmlFile)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(xrConfigXmlFile);
            Load(xmlDocument);
        }

        public void Load(TextReader trConfigXmlFile)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(trConfigXmlFile);
            Load(xmlDocument);
        }

        public void Load(Stream sConfigXmlFile)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(sConfigXmlFile);
            Load(xmlDocument);
        }

        public void Load(string strConfigXmlFile)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(strConfigXmlFile);
            Load(xmlDocument);
        }

        public virtual void Load(XmlDocument xmlConfig)
        {
            if (m_ParserState == ParserState.Parsing)
            {
                throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
            }

            _InitializeConfigurationVariables();
            XmlElement xmlElement = xmlConfig.DocumentElement["ColumnWidths"];
            if (xmlElement != null && xmlElement.ChildNodes.Count > 0)
            {
                List<int> list = new List<int>(xmlElement.ChildNodes.Count);
                foreach (XmlElement childNode in xmlElement.ChildNodes)
                {
                    if (childNode.Name == "ColumnWidth")
                    {
                        list.Add(Convert.ToInt32(childNode.InnerText));
                    }
                }

                if (list.Count > 0)
                {
                    ColumnWidths = list.ToArray();
                }
            }

            xmlElement = xmlConfig.DocumentElement["MaxBufferSize"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                MaxBufferSize = Convert.ToInt32(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["MaxRows"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                MaxRows = Convert.ToInt32(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["SkipStartingDataRows"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                SkipStartingDataRows = Convert.ToInt32(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["ExpectedColumnCount"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                ExpectedColumnCount = Convert.ToInt32(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["FirstRowHasHeader"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                FirstRowHasHeader = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["TrimResults"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                TrimResults = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["StripControlChars"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                StripControlChars = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["SkipEmptyRows"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                SkipEmptyRows = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["TextFieldType"];
            if (xmlElement != null && xmlElement.InnerText != null && Enum.IsDefined(typeof(FieldType), xmlElement.InnerText))
            {
                TextFieldType = (FieldType)Enum.Parse(typeof(FieldType), xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["FirstRowSetsExpectedColumnCount"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                FirstRowSetsExpectedColumnCount = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["ColumnDelimiter"];
            if (xmlElement != null && xmlElement.InnerText != null && xmlElement.InnerText.Length > 0)
            {
                ColumnDelimiter = Convert.ToChar(Convert.ToInt32(xmlElement.InnerText));
            }
            else
            {
                ColumnDelimiter = null;
            }

            xmlElement = xmlConfig.DocumentElement["TextQualifier"];
            if (xmlElement != null && xmlElement.InnerText != null && xmlElement.InnerText.Length > 0)
            {
                TextQualifier = Convert.ToChar(Convert.ToInt32(xmlElement.InnerText));
            }
            else
            {
                TextQualifier = null;
            }

            xmlElement = xmlConfig.DocumentElement["EscapeCharacter"];
            if (xmlElement != null && xmlElement.InnerText != null && xmlElement.InnerText.Length > 0)
            {
                EscapeCharacter = Convert.ToChar(Convert.ToInt32(xmlElement.InnerText));
            }
            else
            {
                EscapeCharacter = null;
            }

            xmlElement = xmlConfig.DocumentElement["CommentCharacter"];
            if (xmlElement != null && xmlElement.InnerText != null && xmlElement.InnerText.Length > 0)
            {
                CommentCharacter = Convert.ToChar(Convert.ToInt32(xmlElement.InnerText));
            }
            else
            {
                CommentCharacter = null;
            }
        }

        public void Save(XmlWriter xwXmlConfig)
        {
            Save().Save(xwXmlConfig);
        }

        public void Save(TextWriter twXmlConfig)
        {
            Save().Save(twXmlConfig);
        }

        public void Save(Stream sXmlConfig)
        {
            Save().Save(sXmlConfig);
        }

        public void Save(string strConfigXmlFile)
        {
            Save().Save(strConfigXmlFile);
        }

        public virtual XmlDocument Save()
        {
            XmlDocument xmlDocument = new XmlDocument();
            XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "utf-8", null);
            XmlElement xmlElement = xmlDocument.CreateElement("GenericParser");
            xmlDocument.InsertBefore(newChild, xmlDocument.DocumentElement);
            xmlDocument.AppendChild(xmlElement);
            XmlElement xmlElement2;
            if (m_textFieldType == FieldType.FixedWidth && m_iaColumnWidths != null)
            {
                xmlElement2 = xmlDocument.CreateElement("ColumnWidths");
                xmlElement.AppendChild(xmlElement2);
                int[] iaColumnWidths = m_iaColumnWidths;
                foreach (int num in iaColumnWidths)
                {
                    XmlElement xmlElement3 = xmlDocument.CreateElement("ColumnWidth");
                    xmlElement3.InnerText = num.ToString();
                    xmlElement2.AppendChild(xmlElement3);
                }
            }

            xmlElement2 = xmlDocument.CreateElement("MaxBufferSize");
            xmlElement2.InnerText = m_intMaxBufferSize.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("MaxRows");
            xmlElement2.InnerText = m_intMaxRows.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("SkipStartingDataRows");
            xmlElement2.InnerText = m_intSkipStartingDataRows.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("ExpectedColumnCount");
            xmlElement2.InnerText = m_intExpectedColumnCount.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("FirstRowHasHeader");
            xmlElement2.InnerText = m_blnFirstRowHasHeader.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("TrimResults");
            xmlElement2.InnerText = m_blnTrimResults.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("StripControlChars");
            xmlElement2.InnerText = m_blnStripControlChars.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("SkipEmptyRows");
            xmlElement2.InnerText = m_blnSkipEmptyRows.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("TextFieldType");
            xmlElement2.InnerText = m_textFieldType.ToString();
            xmlElement.AppendChild(xmlElement2);
            xmlElement2 = xmlDocument.CreateElement("FirstRowSetsExpectedColumnCount");
            xmlElement2.InnerText = m_blnFirstRowSetsExpectedColumnCount.ToString();
            xmlElement.AppendChild(xmlElement2);
            if (m_textFieldType == FieldType.Delimited)
            {
                xmlElement2 = xmlDocument.CreateElement("ColumnDelimiter");
                xmlElement2.InnerText = Convert.ToInt32(m_chColumnDelimiter).ToString();
                xmlElement.AppendChild(xmlElement2);
            }

            if (m_chTextQualifier.HasValue)
            {
                xmlElement2 = xmlDocument.CreateElement("TextQualifier");
                xmlElement2.InnerText = Convert.ToInt32(m_chTextQualifier).ToString();
                xmlElement.AppendChild(xmlElement2);
            }

            if (m_chEscapeCharacter.HasValue)
            {
                xmlElement2 = xmlDocument.CreateElement("EscapeCharacter");
                xmlElement2.InnerText = Convert.ToInt32(m_chEscapeCharacter).ToString();
                xmlElement.AppendChild(xmlElement2);
            }

            if (m_chCommentCharacter.HasValue)
            {
                xmlElement2 = xmlDocument.CreateElement("CommentCharacter");
                xmlElement2.InnerText = Convert.ToInt32(m_chCommentCharacter).ToString();
                xmlElement.AppendChild(xmlElement2);
            }

            return xmlDocument;
        }

        public void Close()
        {
            _CleanUpParser(blnCompletely: false);
        }

        public int GetColumnIndex(string strColumnName)
        {
            return _GetColumnIndex(strColumnName);
        }

        public string GetColumnName(int intColumnIndex)
        {
            return _GetColumnName(intColumnIndex);
        }

        public void Dispose()
        {
            Dispose(blnDisposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void OnDisposed()
        {
            if (this.Disposed != null)
            {
                this.Disposed(this, EventArgs.Empty);
            }
        }

        protected virtual void Dispose(bool blnDisposing)
        {
            lock (m_objLock)
            {
                if (!m_blnDisposed)
                {
                    _CleanUpParser(blnCompletely: true);
                    m_blnDisposed = true;
                }
            }

            try
            {
                OnDisposed();
            }
            catch
            {
            }
        }

        private void _InitializeParse()
        {
            switch (m_ParserState)
            {
                case ParserState.NoDataSource:
                    throw new InvalidOperationException("No data source was supplied to parse.");
                case ParserState.Ready:
                    if (m_textFieldType == FieldType.FixedWidth && m_iaColumnWidths == null)
                    {
                        throw new InvalidOperationException("Column widths were not set in order to parse fixed width data.");
                    }

                    if (m_textFieldType == FieldType.Delimited && !m_chColumnDelimiter.HasValue)
                    {
                        throw new InvalidOperationException("Column delimiter was not set in order to parse delimited data.");
                    }

                    m_ParserState = ParserState.Parsing;
                    m_RowType = RowType.Unknown;
                    m_blnHeaderRowFound = false;
                    m_intStartIndexOfNewData = 0;
                    m_intDataRowNumber = 0;
                    m_intFileRowNumber = 0;
                    m_intReadIndex = 0;
                    m_intNumberOfCharactersInBuffer = 0;
                    m_intStartOfCurrentColumnIndex = -1;
                    if (m_lstData == null)
                    {
                        m_lstData = new List<string>();
                    }
                    else
                    {
                        m_lstData.Clear();
                    }

                    if (m_lstColumnNames == null)
                    {
                        m_lstColumnNames = new List<string>();
                    }
                    else
                    {
                        m_lstColumnNames.Clear();
                    }

                    if (m_caBuffer == null || m_caBuffer.Length != m_intMaxBufferSize)
                    {
                        m_caBuffer = new char[m_intMaxBufferSize];
                    }

                    break;
                case ParserState.Parsing:
                    m_lstData.Clear();
                    if (m_intMaxRows > 0 && m_intDataRowNumber - m_intSkipStartingDataRows >= m_intMaxRows)
                    {
                        m_txtReader.Dispose();
                        m_txtReader = null;
                        m_ParserState = ParserState.Finished;
                    }
                    else
                    {
                        m_RowType = RowType.Unknown;
                    }

                    break;
                case ParserState.Finished:
                    break;
            }
        }

        private bool _GetNextCharacter()
        {
            if (m_intReadIndex >= m_intNumberOfCharactersInBuffer)
            {
                if (m_ParserState == ParserState.Finished)
                {
                    return false;
                }

                if (m_intStartOfCurrentColumnIndex > -1)
                {
                    _CopyRemainingDataToFront(m_intStartOfCurrentColumnIndex);
                }

                int num = m_txtReader.ReadBlock(m_caBuffer, m_intStartIndexOfNewData, m_intMaxBufferSize - m_intStartIndexOfNewData);
                m_intNumberOfCharactersInBuffer = num + m_intStartIndexOfNewData;
                m_intReadIndex = m_intStartIndexOfNewData;
                if (num < 1)
                {
                    m_txtReader.Dispose();
                    m_txtReader = null;
                    m_ParserState = ParserState.Finished;
                    return false;
                }
            }

            m_chCurrentChar = m_caBuffer[m_intReadIndex++];
            return true;
        }

        private void _SkipCommentRows()
        {
            while (_GetNextCharacter())
            {
                if ((m_chCurrentChar == '\r' && m_chColumnDelimiter != '\r') || m_chCurrentChar == '\n')
                {
                    m_intFileRowNumber++;
                    if (!_GetNextCharacter() || (((m_chCurrentChar == '\r' && m_chColumnDelimiter != '\r') || m_chCurrentChar == '\n') && !_GetNextCharacter()) || m_chCurrentChar != m_chCommentCharacter)
                    {
                        break;
                    }
                }
            }
        }

        private void _SkipToEndOfText()
        {
            m_blnFoundTextQualifierAtStart = true;
            while (_GetNextCharacter())
            {
                if (m_chCurrentChar == m_chEscapeCharacter)
                {
                    m_blnContainsEscapedCharacters = true;
                    if (!_GetNextCharacter())
                    {
                        break;
                    }
                }
                else
                {
                    if (m_chCurrentChar != m_chTextQualifier)
                    {
                        continue;
                    }

                    if (!_GetNextCharacter())
                    {
                        break;
                    }

                    if (m_chCurrentChar != m_chTextQualifier)
                    {
                        if (m_intReadIndex > 0)
                        {
                            m_intReadIndex--;
                        }

                        break;
                    }

                    m_blnContainsEscapedCharacters = true;
                }
            }
        }

        private void _CleanUpParser(bool blnCompletely)
        {
            m_ParserState = ParserState.Finished;
            if (m_txtReader != null)
            {
                m_txtReader.Dispose();
            }

            m_txtReader = null;
            m_caBuffer = null;
            m_lstData = null;
            m_lstColumnNames = null;
            if (blnCompletely)
            {
                m_iaColumnWidths = null;
                m_chColumnDelimiter = null;
            }
        }

        private void _ParseRowType()
        {
            if (m_chCurrentChar == m_chCommentCharacter)
            {
                m_RowType = RowType.CommentRow;
                _SkipCommentRows();
                if (m_ParserState == ParserState.Finished)
                {
                    return;
                }
            }

            m_intStartOfCurrentColumnIndex = m_intReadIndex - 1;
            m_blnContainsEscapedCharacters = false;
            m_blnIsCurrentRowEmpty = true;
            if (m_blnFirstRowHasHeader && !m_blnHeaderRowFound)
            {
                m_RowType = RowType.HeaderRow;
            }
            else if (m_intDataRowNumber < m_intSkipStartingDataRows)
            {
                m_RowType = RowType.SkippedRow;
            }
            else
            {
                m_RowType = RowType.DataRow;
            }
        }

        private void _SetColumnNames()
        {
            m_blnIsCurrentRowEmpty = true;
            m_blnHeaderRowFound = true;
            m_lstColumnNames.AddRange(m_lstData);
            m_lstData.Clear();
        }

        private void _HandleEndOfRow(int intEndOfDataIndex)
        {
            bool flag = intEndOfDataIndex < m_intStartOfCurrentColumnIndex;
            m_blnIsCurrentRowEmpty &= flag;
            m_intFileRowNumber++;
            if (!m_blnIsCurrentRowEmpty || !m_blnSkipEmptyRows)
            {
                if (m_RowType == RowType.DataRow || m_RowType == RowType.SkippedRow)
                {
                    m_intDataRowNumber++;
                }

                if ((!flag || (!m_blnIsCurrentRowEmpty && m_textFieldType == FieldType.Delimited)) && (m_RowType == RowType.DataRow || m_RowType == RowType.HeaderRow))
                {
                    _ExtractColumn(intEndOfDataIndex);
                }

                m_blnFoundTextQualifierAtStart = false;
                m_blnContainsEscapedCharacters = false;
                m_intStartOfCurrentColumnIndex = m_intReadIndex;
            }

            if (m_lstData.Count > 0)
            {
                if (m_intExpectedColumnCount > 0 && m_lstData.Count != m_intExpectedColumnCount)
                {
                    throw _CreateParsingException($"Expected column count of {m_intExpectedColumnCount} not found.");
                }

                if (m_textFieldType == FieldType.Delimited && m_lstData.Count > 0 && m_blnFirstRowSetsExpectedColumnCount)
                {
                    m_intExpectedColumnCount = m_lstData.Count;
                }

                if (m_RowType == RowType.HeaderRow)
                {
                    _SetColumnNames();
                }
            }
        }

        private void _ExtractColumn(int intEndOfDataIndex)
        {
            if (m_intExpectedColumnCount > 0 && m_lstData.Count >= m_intExpectedColumnCount)
            {
                throw _CreateParsingException($"Current column {m_lstData.Count + 1} exceeds ExpectedColumnCount of {m_intExpectedColumnCount}.");
            }

            if (intEndOfDataIndex >= m_intStartOfCurrentColumnIndex)
            {
                bool flag;
                bool flag2;
                int i;
                if (m_blnFoundTextQualifierAtStart && m_caBuffer[intEndOfDataIndex] == m_chTextQualifier)
                {
                    flag = false;
                    flag2 = true;
                    i = m_intStartOfCurrentColumnIndex + 1;
                    intEndOfDataIndex--;
                }
                else
                {
                    flag = m_blnTrimResults;
                    flag2 = false;
                    i = m_intStartOfCurrentColumnIndex;
                }

                if (m_blnStripControlChars || m_blnContainsEscapedCharacters)
                {
                    int num = 0;
                    int j = i;
                    int num2 = i;
                    for (; j <= intEndOfDataIndex; j++)
                    {
                        if (m_blnStripControlChars && char.IsControl(m_caBuffer[j]))
                        {
                            num++;
                            continue;
                        }

                        if (m_caBuffer[j] == m_chEscapeCharacter || (flag2 && m_caBuffer[j] == m_chTextQualifier))
                        {
                            num++;
                            if (++j > intEndOfDataIndex)
                            {
                                break;
                            }
                        }
                        else if (num == 0)
                        {
                            num2++;
                            continue;
                        }

                        m_caBuffer[num2++] = m_caBuffer[j];
                    }

                    intEndOfDataIndex -= num;
                }

                if (flag)
                {
                    for (; i <= intEndOfDataIndex && char.IsWhiteSpace(m_caBuffer[i]); i++)
                    {
                    }

                    while (i <= intEndOfDataIndex && char.IsWhiteSpace(m_caBuffer[intEndOfDataIndex]))
                    {
                        intEndOfDataIndex--;
                    }
                }

                m_lstData.Add(new string(m_caBuffer, i, intEndOfDataIndex - i + 1));
            }
            else
            {
                m_lstData.Add(string.Empty);
            }

            if ((!m_blnFirstRowHasHeader || m_blnHeaderRowFound) && m_lstData.Count > m_lstColumnNames.Count)
            {
                m_lstColumnNames.Add(null);
            }
        }

        private void _CopyRemainingDataToFront(int intStartIndex)
        {
            if (intStartIndex == 0 && m_intNumberOfCharactersInBuffer == m_intMaxBufferSize)
            {
                throw _CreateParsingException("MaxBufferSize exceeded. Try increasing the buffer size.");
            }

            if (m_RowType != RowType.CommentRow)
            {
                int num = m_intNumberOfCharactersInBuffer - intStartIndex;
                if (intStartIndex > 0)
                {
                    Array.Copy(m_caBuffer, intStartIndex, m_caBuffer, 0, num);
                }

                m_intStartIndexOfNewData = num;
                m_intReadIndex = num;
                m_intStartOfCurrentColumnIndex = 0;
            }
            else
            {
                m_intStartIndexOfNewData = 0;
                m_intReadIndex = 0;
                m_intStartOfCurrentColumnIndex = 0;
            }
        }

        private string _GetColumnName(int intColumnIndex)
        {
            if (m_blnHeaderRowFound && intColumnIndex > -1 && intColumnIndex < m_lstColumnNames.Count)
            {
                return m_lstColumnNames[intColumnIndex];
            }

            return null;
        }

        private int _GetColumnIndex(string strColumnName)
        {
            if (m_blnHeaderRowFound && strColumnName != null)
            {
                return m_lstColumnNames.IndexOf(strColumnName);
            }

            return -1;
        }

        private ParsingException _CreateParsingException(string strMessage)
        {
            int num = ((m_lstData != null) ? m_lstData.Count : (-1));
            return new ParsingException($"{strMessage} [Row: {m_intFileRowNumber}, Column: {num}]", m_intFileRowNumber, num);
        }

        private void _InitializeConfigurationVariables()
        {
            m_iaColumnWidths = null;
            m_intMaxBufferSize = 4096;
            m_intMaxRows = 0;
            m_intSkipStartingDataRows = 0;
            m_intExpectedColumnCount = 0;
            m_blnFirstRowHasHeader = false;
            m_blnTrimResults = false;
            m_blnStripControlChars = false;
            m_blnSkipEmptyRows = true;
            m_textFieldType = FieldType.Delimited;
            m_blnFirstRowSetsExpectedColumnCount = false;
            m_chColumnDelimiter = ',';
            m_chTextQualifier = '"';
            m_chEscapeCharacter = null;
            m_chCommentCharacter = '#';
        }
    }
}
