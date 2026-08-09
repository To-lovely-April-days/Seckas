
// Type: Sagian.Controls.Testing.XMLUtilities




using Sagian.TestingFramework;
using System.Xml;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class XMLUtilities
  {
    public static string ParseString(XmlElement element, string tagName) => XMLUtilities.ParseString(element, tagName, string.Empty);

    public static string ParseString(XmlElement element, string tagName, string defaultValue) => element[tagName] == null ? defaultValue : element[tagName].InnerText;

    public static string ParseAttribute(XmlNode node, string attrName, string defaultValue) => node.Attributes[attrName] == null ? defaultValue : node.Attributes[attrName].Value;
  }
}
