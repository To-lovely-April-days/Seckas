// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.Chunk
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Communications
{
  internal class Chunk
  {
    private byte[] _Buffer;
    private uint _Length;
    private Chunk _Next;

    public Chunk()
    {
      this._Next = (Chunk) null;
      this._Length = 0U;
      this._Buffer = new byte[256];
    }

    public Chunk(byte[] data, uint length)
    {
      this._Next = (Chunk) null;
      this._Buffer = new byte[ length];
      Array.Copy((Array) data, 0, (Array) this._Buffer, 0, (int) length);
      this._Length = length;
    }

    public void Add(byte data) => this._Buffer[ this._Length++] = data;

    public bool Full => (long) this._Length == (long) this._Buffer.Length;

    public byte[] Buffer => this._Buffer;

    public uint Length => this._Length;

    public Chunk Next
    {
      get => this._Next;
      set => this._Next = value;
    }
  }
}
