
using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;

namespace Sagian.Serialization
{
  [Owner("Jason Parkhurst")]
  [Tested(false)]
  public class TypeFinder
  {
    private Type LookFor;
    private Hashtable Seen = new Hashtable((IHashCodeProvider) null, (IComparer) new RefEqualComparer());
    private ArrayList Result = new ArrayList();

    private TypeFinder(Type lookFor) => this.LookFor = lookFor;

    public static ArrayList FindAll(object startFrom, Type type) => TypeFinder.FindAll(startFrom, type, (IDictionary) null);

    public static ArrayList FindAll(object startFrom, Type type, params object[] skip)
    {
      ListDictionary objectsToSkip = new ListDictionary((IComparer) new RefEqualComparer());
      foreach (object key in skip)
        objectsToSkip.Add(key, (object) null);
      return TypeFinder.FindAll(startFrom, type, (IDictionary) objectsToSkip);
    }

    public static ArrayList FindAll(object startFrom, Type type, IList skip)
    {
      ListDictionary objectsToSkip = new ListDictionary((IComparer) new RefEqualComparer());
      foreach (object key in (IEnumerable) skip)
        objectsToSkip.Add(key, (object) null);
      return TypeFinder.FindAll(startFrom, type, (IDictionary) objectsToSkip);
    }

    public static ArrayList FindAll(object startFrom, Type type, object skip) => TypeFinder.FindAll(startFrom, type, (IDictionary) new ListDictionary((IComparer) new RefEqualComparer())
    {
      {
        skip,
        (object) null
      }
    });

    public static ArrayList FindAll(
      object startFrom,
      Type type,
      IDictionary objectsToSkip)
    {
      TypeFinder typeFinder = new TypeFinder(type);
      new GraphWalker().DoWalk(true, false, startFrom, new UnifiedVisitHandler(typeFinder.OnVisit), (FieldVisitedHandler) null, (ArrayItemVisitedHandler) null, (ListItemVisitedHandler) null, objectsToSkip);
      return typeFinder.Result;
    }

    private bool OnVisit(object item, string path)
    {
      if (this.LookFor.IsInstanceOfType(item) && !this.Seen.Contains(item))
      {
        this.Seen[item] = (object) null;
        this.Result.Add(item);
      }
      return true;
    }
  }
}
