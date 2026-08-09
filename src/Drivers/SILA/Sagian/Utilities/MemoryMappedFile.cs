 
using Sagian.TestingFramework;
using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Utilities
{
  [Owner("Chris Frolik")]
  public class MemoryMappedFile : IDisposable
  {
    private const int GENERIC_READ = -2147483648;
    private const int GENERIC_WRITE = 1073741824;
    private const int OPEN_ALWAYS = 4;
    private IntPtr MapHandle = IntPtr.Zero;
    private IntPtr FileHandle = MemoryMappedFile.INVALID_HANDLE_VALUE;
    private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
    private static readonly IntPtr NULL_HANDLE = IntPtr.Zero;

    public MemoryMappedFile(
      string fileName,
      MapProtection protection,
      long maxSize,
      string fileMappingName)
    {
      this.Create(fileName, protection, maxSize, fileMappingName);
    }

    public MemoryMappedFile(string fileMappingName, MapAccess access) => this.Open(access, fileMappingName);

    ~MemoryMappedFile() => this.Dispose(false);

    void IDisposable.Dispose() => this.Close();

    public void Close()
    {
      this.Dispose(true);
      GC.SuppressFinalize((object) this);
    }

    private void Dispose(bool disposing)
    {
      if (this.MapHandle != MemoryMappedFile.NULL_HANDLE)
      {
        Win32MapApis.CloseHandle(this.MapHandle);
        this.MapHandle = MemoryMappedFile.NULL_HANDLE;
      }
      if (!(this.FileHandle != MemoryMappedFile.INVALID_HANDLE_VALUE))
        return;
      Win32MapApis.CloseHandle(this.FileHandle);
      this.FileHandle = MemoryMappedFile.INVALID_HANDLE_VALUE;
    }

    private void Create(
      string fileName,
      MapProtection protection,
      long maxSize,
      string fileMappingName)
    {
      try
      {
        if (fileName != null)
        {
          int minValue = int.MinValue;
          if (protection == MapProtection.PageReadWrite || protection == MapProtection.PageWriteCopy)
            minValue |= 1073741824;
          this.FileHandle = Win32MapApis.CreateFile(fileName, minValue, 0, IntPtr.Zero, 4, 0, IntPtr.Zero);
          if (this.FileHandle == MemoryMappedFile.INVALID_HANDLE_VALUE)
            throw new MMFIOException(Marshal.GetHRForLastWin32Error());
        }
        this.MapHandle = Win32MapApis.CreateFileMapping(this.FileHandle, IntPtr.Zero, (int) protection, (int) (maxSize >> 32 & (long) uint.MaxValue), (int) (maxSize & (long) uint.MaxValue), fileMappingName);
        if (this.MapHandle == MemoryMappedFile.NULL_HANDLE)
          throw new MMFIOException(Marshal.GetHRForLastWin32Error());
      }
      catch
      {
        if (this.FileHandle != MemoryMappedFile.INVALID_HANDLE_VALUE)
        {
          Win32MapApis.CloseHandle(this.FileHandle);
          this.FileHandle = MemoryMappedFile.INVALID_HANDLE_VALUE;
        }
        throw;
      }
    }

    private void Open(MapAccess access, string fileMappingName)
    {
      this.MapHandle = Win32MapApis.OpenFileMapping((int) access, false, fileMappingName);
      if (this.MapHandle == MemoryMappedFile.NULL_HANDLE)
        throw new MMFIOException(Marshal.GetHRForLastWin32Error());
    }

    public MemoryMappedFileStream GetView(
      MapAccess access,
      long offset,
      int size)
    {
      IntPtr baseAddress = Win32MapApis.MapViewOfFile(this.MapHandle, (int) access, (int) (offset >> 32 & (long) uint.MaxValue), (int) (offset & (long) uint.MaxValue), size);
      if (baseAddress == IntPtr.Zero)
        throw new MMFIOException(Marshal.GetHRForLastWin32Error());
      MapProtection protection = access != MapAccess.FileMapRead ? MapProtection.PageReadWrite : MapProtection.PageReadOnly;
      return new MemoryMappedFileStream(baseAddress, (long) size, protection);
    }

    internal static void RunAutomatedTests()
    {
      string fileMappingName1 = Guid.NewGuid().ToString();
      MemoryMappedFile memoryMappedFile1 = new MemoryMappedFile((string) null, MapProtection.PageReadWrite, 4000L, fileMappingName1);
      MemoryMappedFileStream view1 = memoryMappedFile1.GetView(MapAccess.FileMapWrite, 0L, 4000);
      for (int index = 0; index < 1000; ++index)
        view1.WriteInt32(true, 233684719);
      bool flag1;
      try
      {
        view1.WriteByte((byte) 254);
        flag1 = true;
      }
      catch (MMFIOException ex)
      {
        flag1 = false;
      }
      if (flag1)
        throw new Exception("fail (1)");
      view1.Close();
      MemoryMappedFile memoryMappedFile2 = new MemoryMappedFile(fileMappingName1, MapAccess.FileMapRead);
      MemoryMappedFileStream view2;
      bool flag2;
      try
      {
        view2 = memoryMappedFile2.GetView(MapAccess.FileMapWrite, 0L, 4000);
        flag2 = true;
      }
      catch (MMFIOException ex)
      {
        flag2 = false;
      }
      if (flag2)
        throw new Exception("fail (2)");
      MemoryMappedFileStream view3 = memoryMappedFile2.GetView(MapAccess.FileMapRead, 0L, 4000);
      bool flag3;
      try
      {
        view3.WriteByte((byte) 1);
        flag3 = true;
      }
      catch (MMFIOException ex)
      {
        flag3 = false;
      }
      if (flag3)
        throw new Exception("fail (3)");
      view3.Close();
      bool flag4;
      try
      {
        view2 = memoryMappedFile2.GetView(MapAccess.FileMapRead, 0L, 5000);
        flag4 = true;
      }
      catch (MMFIOException ex)
      {
        flag4 = false;
      }
      if (flag4)
        throw new Exception("fail (4)");
      memoryMappedFile1.Close();
      MemoryMappedFileStream view4 = memoryMappedFile2.GetView(MapAccess.FileMapRead, 0L, 4000);
      if (view4.ReadInt32(true) != 233684719)
        throw new Exception("fail (5)");
      while (view4.Position < 4000L)
      {
        if (view4.ReadInt32(true) != 233684719)
          throw new Exception("fail (6)");
      }
      view4.Seek(0L, SeekOrigin.Begin);
      view4.Seek(3999L, SeekOrigin.Begin);
      view4.Seek(-10L, SeekOrigin.End);
      view4.Seek(-100L, SeekOrigin.Current);
      try
      {
        view4.Seek(-5000L, SeekOrigin.Current);
        throw new Exception("fail (7)");
      }
      catch (MMFIOException ex)
      {
      }
      try
      {
        view4.Seek(6000L, SeekOrigin.Begin);
        throw new Exception("fail (8)");
      }
      catch (MMFIOException ex)
      {
      }
      view4.Close();
      Guid guid = Guid.NewGuid();
      string fileMappingName2 = guid.ToString();
      MemoryMappedFile memoryMappedFile3 = new MemoryMappedFile("C:\\test.txt", MapProtection.PageReadWrite, 10L, fileMappingName2);
      MemoryMappedFileStream view5 = memoryMappedFile3.GetView(MapAccess.FileMapWrite, 0L, 10);
      view5.Write(new byte[10]
      {
        (byte) 0,
        (byte) 1,
        (byte) 2,
        (byte) 3,
        (byte) 4,
        (byte) 5,
        (byte) 6,
        (byte) 7,
        (byte) 8,
        (byte) 9
      }, 0, 10);
      view5.Close();
      try
      {
        guid = Guid.NewGuid();
        MemoryMappedFile memoryMappedFile4 = new MemoryMappedFile("C:\\test.txt", MapProtection.PageReadOnly, 10L, guid.ToString());
        throw new Exception("fail (9)");
      }
      catch (MMFIOException ex)
      {
      }
      MemoryMappedFile memoryMappedFile5 = new MemoryMappedFile(fileMappingName2, MapAccess.FileMapRead);
      MemoryMappedFileStream view6 = memoryMappedFile5.GetView(MapAccess.FileMapRead, 0L, 10);
      for (int index = 0; index < 10; ++index)
      {
        if (view6.ReadByte() != index)
          throw new Exception("fail (10)");
      }
      view6.Close();
      memoryMappedFile3.Close();
      memoryMappedFile5.Close();
      string fileMappingName3 = Guid.NewGuid().ToString();
      bool flag5;
      try
      {
        MemoryMappedFile memoryMappedFile6 = new MemoryMappedFile("C:\\:Invalid:File:Name", MapProtection.PageReadWrite, 1234L, fileMappingName3);
        flag5 = true;
      }
      catch (Exception ex)
      {
        flag5 = false;
      }
      if (flag5)
        throw new Exception("fail (11)");
      File.Create("C:\\test.txt").Close();
    }
  }
}
