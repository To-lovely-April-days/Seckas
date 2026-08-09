using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Iomics.Centrifuge.Driver
{
    class XMLDispatchCmd
    {
        private XmlDocument xmldoc;

        public XMLDispatchCmd(string AText="")
        {
            xmldoc = new XmlDocument();
            if (AText == "")
            {
                xmldoc.InnerXml = "<DispatchCmd><strNodeName>PipArm1_ZMotor1</strNodeName><strCmdName>Init</strCmdName><lpCmdArgs></lpCmdArgs></DispatchCmd>";
            }
            else
            {
                xmldoc.InnerXml = AText;
            }
        }

        public string NodeName
        {
            get
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strNodeName");

                if (xmlNode == null)
                    return xmlDispatchCmd.Attributes.GetNamedItem("strNodeName").Value;
                return xmlNode.InnerText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strNodeName");
                if (xmlNode == null)
                {
                    xmlDispatchCmd.Attributes.GetNamedItem("strNodeName").Value = value;
                    return;
                }
                xmlNode.InnerText=value;
            }
        }

        public string CmdName
        {
            get
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strCmdName");
                if (xmlNode == null)
                    return xmlDispatchCmd.Attributes.GetNamedItem("strCmdName").Value;

                return xmlNode.InnerText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strCmdName");
                if (xmlNode == null)
                {
                    xmlDispatchCmd.Attributes.GetNamedItem("strCmdName").Value = value;
                    return;
                }
                xmlNode.InnerText = value;
            }
        }

        public string CmdArgs
        {
            get
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("lpCmdArgs");

                return xmlNode.InnerXml;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("DispatchCmd");
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("lpCmdArgs");

                xmlNode.InnerXml = value;
            }
        }

        public string toXmlText
        {
            get
            {
                return xmldoc.InnerXml;
            }
        }
    }

    class XMLResult
    {
        private XmlDocument xmldoc;

        public XMLResult(string AText="")
        {
            xmldoc = new XmlDocument();
            if (AText == "")
            {
                xmldoc.InnerXml = "<Result><bCallResult>True</bCallResult><nRetValue>1</nRetValue><nErrorCode>0</nErrorCode><strErrorText></strErrorText><lpRetInfo></lpRetInfo></Result>";
            }
            else
            {
                xmldoc.InnerXml = AText;
            }
        }

        public bool CallResult
        {
            get
            {
                string sText="";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("bCallResult");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("bCallResult").Value;
                    }
                }
                if (sText != "")
                {
                    return Convert.ToBoolean(sText);
                }
                else
                    return false;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("Result");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("bCallResult");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("bCallResult");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public int RetValue
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nRetValue");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("nRetValue").Value;
                    }
                }
                if (sText != "")
                {
                    //if (sText.Contains("."))
                    //{
                    //    double temp =double.Parse(sText)*1000;
                    //    sText=temp.ToString();
                    //}
                    return Convert.ToInt32(sText);
                }
                else
                    return 0;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("Result");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nRetValue");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("RetValue");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public int ErrorCode
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nErrorCode");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("nErrorCode").Value;
                    }
                }
                if (sText != "")
                {
                    return Convert.ToInt32(sText);
                }
                else
                    return 0;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("Result");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nErrorCode");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("nErrorCode");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public string ErrorText
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strErrorText");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("strErrorText").Value;
                    }
                }
                return sText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("Result");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strErrorText");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("strErrorText");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = value;
            }
        }

        public string RetInfo
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("lpRetInfo");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                }
                return sText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("Result");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("Result");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("lpRetInfo");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("lpRetInfo");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = value;
            }
        }

        public string toXmlText
        {
            get
            {
                return xmldoc.InnerXml;
            }
        }

    }

    class XMLWriteLogArgs
    {
        private XmlDocument xmldoc;

        public XMLWriteLogArgs(string AText = "")
        {
            xmldoc = new XmlDocument();
            if (AText == "")
            {
                xmldoc.InnerXml = "<WriteLogArgs><nLogType>0</nLogType><strLog></strLog></WriteLogArgs>";
            }
            else
            {
                xmldoc.InnerXml = AText;
            }
        }

        public int nLogType
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("WriteLogArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nLogType");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("nLogType").Value;
                    }
                }
                if (sText != "")
                {
                    return Convert.ToInt32(sText);
                }
                else
                    return 0;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("WriteLogArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("WriteLogArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("nLogType");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("nLogType");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public string strLog
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("WriteLogArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strLog");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("strLog").Value;
                    }
                }
                return sText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("WriteLogArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("WriteLogArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strLog");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("strLog");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = value;
            }
        }

        public string toXmlText
        {
            get
            {
                return xmldoc.InnerXml;
            }
        }

    }
    class XMLMessageBoxArgs
    {
        private XmlDocument xmldoc;

        public XMLMessageBoxArgs(string AText = "")
        {
            xmldoc = new XmlDocument();
            if (AText == "")
            {
                xmldoc.InnerXml = "<MessageBoxArgs><lpExInfo><ModuleCommunicationErrorEvent></ModuleCommunicationErrorEvent></lpExInfo></MessageBoxArgs>";
            }
            else
            {
                xmldoc.InnerXml = AText;
            }
        }
        

        public int dwhWnd
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("dwhWnd");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("dwhWnd").Value;
                    }
                }
                if (sText != "")
                {
                    return Convert.ToInt32(sText);
                }
                else
                    return 0;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("MessageBoxArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("dwhWnd");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("dwhWnd");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public int uType
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("uType");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("uType").Value;
                    }
                }
                if (sText != "")
                {
                    return Convert.ToInt32(sText);
                }
                else
                    return 0;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("MessageBoxArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("uType");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("uType");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = Convert.ToString(value);
            }
        }

        public string strText
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strText");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("strText").Value;
                    }
                }
                return sText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("MessageBoxArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strText");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("strText");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = value;
            }
        }

        public string strCaption
        {
            get
            {
                string sText = "";
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd != null)
                {
                    XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strCaption");

                    if (xmlNode != null)
                    {
                        sText = xmlNode.InnerText;
                    }
                    else
                    {
                        sText = xmlDispatchCmd.Attributes.GetNamedItem("strCaption").Value;
                    }
                }
                return sText;
            }
            set
            {
                XmlNode xmlDispatchCmd = xmldoc.SelectSingleNode("MessageBoxArgs");
                if (xmlDispatchCmd == null)
                {
                    xmlDispatchCmd = xmldoc.CreateElement("MessageBoxArgs");
                    xmldoc.AppendChild(xmlDispatchCmd);
                }
                XmlNode xmlNode = xmlDispatchCmd.SelectSingleNode("strCaption");
                if (xmlNode == null)
                {
                    xmlNode = xmldoc.CreateElement("strCaption");
                    xmlDispatchCmd.AppendChild(xmlDispatchCmd);
                }

                xmlNode.InnerText = value;
            }
        }

        public string toXmlText
        {
            get
            {
                return xmldoc.InnerXml;
            }
        }
    }

}
