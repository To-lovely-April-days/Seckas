

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace BeckmanCoulter.NetSILAS.Messages
{
  public class Message : XElement
  {
    public Message()
      : base((XName) nameof (Message))
    {
    }

    public Message(XElement other)
      : this(other, false)
    {
    }

    public Message(XElement other, bool maintainParent)
      : base(other)
    {
      if (!maintainParent)
        return;
      if (other.Name != (XName) nameof (Message) || other.Attribute((XName) "name") == null)
        throw new ArgumentException("To create a Message from an XML element, the XML element must start with a valid <Message> tag.");
      if (other.Parent == null || other.Attribute((XName) "name") == null)
        return;
      other.Parent.Elements((XName) nameof (Message)).Where<XElement>((Func<XElement, bool>) (msg => msg.Attribute((XName) "name").Value == other.Attribute((XName) "name").Value)).FirstOrDefault<XElement>()?.ReplaceWith((object) this);
    }

    public Message Merge(Message source)
    {
      foreach (Message message in source.Messages)
        this.SetMessage(message.Name, message);
      foreach (Data data in source.Values)
        this.SetValue(data.Name, data.Value);
      return this;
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

    public IEnumerable<Message> Messages => (this.Elements((XName) nameof (Message)) ?? (IEnumerable<XElement>) new List<XElement>()).Select<XElement, Message>((Func<XElement, Message>) (msg => new Message(msg)));

    public IEnumerable<Data> Values => (this.Elements((XName) "Data") ?? (IEnumerable<XElement>) new List<XElement>()).Select<XElement, Data>((Func<XElement, Data>) (val => new Data(val)));

    public bool MessageExists(string key) => this.Elements((XName) nameof (Message)).Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).Count<XElement>() > 0;

    public bool ValueExists(string key) => this.Elements((XName) "Data").Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).Count<XElement>() > 0;

    public XElement SetMessage(string key, Message message) => this.SetMessage(key, message, false);

    public XElement SetMessage(string key, Message message, bool maintainParent)
    {
      Message content = message.Parent == null || maintainParent ? message : new Message((XElement) message, false);
      try
      {
        XElement xelement = this.Elements((XName) nameof (Message)).Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>();
        if (xelement == null)
        {
          content.SetAttributeValue((XName) "name", (object) key);
          this.Add((object) content);
        }
        else
        {
          xelement.ReplaceWith((object) content);
          content.SetAttributeValue((XName) "name", (object) key);
          xelement = (XElement) content;
        }
        return xelement;
      }
      catch
      {
        return (XElement) null;
      }
    }

    public XElement SetValue(string key, string value)
    {
      XElement content;
      try
      {
        content = this.Elements((XName) "Data").Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>();
        if (content == null)
        {
          content = new XElement((XName) "Data", (object) new XAttribute((XName) "name", (object) key));
          this.Add((object) content);
        }
        content.RemoveNodes();
        content.Add((object) new XCData(value));
      }
      catch
      {
        return (XElement) null;
      }
      return content;
    }

    public XElement GetMessage(string key)
    {
      try
      {
        return this.Elements((XName) nameof (Message)).Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>();
      }
      catch (Exception ex)
      {
        return (XElement) null;
      }
    }

    public MessageType GetTypedMessage<MessageType>(string key) where MessageType : Message, new()
    {
      XElement message = this.GetMessage(key);
      MessageType typedMessage = new MessageType();
      typedMessage.ReplaceWith((object) message);
      return typedMessage;
    }

    public string GetValue(string key)
    {
      try
      {
        XElement xelement = this.Elements((XName) "Data").Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>();
        return xelement != null ? xelement.Value : "";
      }
      catch (Exception ex)
      {
        return "";
      }
    }

    public bool HasMessage(string key)
    {
      try
      {
        return this.Elements((XName) nameof (Message)).Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>() != null;
      }
      catch (Exception ex)
      {
        return false;
      }
    }

    public bool HasValue(string key)
    {
      try
      {
        return this.Elements((XName) "Data").Where<XElement>((Func<XElement, bool>) (e => (e.Attribute((XName) "name") ?? new XAttribute((XName) "name", (object) "")).Value.Equals(key, StringComparison.CurrentCultureIgnoreCase))).LastOrDefault<XElement>() != null;
      }
      catch (Exception ex)
      {
        return false;
      }
    }
  }
}
