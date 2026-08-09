 

using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Globalization;
using System.Xml;

namespace Sagian.IO
{
  [Owner("Chris Frolik")]
  [Tested]
  public class XmlUtils
  {
    public static bool ChildElementExists(XmlElement parent, string childName) => XmlUtils.ChildElementExists(parent, childName, false);

    public static bool ChildElementExists(XmlElement parent, string childName, bool ignoreCase)
    {
      foreach (XmlNode childNode in parent.ChildNodes)
      {
        if (childNode is XmlElement && string.Compare(childNode.LocalName, childName, ignoreCase) == 0)
          return true;
      }
      return false;
    }

    public static bool ParseBooleanElement(XmlElement elem, string childName, bool defaultValue)
    {
      if (elem[childName] == null)
        return defaultValue;
      try
      {
        return Convert.ToBoolean(elem[childName].InnerText);
      }
      catch
      {
        return defaultValue;
      }
    }

    public static string ParseStringElement(XmlElement elem, string name, string defaultValue) => elem[name] != null ? elem[name].InnerText : defaultValue;

    public static double ParseDoubleElement(XmlElement elem, string name, double defaultValue)
    {
      double result;
      return elem[name] != null && double.TryParse(elem[name].InnerText, NumberStyles.Float, (IFormatProvider) null, out result) ? result : defaultValue;
    }

    public static int ParseIntegerElement(XmlElement elem, string name, int defaultValue)
    {
      double result;
      return elem[name] != null && double.TryParse(elem[name].InnerText, NumberStyles.Integer, (IFormatProvider) null, out result) ? (int) result : defaultValue;
    }

    public static bool ParseBooleanAttribute(XmlElement elem, string name, bool defaultValue)
    {
      if (elem.Attributes[name] == null)
        return defaultValue;
      try
      {
        return Convert.ToBoolean(elem.Attributes[name].Value);
      }
      catch
      {
        return defaultValue;
      }
    }

    public static string ParseStringAttribute(XmlElement elem, string name, string defaultValue) => elem.Attributes[name] != null ? elem.Attributes[name].Value : defaultValue;

    public static double ParseDoubleAttribute(XmlElement elem, string name, double defaultValue)
    {
      double result;
      return elem.Attributes[name] != null && double.TryParse(elem.Attributes[name].Value, NumberStyles.Float, (IFormatProvider) null, out result) ? result : defaultValue;
    }

    public static int ParseIntegerAttribute(XmlElement elem, string name, int defaultValue)
    {
      double result;
      return elem.Attributes[name] != null && double.TryParse(elem.Attributes[name].Value, NumberStyles.Integer, (IFormatProvider) null, out result) ? (int) result : defaultValue;
    }

    public static void AppendAttribute(XmlElement elem, string attrName, string attrValue)
    {
      XmlAttribute attribute = elem.OwnerDocument.CreateAttribute(attrName);
      attribute.Value = attrValue;
      elem.Attributes.Append(attribute);
    }

    public static void AppendElement(XmlElement elem, string newName, string newValue)
    {
      XmlElement element = elem.OwnerDocument.CreateElement(newName);
      element.InnerText = newValue;
      elem.AppendChild((XmlNode) element);
    }

    public static IList GetChildElements(XmlElement parent, string name, bool ignoreCase)
    {
      ArrayList childElements = new ArrayList();
      foreach (XmlNode childNode in parent.ChildNodes)
      {
        if (childNode is XmlElement && string.Compare(childNode.LocalName, name, ignoreCase) == 0)
          childElements.Add((object) childNode);
      }
      return (IList) childElements;
    }

    public static XmlElement GetFirstChildElement(
      XmlElement parent,
      string name,
      bool ignoreCase)
    {
      foreach (XmlNode childNode in parent.ChildNodes)
      {
        if (childNode is XmlElement && string.Compare(childNode.LocalName, name, ignoreCase) == 0)
          return (XmlElement) childNode;
      }
      return (XmlElement) null;
    }

    private class Testing : TestSet
    {
      public void TestParseMethods()
      {
        string xml = "\r\n<root>\r\n  <string>this is just a string</string>\r\n\r\n  <good_int>5</good_int>\r\n  <bad_int>This is not an integer.</bad_int>\r\n\r\n  <good_double>4.2</good_double>\r\n  <bad_double>This is not a double.</bad_double>\r\n\r\n  <good_boolean>True</good_boolean>\r\n  <bad_boolean>This is not a boolean.</bad_boolean>\r\n\r\n  <elem\r\n    int_attr=\"42\"\r\n    double_attr=\"16.0\"\r\n    bool_attr=\"True\"\r\n  />\r\n</root>\r\n          ";
        XmlDocument xmlDocument = new XmlDocument();
        xmlDocument.LoadXml(xml);
        TestSet.Assert(XmlUtils.ParseStringElement(xmlDocument.DocumentElement, "string", "") == "this is just a string");
        TestSet.Assert(XmlUtils.ParseIntegerElement(xmlDocument.DocumentElement, "good_int", 0) == 5);
        TestSet.Assert(XmlUtils.ParseIntegerElement(xmlDocument.DocumentElement, "bad_int", -1) == -1);
        TestSet.Assert(XmlUtils.ParseDoubleElement(xmlDocument.DocumentElement, "good_double", 0.0) == 4.2);
        TestSet.Assert(XmlUtils.ParseDoubleElement(xmlDocument.DocumentElement, "bad_double", -1.0) == -1.0);
        TestSet.Assert(XmlUtils.ParseBooleanElement(xmlDocument.DocumentElement, "good_boolean", false));
        TestSet.Assert(XmlUtils.ParseBooleanElement(xmlDocument.DocumentElement, "bad_boolean", true));
        TestSet.Assert(XmlUtils.ParseIntegerAttribute(xmlDocument.DocumentElement["elem"], "int_attr", 0) == 42);
        TestSet.Assert(XmlUtils.ParseDoubleAttribute(xmlDocument.DocumentElement["elem"], "double_attr", 0.0) == 16.0);
        TestSet.Assert(XmlUtils.ParseStringAttribute(xmlDocument.DocumentElement["elem"], "int_attr", "") == "42");
        TestSet.Assert(XmlUtils.ParseBooleanAttribute(xmlDocument.DocumentElement["elem"], "bool_attr", false));
        TestSet.Assert(XmlUtils.ChildElementExists(xmlDocument.DocumentElement, "elem"));
        TestSet.Assert(!XmlUtils.ChildElementExists(xmlDocument.DocumentElement, "elem2"));
        TestSet.Assert(XmlUtils.GetChildElements(xmlDocument.DocumentElement, "Good_Int", true).Count == 1);
        TestSet.Assert(XmlUtils.GetChildElements(xmlDocument.DocumentElement, "Good_Int", false).Count == 0);
      }
    }
  }
}
