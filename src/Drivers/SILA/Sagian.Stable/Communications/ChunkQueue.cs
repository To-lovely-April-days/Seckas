// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.ChunkQueue
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;

namespace Sagian.Stable.Communications
{
  [Owner("Chris Payne")]
  public class ChunkQueue
  {
    private Chunk Head;
    private Chunk Tail;
    private QueueHandler Notify;
    private bool Locked;

    public ChunkQueue(QueueHandler notify)
    {
      this.Head = (Chunk) null;
      this.Tail = (Chunk) null;
      this.Notify = notify;
      this.Locked = false;
    }

    public void Enqueue(byte data)
    {
      lock (this)
      {
        if (this.Tail == (this.Locked ? this.Head : (Chunk) null) || this.Tail.Full)
        {
          Chunk chunk = new Chunk();
          if (this.Tail != null)
          {
            this.Tail.Next = chunk;
          }
          else
          {
            this.Head = chunk;
            this.Notify();
          }
          this.Tail = chunk;
        }
        this.Tail.Add(data);
      }
    }

    public void Enqueue(byte[] data, uint length)
    {
      lock (this)
      {
        if (length == 0U)
          return;
        Chunk chunk = new Chunk(data, length);
        if (this.Tail != null)
        {
          this.Tail.Next = chunk;
        }
        else
        {
          this.Head = chunk;
          this.Notify();
        }
        this.Tail = chunk;
      }
    }

    public byte[] Peek(out uint length)
    {
      lock (this)
      {
        byte[] numArray;
        if (this.Head != null)
        {
          this.Locked = true;
          numArray = this.Head.Buffer;
          length = this.Head.Length;
        }
        else
        {
          numArray = (byte[]) null;
          length = 0U;
        }
        return numArray;
      }
    }

    public byte[] Dequeue(out uint length)
    {
      //lock (this)
      //{
        byte[] numArray;
        if (this.Head != null)
        {
          numArray = this.Head.Buffer;
          length = this.Head.Length;
          this.Head = this.Head.Next;
          this.Locked = false;
          if (this.Head == null)
            this.Tail = (Chunk) null;
          else
            this.Notify();
        }
        else
        {
          numArray = (byte[]) null;
          length = 0U;
        }
        return numArray;
      //}
    }

    public void Clear()
    {
      lock (this)
      {
        this.Head = this.Tail = (Chunk) null;
        this.Locked = false;
      }
    }

    public uint Length
    {
      get
      {
        lock (this)
        {
          uint length = 0;
          for (Chunk chunk = this.Head; chunk != null; chunk = chunk.Next)
            length += chunk.Length;
          return length;
        }
      }
    }
  }
}
