using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class GenericParserAdapter : GenericParser
    {
        public const bool DefaultIncludeFileLineNumber = false;

        public const int DefaultSkipEndingDataRows = 0;

        private const string XML_INCLUDE_FILE_LINE_NUMBER = "IncludeFileLineNumber";

        private const string XML_SKIP_ENDING_DATA_ROWS = "SkipEndingDataRows";

        private const string FILE_LINE_NUMBER = "FileLineNumber";

        private bool m_blnIncludeFileLineNumber;

        private int m_intSkipEndingDataRows;

        public bool IncludeFileLineNumber
        {
            get
            {
                return m_blnIncludeFileLineNumber;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_blnIncludeFileLineNumber = value;
            }
        }

        public int SkipEndingDataRows
        {
            get
            {
                return m_intSkipEndingDataRows;
            }
            set
            {
                if (m_ParserState == ParserState.Parsing)
                {
                    throw new InvalidOperationException("Parsing has already begun, close the existing parse first.");
                }

                m_intSkipEndingDataRows = value;
                if (m_intSkipEndingDataRows < 0)
                {
                    m_intSkipEndingDataRows = 0;
                }
            }
        }

        private static void AddColumnToTable(DataTable dtData, string strColumnName)
        {
            if (strColumnName != null)
            {
                if (dtData.Columns[strColumnName] == null)
                {
                    dtData.Columns.Add(strColumnName);
                    return;
                }

                int num = 0;
                string text;
                do
                {
                    text = $"{strColumnName}{++num}";
                }
                while (dtData.Columns[text] != null);
                dtData.Columns.Add(text);
            }
            else
            {
                dtData.Columns.Add();
            }
        }

        public GenericParserAdapter()
        {
            IncludeFileLineNumber = false;
            SkipEndingDataRows = 0;
        }

        public GenericParserAdapter(string strFileName)
            : this()
        {
            SetDataSource(strFileName);
        }

        public GenericParserAdapter(string strFileName, Encoding encoding)
            : this()
        {
            SetDataSource(strFileName, encoding);
        }

        public GenericParserAdapter(TextReader txtReader)
            : this()
        {
            SetDataSource(txtReader);
        }

        public XmlDocument GetXml()
        {
            XmlDocument xmlDocument = null;
            DataSet dataSet = GetDataSet();
            if (dataSet != null)
            {
                xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(dataSet.GetXml());
            }

            return xmlDocument;
        }

        public DataSet GetDataSet()
        {
            DataSet dataSet = null;
            DataTable dataTable = GetDataTable();
            if (dataTable != null)
            {
                dataSet = new DataSet();
                dataSet.Tables.Add(dataTable);
            }

            return dataSet;
        }

        public DataTable GetDataTable()
        {
            DataTable dataTable = new DataTable();
            dataTable.BeginLoadData();
            int num = 0;
            while (Read())
            {
                if (m_lstColumnNames.Count > num)
                {
                    if (m_blnIncludeFileLineNumber && num < 1)
                    {
                        dataTable.Columns.Add("FileLineNumber");
                    }

                    int num2 = num;
                    while (num2 < m_lstColumnNames.Count)
                    {
                        AddColumnToTable(dataTable, m_lstColumnNames[num2]);
                        num2++;
                        num++;
                    }
                }

                if (base.IsCurrentRowEmpty && base.SkipEmptyRows)
                {
                    continue;
                }

                DataRow dataRow = dataTable.NewRow();
                if (!m_blnIncludeFileLineNumber)
                {
                    object[] array2 = (dataRow.ItemArray = m_lstData.ToArray());
                }
                else
                {
                    dataRow[0] = base.FileRowNumber;
                    for (int i = 0; i < m_lstData.Count; i++)
                    {
                        dataRow[i + 1] = m_lstData[i];
                    }
                }

                dataTable.Rows.Add(dataRow);
            }

            int intSkipEndingDataRows = m_intSkipEndingDataRows;
            while (intSkipEndingDataRows-- > 0 && dataTable.Rows.Count > 0)
            {
                dataTable.Rows.RemoveAt(dataTable.Rows.Count - 1);
            }

            dataTable.EndLoadData();
            return dataTable;
        }

        public List<List<string>> GetRawData()
        {
            List<string> list = new List<string>();
            List<List<string>> list2 = new List<List<string>>();
            int num = 0;
            while (Read())
            {
                if (m_lstColumnNames.Count > num)
                {
                    if (m_blnIncludeFileLineNumber && num < 1)
                    {
                        list.Add("FileLineNumber");
                    }

                    int num2 = num;
                    while (num2 < m_lstColumnNames.Count)
                    {
                        list.Add(m_lstColumnNames[num2]);
                        num2++;
                        num++;
                    }
                }

                if (base.IsCurrentRowEmpty && base.SkipEmptyRows)
                {
                    continue;
                }

                List<string> list3 = new List<string>(list.Count);
                if (m_blnIncludeFileLineNumber)
                {
                    list3.Insert(0, base.FileRowNumber.ToString());
                    for (int i = 0; i < m_lstData.Count; i++)
                    {
                        list3.Add(m_lstData[i]);
                    }
                }
                else
                {
                    list3 = new List<string>(m_lstData);
                }

                list2.Add(list3);
            }

            int intSkipEndingDataRows = m_intSkipEndingDataRows;
            while (intSkipEndingDataRows-- > 0 && list2.Count > 0)
            {
                list2.RemoveAt(list2.Count - 1);
            }

            return list2;
        }

        public override void Load(XmlDocument xmlConfig)
        {
            base.Load(xmlConfig);
            m_blnIncludeFileLineNumber = false;
            m_intSkipEndingDataRows = 0;
            XmlElement xmlElement = xmlConfig.DocumentElement["IncludeFileLineNumber"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                IncludeFileLineNumber = Convert.ToBoolean(xmlElement.InnerText);
            }

            xmlElement = xmlConfig.DocumentElement["SkipEndingDataRows"];
            if (xmlElement != null && xmlElement.InnerText != null)
            {
                SkipEndingDataRows = Convert.ToInt32(xmlElement.InnerText);
            }
        }

        public override XmlDocument Save()
        {
            XmlDocument xmlDocument = base.Save();
            XmlElement xmlElement = xmlDocument.CreateElement("IncludeFileLineNumber");
            xmlElement.InnerText = IncludeFileLineNumber.ToString();
            xmlDocument.DocumentElement.AppendChild(xmlElement);
            xmlElement = xmlDocument.CreateElement("SkipEndingDataRows");
            xmlElement.InnerText = m_intSkipEndingDataRows.ToString();
            xmlDocument.DocumentElement.AppendChild(xmlElement);
            return xmlDocument;
        }
    }

}
