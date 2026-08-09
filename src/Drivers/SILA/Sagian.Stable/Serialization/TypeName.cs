// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Serialization.TypeName
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Sagian.Stable.Serialization
{
  public class TypeName
  {
    private string _BaseTypeName = "";
    private List<TypeName> _GenericArgs;
    private ReadOnlyCollection<TypeName> _GenericArgsExposed;
    private bool _IsOpenGenericType;
    private int _OpenGenericArgs;
    private bool _IsArray;
    private TypeName _ElementType;
    private string _AssemblyName = "";

    private TypeName(
      string baseTypeName,
      List<TypeName> genericArgs,
      bool openGenericType,
      int openTypeArgs,
      string assembly)
    {
      this._BaseTypeName = baseTypeName;
      this._GenericArgs = genericArgs;
      this._GenericArgsExposed = new ReadOnlyCollection<TypeName>((IList<TypeName>) this._GenericArgs);
      this._AssemblyName = assembly;
      this._IsArray = false;
      this._ElementType = (TypeName) null;
      this._OpenGenericArgs = openTypeArgs;
      this._IsOpenGenericType = openGenericType;
    }

    private TypeName(TypeName elementType)
    {
      this._GenericArgs = elementType._GenericArgs;
      this._GenericArgsExposed = new ReadOnlyCollection<TypeName>((IList<TypeName>) this._GenericArgs);
      this._AssemblyName = elementType._AssemblyName;
      this._ElementType = elementType;
      this._IsArray = true;
      this._OpenGenericArgs = 0;
      this._IsOpenGenericType = false;
    }

    public static TypeName Parse(string input)
    {
      try
      {
        return TypeName.Parse(input, 0, input.Length - 1);
      }
      catch (IndexOutOfRangeException ex)
      {
        throw new BadTypeNameException(string.Format("The system was unable to parse the type name: " + input), input, (Exception) ex);
      }
    }

    private static TypeName Parse(string input, int begin, int last)
    {
      int cur = begin;
      string token = TypeName.GetToken(input, begin, ref cur);
      bool flag = token.Contains("`");
      bool openGenericType = flag && input[cur] != '[';
      int openTypeArgs = 0;
      List<TypeName> genericArgs = new List<TypeName>();
      if (flag)
      {
        if (openGenericType)
          openTypeArgs = TypeName.GetGenericArgCount(token);
        else
          TypeName.ParseGenericArgs(input, ref cur, genericArgs);
      }
      int num = TypeName.ReadArraySpecifiers(input, ref cur);
      string assembly = input.Substring(cur + 1, last - cur).Trim();
      TypeName elementType = new TypeName(token, genericArgs, openGenericType, openTypeArgs, assembly);
      for (int index = 0; index < num; ++index)
        elementType = new TypeName(elementType);
      return elementType;
    }

    private static int GetGenericArgCount(string baseTypeName)
    {
      int num = baseTypeName.LastIndexOf('`');
      int result;
      if (!int.TryParse(baseTypeName.Substring(num + 1), NumberStyles.Integer, (IFormatProvider) CultureInfo.InvariantCulture, out result))
        throw new BadTypeNameException(string.Format("The system was unable to parse the generic type name: " + baseTypeName), baseTypeName);
      return result;
    }

    private static string GetToken(string input, int begin, ref int cur)
    {
      while (true)
      {
        char ch = input[cur];
        if (ch != ',' && ch != '[')
          ++cur;
        else
          break;
      }
      return input.Substring(begin, cur - begin);
    }

    private static void ParseGenericArgs(string input, ref int cur, List<TypeName> genericArgs)
    {
      bool flag = false;
      int num = 1;
      ++cur;
      int begin = -1;
      while (true)
      {
        char ch = input[cur];
        if (flag)
        {
          flag = false;
        }
        else
        {
          switch (ch)
          {
            case '[':
              ++num;
              if (num == 2)
              {
                begin = cur + 1;
                break;
              }
              break;
            case '\\':
              flag = true;
              break;
            case ']':
              --num;
              if (num != 0)
              {
                if (num == 1)
                  genericArgs.Add(TypeName.Parse(input, begin, cur - 1));
                break;
              }
              goto label_7;
          }
        }
        ++cur;
      }
label_7:
      ++cur;
    }

    private static int ReadArraySpecifiers(string input, ref int cur)
    {
      int num1 = 0;
      int num2 = 0;
      while (true)
      {
        char ch = input[cur];
        if (ch != ',')
        {
          if (ch == '[')
            ++num1;
          if (ch == ']')
            ++num2;
          ++cur;
        }
        else
          break;
      }
      return num1 == num2 ? num1 : throw new BadTypeNameException(string.Format("The system was unable to parse the type name: " + input), input);
    }

    public string BaseTypeName
    {
      get => this.IsArray ? this.ElementType.BaseTypeName + "[]" : this._BaseTypeName;
      set
      {
        if (this.IsArray)
          throw new InvalidOperationException("The BaseTypeName cannot be set on arrays.");
        this._BaseTypeName = value;
      }
    }

    public ReadOnlyCollection<TypeName> GenericArgs => this._GenericArgsExposed;

    public void ReplaceGenericArg(TypeName toReplace, TypeName replaceWith)
    {
      int index = this._GenericArgs.IndexOf(toReplace);
      if (index < 0)
        throw new ArgumentException("Given TypeName wasn't found.", nameof (toReplace));
      this._GenericArgs[index] = replaceWith;
    }

    public bool IsOpenGenericType
    {
      get => this._IsOpenGenericType;
      set => this._IsOpenGenericType = value;
    }

    public int OpenGenericArgs
    {
      get => this._OpenGenericArgs;
      set => this._OpenGenericArgs = value;
    }

    public bool IsArray => this._IsArray;

    public TypeName ElementType => this._ElementType;

    public string AssemblyName
    {
      get => this._AssemblyName;
      set => this._AssemblyName = value;
    }

    private TypeName GetBaseType()
    {
      TypeName baseType = this;
      while (baseType.IsArray)
        baseType = baseType.ElementType;
      return baseType;
    }

    public string TypeNameWithoutAssembly
    {
      get
      {
        if (this.IsArray)
          return this.ElementType.TypeNameWithoutAssembly + "[]";
        StringBuilder stringBuilder = new StringBuilder(this.BaseTypeName);
        if (this.GenericArgs.Count > 0)
        {
          stringBuilder.Append('[');
          bool flag = true;
          foreach (TypeName genericArg in this.GenericArgs)
          {
            if (!flag)
              stringBuilder.Append(',');
            else
              flag = false;
            stringBuilder.AppendFormat("[{0}]", (object) genericArg.ToString());
          }
          stringBuilder.Append(']');
        }
        return stringBuilder.ToString();
      }
    }

    public override string ToString() => string.Format("{0}, {1}", (object) this.TypeNameWithoutAssembly, (object) this.GetBaseType().AssemblyName);
  }
}
