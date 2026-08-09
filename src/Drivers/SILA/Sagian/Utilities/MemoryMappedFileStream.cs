 
using Sagian.TestingFramework;
using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Utilities
{
  [Owner("Chris Frolik")]
  public class MemoryMappedFileStream : Stream
  {
    private MapProtection Protection = MapProtection.PageNone;
    private IntPtr Base = IntPtr.Zero;
    private long BufferLength = 0;
    private long BufferPosition = 0;
    private bool IsOpen = false;

    internal MemoryMappedFileStream(IntPtr baseAddress, long length, MapProtection protection)
    {
      this.Base = baseAddress;
      this.BufferLength = length;
      this.Protection = protection;
      this.BufferPosition = 0L;
      this.IsOpen = baseAddress.ToInt64() > 0L;
    }

    ~MemoryMappedFileStream() => this.Close();

    public override bool CanRead => true;

    public override bool CanSeek => true;

    public override bool CanWrite => (this.Protection & (MapProtection.PageReadWrite | MapProtection.PageWriteCopy)) != MapProtection.PageNone;

    public override long Length => this.BufferLength;

    public override long Position
    {
      get => this.BufferPosition;
      set => this.BufferPosition = value < this.BufferLength ? value : throw new MMFIOException("Invalid Position");
    }

    private void CheckClosed()
    {
      if (!this.IsOpen)
        throw new ObjectDisposedException("The stream is closed");
    }

    private void CheckWritable()
    {
      if (!this.CanWrite)
        throw new MMFIOException("The stream is read-only.");
    }

    private void CheckRange(byte[] buffer, int offset, int count)
    {
      if (buffer.Length - offset < count)
        throw new ArgumentException("The specified offset and count specify a range outside of the given buffer.");
    }

    private void CheckSpace(int count, bool read)
    {
      int num = (int) (this.BufferLength - this.Position);
      if (count > num)
        throw new MMFIOException(string.Format("Unable to {0} {1} bytes;  the view only has {2} bytes beyond the current position.", read ? (object) nameof (read) : (object) "write", (object) count, (object) num));
    }

    private IntPtr CurrentPosPtr => (IntPtr) (this.Base.ToInt64() + this.Position);

    public override void Flush()
    {
      this.CheckClosed();
      Win32MapApis.FlushViewOfFile(this.Base, (int) this.BufferLength);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
      this.CheckClosed();
      this.CheckRange(buffer, offset, count);
      count = (int) Math.Min((long) count, this.BufferLength - this.Position);
      Marshal.Copy(this.CurrentPosPtr, buffer, offset, count);
      this.BufferPosition += (long) count;
      return count;
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
      this.CheckClosed();
      this.CheckWritable();
      this.CheckRange(buffer, offset, count);
      this.CheckSpace(count, false);
      Marshal.Copy(buffer, offset, this.CurrentPosPtr, count);
      this.BufferPosition += (long) count;
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
      this.CheckClosed();
      long num = 0;
      switch (origin)
      {
        case SeekOrigin.Begin:
          num = offset;
          break;
        case SeekOrigin.Current:
          num = this.BufferPosition + offset;
          break;
        case SeekOrigin.End:
          num = this.BufferLength + offset;
          break;
      }
      if (num < 0L)
        throw new MMFIOException("The given seek offset would make the stream position negative.");
      this.BufferPosition = num <= this.BufferLength ? num : throw new MMFIOException("The given seek offset would put the stream position beyond the end of the stream.");
      return num;
    }

    public override void SetLength(long value) => throw new NotSupportedException("The view length cannot be changed.");

    public override void Close()
    {
      if (!this.IsOpen)
        return;
      this.Flush();
      Win32MapApis.UnmapViewOfFile(this.Base);
      this.IsOpen = false;
      GC.SuppressFinalize((object) this);
    }

    public int ReadInt32(bool advance)
    {
      this.CheckSpace(4, true);
      int num = Marshal.ReadInt32(this.CurrentPosPtr);
      if (advance)
        this.BufferPosition += 4L;
      return num;
    }

    public void WriteInt32(bool advance, int value)
    {
      this.CheckSpace(4, true);
      Marshal.WriteInt32(this.CurrentPosPtr, value);
      if (!advance)
        return;
      this.BufferPosition += 4L;
    }
  }
}
