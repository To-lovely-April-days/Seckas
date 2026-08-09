 
using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(false)]
  public class GraphWalker
  {
    private static readonly Type Hashtable_Type = typeof (Hashtable);
    private static readonly Type String_Type = typeof (string);
    public bool SerializableOnly;
    public bool BuildPathStrings = true;
    public bool SkipFieldsInIListClasses = false;
    private IFormatterConverter Converter = (IFormatterConverter) new FormatterConverter();
    private StreamingContext Context = new StreamingContext(StreamingContextStates.All);
    private FieldVisitedHandler AtField;
    private ArrayItemVisitedHandler AtArrayItem;
    private UnifiedVisitHandler AtItem;
    private ListItemVisitedHandler AtListItem;
    private Hashtable ObjectsVisited;
    private IDictionary ObjectsToSkip;

    public void DoWalk(
      bool serializableOnly,
      bool buildPathStrings,
      object from,
      UnifiedVisitHandler atItem,
      FieldVisitedHandler atField,
      ArrayItemVisitedHandler atArrayItem,
      ListItemVisitedHandler atListItem,
      IDictionary objectsToSkip)
    {
      this.SerializableOnly = serializableOnly;
      this.BuildPathStrings = buildPathStrings;
      this.AtField = atField;
      this.AtArrayItem = atArrayItem;
      this.AtItem = atItem;
      this.AtListItem = atListItem;
      this.ObjectsToSkip = objectsToSkip;
      this.ObjectsVisited = new Hashtable((IHashCodeProvider) null, (IComparer) new RefEqualComparer());
      this.Visit((FieldInfo) null, from, this.BuildPathStrings ? "<" + from.GetType().Name + ">" : "");
      this.ObjectsVisited = (Hashtable) null;
    }

    private bool Skip(object value) => this.ObjectsToSkip != null && value != null && value.GetType().IsClass && this.ObjectsToSkip.Contains(value);

    private bool ShouldVisit(object value)
    {
      if (value == null)
        return false;
      Type type = value.GetType();
      return type != GraphWalker.String_Type && !type.IsPrimitive && !type.IsPointer && (type.IsValueType || !this.ObjectsVisited.Contains(value)) && !this.Skip(value);
    }

    private string AppendPath(string path, string add)
    {
      StringBuilder stringBuilder = new StringBuilder(path);
      if (add[0] != '[')
        stringBuilder.Append('.');
      stringBuilder.Append(add);
      return stringBuilder.ToString();
    }

    private string IndicesToStr(int[] indicies)
    {
      StringBuilder stringBuilder = new StringBuilder("[");
      stringBuilder.Append(indicies[0]);
      for (int index = 1; index < indicies.Length; ++index)
      {
        stringBuilder.Append(',');
        stringBuilder.Append(indicies[index]);
      }
      stringBuilder.Append(']');
      return stringBuilder.ToString();
    }

    private bool Visit(FieldInfo inField, object visit, string path)
    {
      this.ObjectsVisited[visit] = visit;
      Type type = visit.GetType();
      if (type.IsArray)
      {
        Array inArray = (Array) visit;
        type.GetElementType();
        int[] numArray = new int[inArray.Rank];
        bool flag = false;
        for (int dimension = 0; dimension < inArray.Rank; ++dimension)
        {
          if (inArray.GetUpperBound(dimension) < inArray.GetLowerBound(dimension))
          {
            flag = true;
            break;
          }
        }
        while (!flag)
        {
          object visit1 = inArray.GetValue(numArray);
          if (!this.Skip(visit1))
          {
            string path1 = this.BuildPathStrings ? this.AppendPath(path, this.IndicesToStr(numArray)) : "";
            if (this.AtArrayItem != null && !this.AtArrayItem(inField, inArray, numArray, visit1, path1) || this.AtItem != null && !this.AtItem(visit1, path1) || this.ShouldVisit(visit1) && !this.Visit(inField, visit1, path1))
              return false;
          }
          for (int dimension = 0; dimension < numArray.Length; ++dimension)
          {
            if (numArray[dimension] == inArray.GetUpperBound(dimension))
            {
              if (dimension == numArray.Length - 1)
              {
                flag = true;
                break;
              }
              numArray[dimension] = 0;
            }
            else
            {
              ++numArray[dimension];
              break;
            }
          }
        }
      }
      else
      {
        if (visit is IList)
        {
          IList list = visit as IList;
          for (int index = 0; index < list.Count; ++index)
          {
            object visit2 = list[index];
            if (!this.Skip(visit2))
            {
              string path2 = this.BuildPathStrings ? this.AppendPath(path, "[" + Convert.ToString(index) + "]") : "";
              if (this.AtListItem != null && !this.AtListItem(inField, list, index, visit2, path2) || this.AtItem != null && !this.AtItem(visit2, path2) || this.ShouldVisit(visit2) && !this.Visit(inField, visit2, path2))
                return false;
            }
          }
          if (this.SkipFieldsInIListClasses || type.Assembly.GlobalAssemblyCache)
            return true;
        }
        if (this.SerializableOnly)
        {
          SerializationInfo info = new SerializationInfo(type, this.Converter);
          HybridDictionary keyToFieldInfo = new HybridDictionary(true);
          VersionableObjectSupport.GetObjectData(visit, info, this.Context, (IDictionary) keyToFieldInfo);
          foreach (SerializationEntry serializationEntry in info)
          {
            object visit3 = serializationEntry.Value;
            if (!this.Skip(visit3))
            {
              FieldInfo fieldInfo = (FieldInfo) keyToFieldInfo[(object) serializationEntry.Name];
              string path3 = this.BuildPathStrings ? this.AppendPath(path, serializationEntry.Name) : "";
              if (this.AtField != null && !this.AtField(fieldInfo, visit3, path3) || this.AtItem != null && !this.AtItem(visit3, path3) || this.ShouldVisit(visit3) && !this.Visit(fieldInfo, visit3, path3))
                return false;
            }
          }
        }
        else
        {
          foreach (FieldInfo field in (MemberInfo[]) ReflectionUtils.DeepGetFields(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
          {
            object visit4 = field.GetValue(visit);
            if (!this.Skip(visit4))
            {
              string path4 = this.BuildPathStrings ? this.AppendPath(path, field.Name) : "";
              if (this.AtField != null && !this.AtField(field, visit4, path4) || this.AtItem != null && !this.AtItem(visit4, path4) || this.ShouldVisit(visit4) && !this.Visit(field, visit4, path4))
                return false;
            }
          }
        }
      }
      return true;
    }
  }
}
