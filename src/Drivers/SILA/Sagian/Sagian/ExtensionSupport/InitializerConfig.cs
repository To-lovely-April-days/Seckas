 


using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.ExtensionSupport
{
  [Owner("Jason Parkhurst")]
  [Tested]
  [Serializable]
  internal class InitializerConfig
  {
    public ArrayList FilesToSkip = new ArrayList();
  }
}
