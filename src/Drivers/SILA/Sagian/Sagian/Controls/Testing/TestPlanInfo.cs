
// Type: Sagian.Controls.Testing.TestPlanInfo




using Sagian.TestingFramework;
using System;
using System.Collections.Specialized;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestPlanInfo
  {
    public string Author = string.Empty;
    public string Title = string.Empty;
    public string Description = string.Empty;
    public string LoadedFrom = string.Empty;
    public string AuthorEmail = string.Empty;
    public StringCollection Categories = new StringCollection();
  }
}
