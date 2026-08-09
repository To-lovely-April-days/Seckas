// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.TransportProtocolBase
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;

namespace Sagian.Stable.Communications
{
  [Owner("Chris Payne")]
  public abstract class TransportProtocolBase
  {
    private const byte ESC = 224;
    private const byte SYNC = 225;
    private const byte ESC_SYNC = 1;
    private const int NO_TIMEOUT = 2147483647;
    private const int MAX_APPLICATION_DATA_SIZE = 32766;
    private TransportProtocolBase.MessageQueue m_messages;
    private byte m_output_seqno;
    private long m_timeout_time;
    private long m_timeout_interval;
    private int m_retry_count;
    private byte[] m_input_buf;
    private int m_input_pos;
    private int m_input_len;
    private ushort m_input_crc;
    private TransportProtocolBase.State m_input_state;
    private TransportProtocolBase.State m_input_decode;
    private byte m_input_seqno;

    private static byte next_seqno(ref byte seqno)
    {
      if (++seqno > (byte) 127)
        seqno = (byte) 1;
      return seqno;
    }

    private static int unescaped(TransportProtocolBase obj, byte b)
    {
      switch (b)
      {
        case 224:
          obj.m_input_state = new TransportProtocolBase.State(TransportProtocolBase.escaped);
          return 0;
        case 225:
          obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_len1);
          return 0;
        default:
          return obj.m_input_decode(obj, b);
      }
    }

    private static int escaped(TransportProtocolBase obj, byte b)
    {
      obj.m_input_state = new TransportProtocolBase.State(TransportProtocolBase.unescaped);
      switch (b)
      {
        case 1:
          return obj.m_input_decode(obj, (byte) 225);
        case 225:
          obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_len1);
          return 0;
        default:
          return obj.m_input_decode(obj, b);
      }
    }

    private static int decode_ignore(TransportProtocolBase obj, byte b) => 0;

    private static int decode_len1(TransportProtocolBase obj, byte b)
    {
      obj.m_input_pos = 0;
      obj.m_input_crc = ushort.MaxValue;
      if (((int) b & 128) > 0)
      {
        obj.m_input_len = ((int) b & (int) sbyte.MaxValue) << 8;
        obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_len2);
      }
      else
      {
        obj.m_input_len = (int) b;
        if (obj.m_input_len > 0)
        {
          obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_data);
          obj.m_input_buf = new byte[obj.m_input_len + 1];
        }
        else
          obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_crc1);
      }
      return 0;
    }

    private static int decode_len2(TransportProtocolBase obj, byte b)
    {
      obj.m_input_len |= (int) b;
      if (obj.m_input_len > 0)
      {
        obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_data);
        obj.m_input_buf = new byte[obj.m_input_len + 1];
      }
      else
        obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_crc1);
      return 0;
    }

    private static int decode_data(TransportProtocolBase obj, byte b)
    {
      obj.m_input_buf[obj.m_input_pos++] = b;
      obj.m_input_crc = CRC.crc16(obj.m_input_crc, b);
      if (obj.m_input_pos == obj.m_input_len)
        obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_crc1);
      return 0;
    }

    private static int decode_crc1(TransportProtocolBase obj, byte b)
    {
      obj.m_input_crc = CRC.crc16(obj.m_input_crc, b);
      obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_crc2);
      return 0;
    }

    private static int decode_crc2(TransportProtocolBase obj, byte b)
    {
      obj.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_ignore);
      if (CRC.crc16(obj.m_input_crc, b) != (ushort) 0)
        return 0;
      obj.m_input_buf[obj.m_input_pos] = (byte) 0;
      obj.ReceivePacket();
      return 1;
    }

    protected TransportProtocolBase()
    {
      this.m_messages = new TransportProtocolBase.MessageQueue();
      this.m_output_seqno = (byte) 0;
      this.m_input_buf = new byte[257];
      this.m_input_state = new TransportProtocolBase.State(TransportProtocolBase.unescaped);
      this.m_input_decode = new TransportProtocolBase.State(TransportProtocolBase.decode_ignore);
      this.m_input_seqno = (byte) 0;
    }

    protected abstract void SerialSend(byte b);

    protected abstract long ClockTime();

    protected abstract long MaxTimeout();

    protected abstract int MaxRetryCount();

    protected abstract long TimeToSerialEmpty();

    protected abstract long InitialTimeout();

    protected void OutputCommit(TransportProtocolBase.Message msg)
    {
      if (msg.Length > 32766)
        throw new Exception(string.Format("Application data message is too large to send.  The limit is {0}.", (object) 32766));
      this.m_messages.Enqueue(msg);
      if (this.m_messages.Count != 1)
        return;
      this.SendMessage();
    }

    protected void OutputReset()
    {
      this.m_output_seqno = (byte) 0;
      this.m_messages.Clear();
    }

    protected void OutputDeq()
    {
      if (this.m_messages.Count <= 0)
        return;
      this.m_messages.Dequeue();
      if (this.m_messages.Count > 0)
        this.SendMessage();
    }

    protected int SerialReceive(byte b) => this.m_input_state(this, b);

    protected virtual void ReceivePacket()
    {
      if (this.m_input_len <= 0)
        return;
      byte num = this.m_input_buf[0];
      if (((int) num & 128) > 0)
      {
        if (this.m_messages.Count > 0 && (int) this.m_messages.Peek().SeqNo == ((int) num & (int) sbyte.MaxValue))
        {
          if (num != (byte) 128)
          {
            TransportProtocolBase.Message message = this.m_messages.Peek();
            this.DoPacketAcked(message.Data, message.Length);
          }
          this.OutputDeq();
        }
      }
      else
      {
        TransportProtocolBase.Message msg = new TransportProtocolBase.Message(0);
        msg.SeqNo = (byte) ((uint) num | 128U);
        if (num == (byte) 0)
        {
          this.m_input_seqno = (byte) 0;
          this.SendPacket(msg);
        }
        else if ((int) num == (int) this.m_input_seqno)
        {
          this.SendPacket(msg);
        }
        else
        {
          this.m_input_seqno = num;
          this.SendPacket(msg);
          byte[] numArray = new byte[this.m_input_len - 1];
          Array.Copy((Array) this.m_input_buf, 1, (Array) numArray, 0, numArray.Length);
          this.DoPacketReceived(numArray, numArray.Length);
        }
      }
    }

    protected void SendByte(byte b)
    {
      switch (b)
      {
        case 224:
          this.SerialSend((byte) 224);
          this.SerialSend((byte) 224);
          break;
        case 225:
          this.SerialSend((byte) 224);
          this.SerialSend((byte) 1);
          break;
        default:
          this.SerialSend(b);
          break;
      }
    }

    protected void SendPacket(TransportProtocolBase.Message msg)
    {
      int b = msg.Length + 1;
      this.SerialSend((byte) 225);
      if (b > (int) sbyte.MaxValue)
      {
        this.SendByte((byte) (b >> 8 & (int) sbyte.MaxValue | 128));
        this.SendByte((byte) (b & (int) byte.MaxValue));
      }
      else
        this.SendByte((byte) b);
      ushort maxValue = ushort.MaxValue;
      this.SendByte(msg.SeqNo);
      ushort crc = CRC.crc16(maxValue, msg.SeqNo);
      for (int index = 0; index < msg.Length; ++index)
      {
        byte num = msg.Data[index];
        this.SendByte(num);
        crc = CRC.crc16(crc, num);
      }
      this.SendByte((byte) ((uint) crc & (uint) byte.MaxValue));
      this.SendByte((byte) ((uint) crc >> 8));
    }

    protected void SendMessage()
    {
      TransportProtocolBase.Message msg;
      if (this.m_output_seqno == (byte) 0)
      {
        msg = new TransportProtocolBase.Message(0);
        this.m_messages.Insert(msg);
        this.m_output_seqno = (byte) 1;
      }
      else
      {
        msg = this.m_messages.Peek();
        msg.SeqNo = this.m_output_seqno;
        int num = (int) TransportProtocolBase.next_seqno(ref this.m_output_seqno);
      }
      this.SendPacket(msg);
      this.m_timeout_time = this.ClockTime() + this.TimeToSerialEmpty() + (this.m_timeout_interval = this.InitialTimeout());
      this.m_retry_count = 0;
    }

    protected void ProcessTimeout()
    {
      if (this.m_messages.Count <= 0 || this.ClockTime() <= this.m_timeout_time)
        return;
      TransportProtocolBase.Message msg = this.m_messages.Peek();
      if (this.m_retry_count < this.MaxRetryCount())
      {
        this.SendPacket(msg);
        this.m_timeout_interval *= 2L;
        long num = this.MaxTimeout();
        if (this.m_timeout_interval > num)
          this.m_timeout_interval = num;
        this.m_timeout_time = this.ClockTime() + this.TimeToSerialEmpty() + this.m_timeout_interval;
        ++this.m_retry_count;
      }
      else
      {
        if (msg.SeqNo != (byte) 0)
          this.DoPacketTimedOut(msg.Data, msg.Length);
        this.OutputDeq();
      }
    }

    public event PacketEventHandler PacketReceived;

    protected virtual void OnPacketReceived(PacketEventArgs e)
    {
      if (this.PacketReceived == null)
        return;
      this.PacketReceived((object) this, e);
    }

    protected internal void DoPacketReceived(byte[] data, int length) => this.OnPacketReceived(new PacketEventArgs(data, length));

    public event PacketEventHandler PacketTimedOut;

    protected virtual void OnPacketTimedOut(PacketEventArgs e)
    {
      if (this.PacketTimedOut == null)
        return;
      this.PacketTimedOut((object) this, e);
    }

    protected internal void DoPacketTimedOut(byte[] data, int length) => this.OnPacketTimedOut(new PacketEventArgs(data, length));

    public event PacketEventHandler PacketAcked;

    protected virtual void OnPacketAcked(PacketEventArgs e)
    {
      if (this.PacketAcked == null)
        return;
      this.PacketAcked((object) this, e);
    }

    protected internal void DoPacketAcked(byte[] data, int length) => this.OnPacketAcked(new PacketEventArgs(data, length));

    public class Message
    {
      private byte[] m_buf;
      private int m_len;
      private byte m_seqno;

      public Message(int len)
      {
        this.m_len = len;
        this.m_buf = new byte[this.m_len];
        this.m_seqno = (byte) 0;
      }

      public byte SeqNo
      {
        get => this.m_seqno;
        set => this.m_seqno = value;
      }

      public byte[] Data
      {
        get => this.m_buf;
        set => this.m_buf = value;
      }

      public int Length => this.m_len;
    }

    public class MessageQueue
    {
      private ArrayList m_List;

      public MessageQueue() => this.m_List = new ArrayList();

      public TransportProtocolBase.Message Peek() => (TransportProtocolBase.Message) this.m_List[0];

      public TransportProtocolBase.Message Dequeue()
      {
        TransportProtocolBase.Message message = this.Peek();
        this.m_List.RemoveAt(0);
        return message;
      }

      public void Enqueue(TransportProtocolBase.Message msg) => this.m_List.Add((object) msg);

      public void Insert(TransportProtocolBase.Message msg) => this.m_List.Insert(0, (object) msg);

      public void Clear() => this.m_List.Clear();

      public int Count => this.m_List.Count;
    }

    private delegate int State(TransportProtocolBase obj, byte b);
  }
}
