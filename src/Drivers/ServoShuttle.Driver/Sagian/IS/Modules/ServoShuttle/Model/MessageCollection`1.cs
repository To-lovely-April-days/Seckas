
using BeckmanCoulter.NetSILAS.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Xml.Linq;

namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class MessageCollection<T> : 
    Message,
    INotifyCollectionChanged,
    INotifyPropertyChanged,
    ICollection<T>,
    IEnumerable<T>,
    IEnumerable
    where T : Message, new()
  {
    public event NotifyCollectionChangedEventHandler CollectionChanged;

    public event PropertyChangedEventHandler PropertyChanged;

    public IEnumerator<T> GetEnumerator() => (IEnumerator<T>) new MessageCollection<T>.MessageCollectionEnumerator<T>(this.Messages.GetEnumerator());

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

    public void Add(T item)
    {
      int num = 1;
      IOrderedEnumerable<int> source = this.Messages.Select<Message, int>((Func<Message, int>) (msg => msg.Attribute((XName) "name") != null ? (int) msg.Attribute((XName) "name") : 0)).OrderByDescending<int, int>((Func<int, int>) (k => k));
      if (source.Count<int>() > 0)
        num = source.First<int>() + 1;
      this.SetMessage(num.ToString(), (Message) item);
      if (this.CollectionChanged != null)
        this.CollectionChanged((object) this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, (object) this.GetMessage(num.ToString())));
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs("Count"));
    }

    public void Clear()
    {
      List<Message> changedItems = new List<Message>();
      foreach (Message message in this.Messages)
      {
        changedItems.Add(message);
        T obj = new T();
        obj.Merge(message);
        this.Remove(obj);
      }
      if (this.CollectionChanged != null)
        this.CollectionChanged((object) this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, (IList) changedItems));
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs("Count"));
    }

    public bool Contains(T item) => this.Messages.Where<Message>((Func<Message, bool>) (msg => msg == (object) item)).Count<Message>() > 0;

    public void CopyTo(T[] array, int arrayIndex)
    {
      int num = 0;
      int index = 0;
      foreach (Message message in this.Messages)
      {
        if (num >= arrayIndex)
        {
          T obj = new T();
          obj.Merge(message);
          array[index] = obj;
          ++index;
        }
        ++num;
      }
    }

    public bool Remove(T item)
    {
      List<Message> changedItems = new List<Message>();
      IEnumerable<Message> source = this.Messages.Where<Message>((Func<Message, bool>) (msg => msg == (object) item));
      bool flag = source.Count<Message>() > 0;
      foreach (Message message in source)
      {
        changedItems.Add(message);
        message.Remove();
      }
      if (this.CollectionChanged != null)
        this.CollectionChanged((object) this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, (IList) changedItems));
      if (this.PropertyChanged != null)
        this.PropertyChanged((object) this, new PropertyChangedEventArgs("Count"));
      return flag;
    }

    public int Count => this.Messages.Count<Message>();

    public bool IsReadOnly => false;

    private class MessageCollectionEnumerator<C> : IEnumerator<C>, IDisposable, IEnumerator
      where C : Message, new()
    {
      private IEnumerator<Message> _messages;

      public MessageCollectionEnumerator(IEnumerator<Message> messages) => this._messages = messages;

      public void Dispose()
      {
      }

      public bool MoveNext() => this._messages.MoveNext();

      public void Reset() => this._messages.Reset();

      public C Current
      {
        get
        {
          C current = new C();
          current.Merge(this._messages.Current);
          return current;
        }
      }

      object IEnumerator.Current => (object) this.Current;
    }
  }
}
