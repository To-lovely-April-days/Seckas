// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.NonClosingStreamAdapter
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System.IO;

namespace Sagian.Stable.Serialization
{
  [Owner("Jason Parkhurst")]
  public class NonClosingStreamAdapter : Stream
  {
    private Stream BaseStream;

    public NonClosingStreamAdapter(Stream baseStream) => this.BaseStream = baseStream;

    public override void SetLength(long value) => this.BaseStream.SetLength(value);

    public override long Seek(long offset, SeekOrigin origin) => this.BaseStream.Seek(offset, origin);

    public override long Length => this.BaseStream.Length;

    public override long Position
    {
      get => this.BaseStream.Position;
      set => this.BaseStream.Position = value;
    }

    public override bool CanRead => this.BaseStream.CanRead;

    public override void Write(byte[] buffer, int offset, int count) => this.BaseStream.Write(buffer, offset, count);

    public override bool CanSeek => this.BaseStream.CanSeek;

    public override int Read(byte[] buffer, int offset, int count) => this.BaseStream.Read(buffer, offset, count);

    public override bool CanWrite => this.BaseStream.CanWrite;

    public override void Flush() => this.BaseStream.Flush();

    public override int ReadByte() => this.BaseStream.ReadByte();

    public override void WriteByte(byte value) => this.BaseStream.WriteByte(value);

    public override void Close()
    {
    }
  }
}
