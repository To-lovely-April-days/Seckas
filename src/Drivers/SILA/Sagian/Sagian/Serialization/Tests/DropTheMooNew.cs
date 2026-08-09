 
using System;

namespace Sagian.Serialization.Tests
{
  [Serializable]
  internal class DropTheMooNew
  {
    [DefaultTo(3)]
    public int Moo = 1;
  }
}
