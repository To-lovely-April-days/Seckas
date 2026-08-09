 
using Sagian.DataStructures;
using Sagian.TestingFramework;
using System.Collections;
using System.Collections.Specialized;

namespace Sagian.Serialization
{
  [Tested(false)]
  [Owner("Jason Parkhurst")]
  public class ObjectFinder
  {
    private object LookFor;
    private bool Result = false;
    private string Path;
    private Hashtable Seen = new Hashtable((IHashCodeProvider) null, (IComparer) new RefEqualComparer());

    private ObjectFinder(object lookFor) => this.LookFor = lookFor;

    public static bool IsPresent(object startFrom, object lookFor, out string where) => ObjectFinder.IsPresent(startFrom, lookFor, out where, (IDictionary) null);

    public static bool IsPresent(object startFrom, object lookFor) => ObjectFinder.IsPresent(startFrom, lookFor, out string _);

    public static bool IsPresent(
      object startFrom,
      object lookFor,
      out string where,
      params object[] skip)
    {
      ListDictionary objectsToSkip = new ListDictionary((IComparer) new RefEqualComparer());
      foreach (object key in skip)
        objectsToSkip.Add(key, (object) null);
      return ObjectFinder.IsPresent(startFrom, lookFor, out where, (IDictionary) objectsToSkip);
    }

    public static bool IsPresent(object startFrom, object lookFor, params object[] skip) => ObjectFinder.IsPresent(startFrom, lookFor, out string _, skip);

    public static bool IsPresent(object startFrom, object lookFor, out string where, object skip) => ObjectFinder.IsPresent(startFrom, lookFor, out where, (IDictionary) new ListDictionary((IComparer) new RefEqualComparer())
    {
      {
        skip,
        (object) null
      }
    });

    public static bool IsPresent(object startFrom, object lookFor, object skip) => ObjectFinder.IsPresent(startFrom, lookFor, out string _, skip);

    public static bool IsPresent(
      object startFrom,
      object lookFor,
      out string where,
      IDictionary objectsToSkip)
    {
      ObjectFinder objectFinder = new ObjectFinder(lookFor);
      new GraphWalker().DoWalk(true, false, startFrom, new UnifiedVisitHandler(objectFinder.OnVisit), (FieldVisitedHandler) null, (ArrayItemVisitedHandler) null, (ListItemVisitedHandler) null, objectsToSkip);
      where = objectFinder.Path;
      return objectFinder.Result;
    }

    public static bool IsPresent(object startFrom, object lookFor, IDictionary objectsToSkip) => ObjectFinder.IsPresent(startFrom, lookFor, out string _, objectsToSkip);

    private bool OnVisit(object item, string path)
    {
      if (!object.ReferenceEquals(this.LookFor, item))
        return true;
      this.Result = true;
      this.Path = path;
      return false;
    }
  }
}
