 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class BaseClass
  {
    private int Moo;

    public int GetMoo() => this.Moo;

    protected BaseClass() => this.Moo = 42;

    public void Goo()
    {
      if (this.Moo != 42)
        return;
      this.Moo = 12;
    }
  }
}
