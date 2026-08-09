
using Microsoft.Win32;
using Sagian.SILAS2005;
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;

namespace BeckmanCoulter.NetSILAS.Messages
{
  public static class MessageHelper
  {
    private static readonly bool WriteUnicode;

    static MessageHelper()
    {
      using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Beckman Coulter, Inc.\\SILAS", false))
        MessageHelper.WriteUnicode = registryKey != null && (int) registryKey.GetValue("VersionInt", (object) 0) >= 401000;
    }

    public static SILASMessage ToSilas(this XMLStructuredMessage msg) => msg.Message != null ? msg.Message.ToSilas() : throw new ArgumentException("StructuredMessage cannot be converted to SILASMessage without a valid Message object assigned to it.");

    public static SILASMessage ToSilas(this Message msg)
    {
      SILASMessage silas = new SILASMessage();
      foreach (Data data in msg.Values)
        silas[data.Name] = data.Value;
      foreach (Message message in msg.Messages)
        silas.SetMessage(message.Name, message.ToSilas());
      return silas;
    }

    public static T FromSilas<T>(SILASMessage msg) where T : XMLStructuredMessage, new() => new T()
    {
      Message = MessageHelper.FromSilas(msg)
    };

    public static Message FromSilas(SILASMessage msg) => MessageHelper.FromSilas(msg, "Root");

    public static Message FromSilas(SILASMessage msg, string name)
    {
      Message message1 = new Message()
      {
        Name = name
      };
      foreach (DictionaryEntry message2 in msg.Messages)
        message1.Add((object) MessageHelper.FromSilas((SILASMessage) message2.Value, (string) message2.Key));
      foreach (DictionaryEntry dictionaryEntry in msg.Values)
        message1.SetValue((string) dictionaryEntry.Key, (string) dictionaryEntry.Value);
      return message1;
    }

    internal static byte[] ToRawSilas(this Message msg)
    {
      MemoryStream output = new MemoryStream();
      using (BinaryWriter bw = new BinaryWriter((Stream) output, MessageHelper.WriteUnicode ? Encoding.Unicode : Encoding.Default))
      {
        MessageHelper.WriteHeader(bw);
        MessageHelper.WriteKey(bw, "Root");
        MessageHelper.WriteNode(bw, msg);
        return output.GetBuffer();
      }
    }

    internal static Message FromRawSilas(byte[] msg)
    {
      using (BinaryReader br = MessageHelper.ReadHeader((Stream) new MemoryStream(msg, false)))
        return !(MessageHelper.ReadNodeName(br) != "Root") ? MessageHelper.ReadNodeSansName(br) : throw new Exception("The SILAS message is invalid.");
    }

    private static int ReadInt32(Stream stream) => stream.ReadByte() | stream.ReadByte() << 8 | stream.ReadByte() << 16 | stream.ReadByte() << 24;

    private static BinaryReader ReadHeader(Stream stream)
    {
      if (MessageHelper.ReadInt32(stream) != 8)
        throw new Exception("SILAS message has an invalid header.");
      if (MessageHelper.ReadInt32(stream) != 1)
        throw new Exception("SILAS message version is not 1.");
      switch (MessageHelper.ReadInt32(stream))
      {
        case 1:
          return new BinaryReader(stream, Encoding.Default);
        case 2:
          return new BinaryReader(stream, Encoding.Unicode);
        default:
          throw new Exception("SILAS message character size is invalid.");
      }
    }

    private static string ReadNodeName(BinaryReader br)
    {
      StringBuilder stringBuilder = new StringBuilder(10);
      while (true)
      {
        char ch = br.ReadChar();
        if (ch != '|')
          stringBuilder.Append(ch);
        else
          break;
      }
      return stringBuilder.ToString();
    }

    private static Message ReadNodeSansName(BinaryReader br)
    {
      Message message = new Message();
      int num1 = br.ReadInt32();
      int num2 = br.ReadInt32();
      int num3 = (int) br.BaseStream.Position + num2;
      while (br.BaseStream.Position != (long) num3)
      {
        string key = MessageHelper.ReadNodeName(br);
        string str = new string(br.ReadChars(br.ReadInt32()));
        message.SetValue(key, str);
      }
      for (int index = 0; index < num1; ++index)
      {
        string key = MessageHelper.ReadNodeName(br);
        message.SetMessage(key, MessageHelper.ReadNodeSansName(br));
      }
      return message;
    }

    private static void WriteHeader(BinaryWriter bw)
    {
      bw.Write(8);
      bw.Write(1);
      int num = MessageHelper.WriteUnicode ? 2 : 1;
      bw.Write(num);
    }

    private static void WriteKey(BinaryWriter bw, string key)
    {
      if (key.IndexOf('|') != -1)
        throw new Exception("SILAS message keys cannot have the bar character (|) in them.");
      bw.Write(key.ToCharArray());
      bw.Write('|');
    }

    private static void WriteNode(BinaryWriter bw, Message msg)
    {
      bw.Write(msg.Messages.Count<Message>());
      int position1 = (int) bw.BaseStream.Position;
      bw.Write(0);
      foreach (Data data in msg.Values)
      {
        MessageHelper.WriteKey(bw, data.Name);
        string str = data.Value ?? "";
        bw.Write(str.Length);
        bw.Write(str.ToCharArray());
      }
      int position2 = (int) bw.BaseStream.Position;
      int num = position2 - position1 - 4;
      bw.BaseStream.Seek((long) position1, SeekOrigin.Begin);
      bw.Write(num);
      bw.Seek(position2, SeekOrigin.Begin);
      foreach (Message message in msg.Messages)
      {
        MessageHelper.WriteKey(bw, message.Name);
        MessageHelper.WriteNode(bw, message);
      }
    }
  }
}
