 

using Sagian.TestingFramework;
using System;
using System.IO;

namespace Sagian.IO
{
  [Tested]
  [Owner("Jason Parkhurst")]
  public sealed class AssemblyInfo
  {
    private AssemblyInfo()
    {
    }

    public static bool IsAssembly(string fileName)
    {
      using (BinaryReader binaryReader = new BinaryReader((Stream) File.OpenRead(fileName)))
      {
        if (binaryReader.BaseStream.Length < 64L || binaryReader.ReadByte() != (byte) 77 || binaryReader.ReadByte() != (byte) 90)
          return false;
        binaryReader.BaseStream.Seek(60L, SeekOrigin.Begin);
        uint offset = binaryReader.ReadUInt32();
        if (binaryReader.BaseStream.Length < (long) (uint) ((int) offset + 4 + 20 + 208))
          return false;
        binaryReader.BaseStream.Seek((long) offset, SeekOrigin.Begin);
        if (binaryReader.ReadByte() != (byte) 80 || binaryReader.ReadByte() != (byte) 69 || binaryReader.ReadByte() != (byte) 0 || binaryReader.ReadByte() != (byte) 0 || binaryReader.ReadUInt16() != (ushort) 332)
          return false;
        binaryReader.BaseStream.Seek(110L, SeekOrigin.Current);
        if (binaryReader.ReadUInt32() != 16U)
          return false;
        binaryReader.BaseStream.Seek(112L, SeekOrigin.Current);
        return binaryReader.ReadUInt32() != 0U;
      }
    }

    private class Tests : TestSet
    {
      public void Test()
      {
        TestSet.Assert(!AssemblyInfo.IsAssembly(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "zlib1.dll")));
        TestSet.Assert(AssemblyInfo.IsAssembly(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sagian.dll")));
        TestSet.Assert(!AssemblyInfo.IsAssembly(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmptyFile.txt")));
        TestSet.Assert(!AssemblyInfo.IsAssembly(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SerializationTests.bin")));
      }
    }
  }
}
