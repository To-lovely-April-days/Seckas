
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Xml.Linq;

namespace BeckmanCoulter.NetSILAS.Messages
{
  public class MessageList<T> : 
    XMLStructuredMessage,
    IList<T>,
    ICollection<T>,
    IEnumerable<T>,
    IList,
    ICollection,
    IEnumerable,
    INotifyPropertyChanged,
    INotifyCollectionChanged
    where T : XMLStructuredMessage, new()
  {
    protected List<T> internalList;
    private object _syncRoot = new object();

    public MessageList() => this.internalList = new List<T>();

    public MessageList(Message message)
      : base(message)
    {
      this.internalList = new List<T>();
      this.OnMessageChanged((Message) null);
    }

    public MessageList(IEnumerable<T> collection) => this.Initialize(collection);

    public MessageList(IEnumerable<T> collection, Message message)
      : base(message)
    {
      this.Initialize(collection);
      this.OnMessageChanged((Message) null);
    }

    private void Initialize(IEnumerable<T> collection)
    {
      this.internalList = new List<T>();
      foreach (T obj in collection)
        this.Add(obj);
    }

    protected override void OnMessageChanged(Message oldMessage)
    {
      int num = 0;
      List<T> objList1 = new List<T>();
      Dictionary<int, Message> dictionary = new Dictionary<int, Message>();
      base.OnMessageChanged(oldMessage);
      List<T> objList2 = new List<T>((IEnumerable<T>) this.internalList);
      this.internalList.Clear();
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
      foreach (var data in this.Message.Elements((XName) "Message").Where<XElement>((Func<XElement, bool>) (msg => msg.Attribute((XName) "name") != null)).OrderBy<XElement, string>((Func<XElement, string>) (msg => msg.Attribute((XName) "name").Value)).Select(msg => new
      {
        Index = msg.Attribute((XName) "name").Value,
        Message = msg
      }).ToList())
      {
        this.Add(new T()
        {
          Message = new Message(data.Message, true)
          {
            Name = num.ToString()
          }
        });
        ++num;
      }
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    public virtual IEnumerator<T> GetEnumerator() => (IEnumerator<T>) this.internalList.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

    public virtual void Add(T item)
    {
      this.internalList.Add(item);
      int index = this.internalList.IndexOf(item);
      this.Message.SetMessage(index.ToString(), (Message) (XMLStructuredMessage) item, true);
      this.UpdateIndexes();
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, (object) item, index));
    }

    public virtual void Clear()
    {
      List<T> objList = new List<T>((IEnumerable<T>) this.internalList);
      this.internalList.Clear();
      this.Message.RemoveNodes();
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    public virtual bool Contains(T item) => this.internalList.Contains(item);

    public virtual void CopyTo(T[] array, int arrayIndex)
    {
      int index1 = arrayIndex;
      int index2 = 0;
      while (index2 < array.Length)
      {
        array[index2] = this.internalList[index1];
        ++index2;
        ++index1;
      }
    }

    public virtual bool Remove(T item)
    {
      int index = this.IndexOf(item);
      if (index < 0)
        return false;
      foreach (XNode xnode in this.Message.Elements((XName) "Message").Where<XElement>((Func<XElement, bool>) (msg => msg.Attribute((XName) "name") != null && msg.Attribute((XName) "name").Value == this.internalList[index].Message.Name)))
        xnode.Remove();
      this.internalList.Remove(item);
      this.UpdateIndexes();
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, (object) item, index));
      return true;
    }

    protected virtual void UpdateIndexes()
    {
      for (int index = 0; index < this.internalList.Count; ++index)
      {
        if ((object) this.internalList[index] != null)
          this.internalList[index].Message.Name = index.ToString();
      }
    }

    public virtual int Count => this.internalList.Count;

    public virtual bool IsReadOnly => false;

    public virtual int IndexOf(T item) => this.internalList.IndexOf(item);

    public virtual void Insert(int index, T item)
    {
      this.internalList.Insert(index, default (T));
      this.UpdateIndexes();
      this[index] = item;
      this.UpdateIndexes();
    }

    public virtual void RemoveAt(int index)
    {
      T changedItem = this.internalList[index];
      this.internalList.RemoveAt(index);
      this.UpdateIndexes();
      this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, (object) changedItem, index));
    }

    public virtual T this[int index]
    {
      get => this.internalList[index];
      set
      {
        bool flag = this.internalList.Count > index && (object) this.internalList[index] != null;
        T oldItem = default (T);
        if (flag)
        {
          oldItem = this.internalList[index];
          oldItem?.Message.Remove();
        }
        this.internalList[index] = value;
        this.Message.SetMessage(index.ToString(), (Message) (XMLStructuredMessage) value, true);
        this.UpdateIndexes();
        if (flag)
          this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, (object) value, (object) oldItem, index));
        else
          this.FireCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, (object) value, index));
      }
    }

    public event NotifyCollectionChangedEventHandler CollectionChanged;

    protected void FireCollectionChanged(NotifyCollectionChangedEventArgs args)
    {
      if (this.CollectionChanged == null)
        return;
      this.CollectionChanged((object) this, args);
    }

    public int Add(object value)
    {
      this.Add(value as T);
      return this.IndexOf(value);
    }

    public bool Contains(object value) => this.Contains(value as T);

    public int IndexOf(object value) => this.IndexOf(value as T);

    public void Insert(int index, object value) => this.Insert(index, value as T);

    public bool IsFixedSize => false;

    public void Remove(object value) => this.Remove(value as T);

    object IList.this[int index]
    {
      get => (object) this[index];
      set => this[index] = value as T;
    }

    public void CopyTo(Array array, int index)
    {
      for (int index1 = index; index1 < index + this.Count; ++index1)
        array.SetValue((object) this[index1 - index], index1);
    }

    public bool IsSynchronized => false;

    public object SyncRoot => this._syncRoot;
  }
}
