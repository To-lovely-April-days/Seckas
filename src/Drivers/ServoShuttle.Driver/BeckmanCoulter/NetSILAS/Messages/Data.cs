
using System.Xml.Linq;

namespace BeckmanCoulter.NetSILAS.Messages
{
  public class Data : XElement
  {
    public Data()
      : base((XName) nameof (Data))
    {
    }

    public Data(XElement element)
      : base(element)
    {
    }

    public string Name
    {
      get
      {
        XAttribute content = this.Attribute((XName) "name");
        if (content == null)
        {
          content = new XAttribute((XName) "name", (object) "NoName");
          this.Add((object) content);
        }
        return content.Value;
      }
      set
      {
        XAttribute xattribute = this.Attribute((XName) "name");
        if (xattribute == null)
          this.Add((object) new XAttribute((XName) "name", (object) value));
        else
          xattribute.Value = value;
      }
    }

    public new string Value
    {
      get => base.Value;
      set => this.SetValue((object) new XCData(value));
    }
  }
}
