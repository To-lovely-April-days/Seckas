
using System.ComponentModel;

namespace BeckmanCoulter.NetSILAS.Messages
{
  public class XMLStructuredMessage : INotifyPropertyChanged
  {
    internal Message _Message;

    public virtual Message Message
    {
      get => this._Message;
      set
      {
        Message message = this._Message;
        this._Message = value;
        this.OnMessageChanged(message);
      }
    }

    public XMLStructuredMessage() => this._Message = new Message();

    public XMLStructuredMessage(Message msg) => this._Message = msg;

    public virtual T As<T>() where T : XMLStructuredMessage, new() => new T()
    {
      Message = this.Message
    };

    protected virtual void OnMessageChanged(Message oldMessage)
    {
    }

    public static implicit operator Message(XMLStructuredMessage msg) => msg.OnCastToMessage();

    protected virtual Message OnCastToMessage() => this.Message;

    public event PropertyChangedEventHandler PropertyChanged;

    protected void FirePropertyChanged(string propName)
    {
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs(propName));
    }
  }
}
