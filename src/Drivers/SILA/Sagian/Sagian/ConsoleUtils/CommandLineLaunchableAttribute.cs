 

using Sagian.TestingFramework;
using System;

namespace Sagian.ConsoleUtils
{
  [Tested]
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
  [Owner("Jason Parkhurst")]
  public class CommandLineLaunchableAttribute : Attribute, IComparable
  {
    private bool _GUI = false;
    private string _Description = "";
    private string _Function = "ConsoleMain";
    private Type _Type;
    private string _Keyword;

    public bool GUI
    {
      get => this._GUI;
      set => this._GUI = value;
    }

    public string Description
    {
      get => this._Description;
      set => this._Description = value;
    }

    public string Function
    {
      get => this._Function;
      set => this._Function = value;
    }

    public Type Type
    {
      get => this._Type;
      set => this._Type = value;
    }

    public string Keyword
    {
      get => this._Keyword;
      set => this._Keyword = value;
    }

    public CommandLineLaunchableAttribute(string keyword, Type type)
      : this(keyword, type, "")
    {
    }

    public CommandLineLaunchableAttribute(string keyword, Type type, string description)
    {
      this._Keyword = keyword;
      this._Type = type;
      this._Description = description;
    }

    int IComparable.CompareTo(object obj) => string.Compare(this.Keyword, ((CommandLineLaunchableAttribute) obj).Keyword);
  }
}
