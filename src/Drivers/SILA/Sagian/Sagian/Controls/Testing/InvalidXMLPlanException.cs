
// Type: Sagian.Controls.Testing.InvalidXMLPlanException




using Sagian.TestingFramework;
using System;
using System.Xml;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class InvalidXMLPlanException : Exception
  {
    private XmlNode Node = (XmlNode) null;

    public InvalidXMLPlanException(string description, params object[] args)
      : base(string.Format(description, args))
    {
    }

    public InvalidXMLPlanException(XmlNode node, string description, params object[] args)
      : base(node.OuterXml + ": " + string.Format(description, args))
    {
      this.Node = node;
    }
  }
}
