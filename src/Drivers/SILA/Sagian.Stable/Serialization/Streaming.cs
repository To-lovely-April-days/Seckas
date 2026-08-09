// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.Streaming
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Microsoft.Win32;
using Sagian.Stable.Reflection;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
//using System.Windows.Forms;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class Streaming
  {
    private const int Stream_Copy_Buffer_Size = 20000;

    public static void CopyStream(Stream from, Stream to, bool rewindFrom)
    {
      if (rewindFrom)
        from.Seek(0L, SeekOrigin.Begin);
      byte[] buffer = new byte[20000];
      int num = 0;
      int count;
      while ((count = from.Read(buffer, 0, 20000)) > 0)
      {
        to.Write(buffer, 0, count);
        num += count;
      }
    }

    public static MemoryStream WriteToMemoryStream(object toWrite, IFormatter writeWith)
    {
      MemoryStream serializationStream = new MemoryStream();
      writeWith.Serialize((Stream) serializationStream, toWrite);
      serializationStream.Capacity = (int) serializationStream.Position;
      return serializationStream;
    }

    public static bool ContainSameData(Stream s1, Stream s2)
    {
      if (s1.Length != s2.Length)
        return false;
      try
      {
        s1.Seek(0L, SeekOrigin.Begin);
        s2.Seek(0L, SeekOrigin.Begin);
        using (BinaryReader binaryReader1 = new BinaryReader((Stream) new NonClosingStreamAdapter(s1)))
        {
          using (BinaryReader binaryReader2 = new BinaryReader((Stream) new NonClosingStreamAdapter(s2)))
          {
            for (int index = 0; (long) index < binaryReader1.BaseStream.Length; ++index)
            {
              if ((int) binaryReader1.ReadByte() != (int) binaryReader2.ReadByte())
                return false;
            }
          }
        }
        return true;
      }
      finally
      {
        s1.Seek(0L, SeekOrigin.Begin);
        s2.Seek(0L, SeekOrigin.Begin);
      }
    }

    //public static void DumpAndCompare(MemoryStream file1, MemoryStream file2) => Streaming.DumpAndCompare((Stream) file1, (Stream) file2);

    public static void WriteToFile(Stream stream, string filename, bool rewindFirst)
    {
      using (FileStream to = File.Open(filename, FileMode.Create, FileAccess.Write))
        Streaming.CopyStream(stream, (Stream) to, rewindFirst);
    }

    //public static void DumpAndCompare(Stream file1, Stream file2)
    //{
    //  string tempFileName1 = Path.GetTempFileName();
    //  string tempFileName2 = Path.GetTempFileName();
    //  using (FileStream to = File.OpenWrite(tempFileName1))
    //    Streaming.CopyStream(file1, (Stream) to, true);
    //  using (FileStream to = File.OpenWrite(tempFileName2))
    //    Streaming.CopyStream(file2, (Stream) to, true);
    //  if (Streaming.AraxisPath != "")
    //  {
    //    Process.Start(Streaming.AraxisPath, "\"" + tempFileName1 + "\" \"" + tempFileName2 + "\"");
    //  }
    //  else
    //  {
    //    int num = (int) MessageBox.Show(string.Format("Unable to find Araxis;  dumped to {0} and {1}.", (object) tempFileName1, (object) tempFileName2));
    //  }
    //}

    //public static void DumpAndCompareXml(object x, object y)
    //{
    //  XmlFormatter xmlFormatter = new XmlFormatter();
    //  MemoryStream memoryStream1 = new MemoryStream();
    //  xmlFormatter.Serialize((Stream) memoryStream1, x);
    //  MemoryStream memoryStream2 = new MemoryStream();
    //  xmlFormatter.Serialize((Stream) memoryStream2, y);
    //  Streaming.DumpAndCompare(memoryStream1, memoryStream2);
    //}

    public static string AraxisPath
    {
      get
      {
        try
        {
          RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID\\{6bc05a6b-8ec8-11d2-b346-0000e835aa2c}\\LocalServer32");
          return registryKey == null ? "" : (string) registryKey.GetValue("", (object) "");
        }
        catch
        {
          return "";
        }
      }
    }

    public static byte[] StreamToBytes(Stream s) => Streaming.StreamToBytes(s, false);

    public static byte[] StreamToBytes(Stream s, bool closeStream)
    {
      s.Seek(0L, SeekOrigin.Begin);
      byte[] buffer = new byte[s.Length];
      int offset = 0;
      while ((long) offset < s.Length)
        offset += s.Read(buffer, offset, (int) s.Length - offset);
      if (closeStream)
        s.Close();
      return buffer;
    }
  }
}
