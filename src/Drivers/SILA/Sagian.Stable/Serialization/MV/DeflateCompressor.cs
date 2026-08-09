// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.DeflateCompressor
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System.IO;
using System.IO.Compression;

namespace Sagian.Stable.Serialization.MV
{
  public class DeflateCompressor : ICompressor
  {
    public MemoryStream CompressData(
      byte[] uncompressedData,
      int uncompressedDataLength)
    {
      MemoryStream memoryStream = new MemoryStream();
      using (DeflateStream deflateStream = new DeflateStream((Stream) memoryStream, CompressionMode.Compress, true))
        deflateStream.Write(uncompressedData, 0, uncompressedDataLength);
      return memoryStream;
    }

    public MemoryStream UncompressData(BinaryReader br, int dataLength)
    {
      byte[] buffer = br.ReadBytes(dataLength);
      MemoryStream to = new MemoryStream(dataLength);
      using (DeflateStream from = new DeflateStream((Stream) new MemoryStream(buffer), CompressionMode.Decompress, true))
        Streaming.CopyStream((Stream) from, (Stream) to, false);
      return to;
    }
  }
}
