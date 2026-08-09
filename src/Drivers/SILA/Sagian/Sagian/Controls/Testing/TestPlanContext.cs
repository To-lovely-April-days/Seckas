
// Type: Sagian.Controls.Testing.TestPlanContext




using Sagian.TestingFramework;
using System;
using System.Collections.Specialized;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestPlanContext
  {
    private StringCollection _Assemblies = new StringCollection();
    private ParameterInfoCollection _Parameters = new ParameterInfoCollection();
    private string _ExtraCode = string.Empty;
    private string _Header = string.Empty;

    public StringCollection Assemblies => this._Assemblies;

    public ParameterInfoCollection Parameters => this._Parameters;

    public string ExtraCode
    {
      get => this._ExtraCode;
      set => this._ExtraCode = value;
    }

    public string Header
    {
      get => this._Header;
      set => this._Header = value;
    }
  }
}
