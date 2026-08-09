// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.ICompressor
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System.IO;

namespace Sagian.Stable.Serialization.MV
{
  public interface ICompressor
  {
    MemoryStream CompressData(byte[] uncompressedData, int uncompressedDataLength);

    MemoryStream UncompressData(BinaryReader br, int dataLength);
  }
}
