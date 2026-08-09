// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.MV.ZlibCompressor
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Sagian.Stable.Serialization.MV
{
  public class ZlibCompressor : ICompressor
  {
    private const int Z_STREAM_END = 1;
    private const int Z_FINISH = 4;
    private const int Z_NO_FLUSH = 0;
    private const string Zlib_Version_String = "1.2.3";

    [DllImport("zlib1.dll")]
    private static extern int inflateInit_(
      [In, Out] ref ZlibCompressor.ZStreamRec strm,
      [MarshalAs(UnmanagedType.LPStr)] string version,
      int stream_size);

    [DllImport("zlib1.dll")]
    private static extern int deflateInit_(
      [In, Out] ref ZlibCompressor.ZStreamRec strm,
      int level,
      [MarshalAs(UnmanagedType.LPStr)] string version,
      int stream_size);

    [DllImport("zlib1.dll")]
    private static extern int inflate([In, Out] ref ZlibCompressor.ZStreamRec strm, int flush);

    [DllImport("zlib1.dll")]
    private static extern int deflate([In, Out] ref ZlibCompressor.ZStreamRec strm, int flush);

    [DllImport("zlib1.dll")]
    private static extern int deflateEnd([In, Out] ref ZlibCompressor.ZStreamRec strm);

    [DllImport("zlib1.dll")]
    private static extern int inflateEnd([In, Out] ref ZlibCompressor.ZStreamRec strm);

    private static int RCCheck(int result) => result >= 0 ? result : throw new Exception(string.Format("ZLib failed with code {0}!", (object) result));

    public MemoryStream CompressData(
      byte[] uncompressedData,
      int uncompressedDataLength)
    {
      if (uncompressedDataLength > uncompressedData.Length)
        throw new IndexOutOfRangeException("Error in ZLib.CompressData: uncompressedDataLength too large.");
      if (uncompressedDataLength == 0)
        return new MemoryStream();
      MemoryStream memoryStream = new MemoryStream(Math.Min(uncompressedDataLength, 4000));
      GCHandle gcHandle1 = GCHandle.Alloc((object) uncompressedData, GCHandleType.Pinned);
      try
      {
        ZlibCompressor.ZStreamRec strm = new ZlibCompressor.ZStreamRec();
        strm.next_in = Marshal.UnsafeAddrOfPinnedArrayElement((Array) uncompressedData, 0);
        strm.avail_in = uncompressedDataLength;
        ZlibCompressor.RCCheck(ZlibCompressor.deflateInit_(ref strm, 3, "1.2.3", Marshal.SizeOf(typeof (ZlibCompressor.ZStreamRec))));
        try
        {
          while (true)
          {
            memoryStream.SetLength((long) memoryStream.Capacity);
            GCHandle gcHandle2 = GCHandle.Alloc((object) memoryStream.GetBuffer(), GCHandleType.Pinned);
            try
            {
              strm.next_out = Marshal.UnsafeAddrOfPinnedArrayElement((Array) memoryStream.GetBuffer(), (int) memoryStream.Position);
              strm.avail_out = (int) (memoryStream.Length - memoryStream.Position);
              bool flag = 1 == ZlibCompressor.RCCheck(ZlibCompressor.deflate(ref strm, strm.avail_in == 0 ? 4 : 0));
              memoryStream.Position = strm.next_out.ToInt64() - Marshal.UnsafeAddrOfPinnedArrayElement((Array) memoryStream.GetBuffer(), 0).ToInt64();
              if (flag)
              {
                memoryStream.SetLength(memoryStream.Position);
                return memoryStream;
              }
              if (strm.avail_out == 0)
                memoryStream.Capacity *= 2;
            }
            finally
            {
              gcHandle2.Free();
            }
          }
        }
        finally
        {
          ZlibCompressor.RCCheck(ZlibCompressor.deflateEnd(ref strm));
        }
      }
      finally
      {
        gcHandle1.Free();
      }
    }

    public MemoryStream UncompressData(BinaryReader br, int dataLength)
    {
      byte[] arr = br.ReadBytes(dataLength);
      if (arr.Length == 0)
        return new MemoryStream();
      MemoryStream memoryStream = new MemoryStream(arr.Length);
      GCHandle gcHandle1 = GCHandle.Alloc((object) arr, GCHandleType.Pinned);
      try
      {
        ZlibCompressor.ZStreamRec strm = new ZlibCompressor.ZStreamRec();
        strm.next_in = Marshal.UnsafeAddrOfPinnedArrayElement((Array) arr, 0);
        strm.avail_in = arr.Length;
        ZlibCompressor.RCCheck(ZlibCompressor.inflateInit_(ref strm, "1.2.3", Marshal.SizeOf(typeof (ZlibCompressor.ZStreamRec))));
        try
        {
          while (true)
          {
            memoryStream.SetLength((long) memoryStream.Capacity);
            GCHandle gcHandle2 = GCHandle.Alloc((object) memoryStream.GetBuffer(), GCHandleType.Pinned);
            try
            {
              strm.next_out = Marshal.UnsafeAddrOfPinnedArrayElement((Array) memoryStream.GetBuffer(), (int) memoryStream.Position);
              strm.avail_out = (int) (memoryStream.Length - memoryStream.Position);
              bool flag = 1 == ZlibCompressor.RCCheck(ZlibCompressor.inflate(ref strm, 0));
              memoryStream.Position = strm.next_out.ToInt64() - Marshal.UnsafeAddrOfPinnedArrayElement((Array) memoryStream.GetBuffer(), 0).ToInt64();
              if (flag)
              {
                memoryStream.SetLength(memoryStream.Position);
                return memoryStream;
              }
              if (strm.avail_out == 0)
                memoryStream.Capacity *= 2;
            }
            finally
            {
              gcHandle2.Free();
            }
          }
        }
        finally
        {
          ZlibCompressor.RCCheck(ZlibCompressor.inflateEnd(ref strm));
        }
      }
      finally
      {
        gcHandle1.Free();
      }
    }

    private struct ZStreamRec
    {
      public IntPtr next_in;
      public int avail_in;
      public int total_in;
      public IntPtr next_out;
      public int avail_out;
      public int total_out;
      public IntPtr msg;
      public int internalValue;
      public IntPtr zalloc;
      public IntPtr zfree;
      public IntPtr AppData;
      public int data_type;
      public int adler;
      public int reserved;
    }
  }
}
