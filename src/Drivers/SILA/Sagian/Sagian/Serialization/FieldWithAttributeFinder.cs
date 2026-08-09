 
using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Sagian.Serialization
{
  [Tested(false)]
  [Owner("Jason Parkhurst")]
  public class FieldWithAttributeFinder
  {
    private Type AttributeToLookFor;
    private Hashtable Seen = new Hashtable((IHashCodeProvider) null, (IComparer) new RefEqualComparer());
    private ArrayList Result = new ArrayList();
    private bool StopAtAttributeFound = false;
    private IDictionary Skips;

    private FieldWithAttributeFinder(Type attributeToLookFor, bool stopAtAttributeFound)
    {
      this.AttributeToLookFor = attributeToLookFor;
      this.StopAtAttributeFound = stopAtAttributeFound;
    }

    public static ArrayList FindAll(
      object startFrom,
      Type attributeToLookFor,
      bool stopAtAttributeFound,
      params object[] skip)
    {
      ListDictionary objectsToSkip = new ListDictionary((IComparer) new RefEqualComparer());
      foreach (object key in skip)
      {
        if (key != null)
          objectsToSkip.Add(key, (object) null);
      }
      FieldWithAttributeFinder withAttributeFinder = new FieldWithAttributeFinder(attributeToLookFor, stopAtAttributeFound);
      withAttributeFinder.Skips = (IDictionary) objectsToSkip;
      new GraphWalker().DoWalk(true, false, startFrom, (UnifiedVisitHandler) null, new FieldVisitedHandler(withAttributeFinder.FieldVisited), (ArrayItemVisitedHandler) null, (ListItemVisitedHandler) null, (IDictionary) objectsToSkip);
      return withAttributeFinder.Result;
    }

    private bool FieldVisited(FieldInfo field, object item, string path)
    {
      if (field != null && field.IsDefined(this.AttributeToLookFor, true))
      {
        this.Result.Add((object) new FieldAndValue(field, item));
        if (this.StopAtAttributeFound && item != null)
          this.Skips.Add(item, (object) null);
      }
      return true;
    }
  }
}
