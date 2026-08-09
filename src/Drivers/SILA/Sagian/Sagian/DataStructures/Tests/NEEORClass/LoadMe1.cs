 
using Sagian.Serialization;
using System;

namespace Sagian.DataStructures.Tests.NEEORClass
{
  [Serializable]
  internal class LoadMe1 : NEEOR
  {
    [DefaultTo(42)]
    public int NewThing = 0;
    [DefaultTo(142)]
    internal int NewThingNot = 0;
  }
}
