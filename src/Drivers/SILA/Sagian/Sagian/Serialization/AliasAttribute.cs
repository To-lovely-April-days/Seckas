 
using Sagian.TestingFramework;
using System;

namespace Sagian.Serialization
{
  [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
  [Tested(true, RolledInto = typeof (VersionableObjectSupport))]
  [Owner("Jason Parkhurst")]
  public class AliasAttribute : Attribute
  {
    private string _Alias;

    public string Alias => this._Alias;

    public AliasAttribute(string alias) => this._Alias = alias;
  }
}
