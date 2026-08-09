 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;

namespace Sagian.ExtensionSupport
{
  [Tested]
  [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
  [Owner("Jason Parkhurst")]
  public abstract class TypeListAttribute : NeedsInitializationAttribute
  {
    protected Type StoredType;
    protected static Hashtable TypeListsByType = Hashtable.Synchronized(new Hashtable());
    [ThreadStatic]
    private static Hashtable _ObjectListsByType;

    static TypeListAttribute() => Initializer.Go();

    public TypeListAttribute(Type type)
      : base(typeof (TypeListAttribute))
    {
      this.StoredType = type;
    }

    private static Hashtable ObjectListsByType
    {
      get
      {
        if (TypeListAttribute._ObjectListsByType == null)
          TypeListAttribute._ObjectListsByType = new Hashtable();
        return TypeListAttribute._ObjectListsByType;
      }
    }

    public static void Initialize(Type type, Attribute att)
    {
      ArrayList arrayList = (ArrayList) TypeListAttribute.TypeListsByType[(object) att.GetType()];
      if (arrayList == null)
      {
        arrayList = new ArrayList();
        TypeListAttribute.TypeListsByType[(object) att.GetType()] = (object) arrayList;
      }
      arrayList.Add((object) ((TypeListAttribute) att).StoredType);
    }

    protected static ArrayList Get(Type attributeType, IComparer sorter)
    {
      ArrayList arrayList = (ArrayList) TypeListAttribute.ObjectListsByType[(object) attributeType];
      if (arrayList == null)
      {
        arrayList = TypeListAttribute.GetNew(attributeType, sorter);
        TypeListAttribute.ObjectListsByType[(object) attributeType] = (object) arrayList;
      }
      return arrayList;
    }

    protected static ArrayList GetNew(Type attributeType, IComparer sorter)
    {
      ArrayList arrayList = new ArrayList();
      IList list = (IList) TypeListAttribute.TypeListsByType[(object) attributeType];
      if (list != null)
      {
        foreach (Type type in (IEnumerable) list)
          arrayList.Add(Activator.CreateInstance(type, true));
      }
      if (sorter != null)
        arrayList.Sort(sorter);
      return arrayList;
    }

    protected static ArrayList GetTypes(Type attributeType, IComparer sorter)
    {
      ArrayList arrayList = (ArrayList) TypeListAttribute.TypeListsByType[(object) attributeType];
      if (arrayList == null)
        return new ArrayList();
      ArrayList types = (ArrayList) arrayList.Clone();
      if (sorter != null)
        types.Sort(sorter);
      return types;
    }

    private class Tests : TestSet
    {
      public void TypeListCheck()
      {
        ArrayList types = TypeListAttribute.GetTypes(Assembly.LoadFrom("FrameworkTests.dll").GetType("Sagian.ExtensionSupport.Tests.PlugInAttribute", true, true), (IComparer) null);
        TestSet.Assert(types.Count == 5);
        TestSet.Assert(((Type) types[0]).Name == "TypeListClass1");
        TestSet.Assert(((Type) types[1]).Name == "TypeListClass3");
        TestSet.Assert(((Type) types[2]).Name == "TypeListClass5");
        TestSet.Assert(((Type) types[3]).Name == "TypeListClass2");
        TestSet.Assert(((Type) types[4]).Name == "TypeListClass4");
      }

      public void SharedObjectsCheck()
      {
        Type type = Assembly.LoadFrom("FrameworkTests.dll").GetType("Sagian.ExtensionSupport.Tests.PlugInAttribute", true, true);
        ArrayList arrayList1 = TypeListAttribute.Get(type, (IComparer) null);
        TestSet.Assert(arrayList1.Count == 5);
        TestSet.Assert(arrayList1[0].GetType().Name == "TypeListClass1");
        TestSet.Assert(arrayList1[1].GetType().Name == "TypeListClass3");
        TestSet.Assert(arrayList1[2].GetType().Name == "TypeListClass5");
        TestSet.Assert(arrayList1[3].GetType().Name == "TypeListClass2");
        TestSet.Assert(arrayList1[4].GetType().Name == "TypeListClass4");
        ArrayList arrayList2 = TypeListAttribute.Get(type, (IComparer) null);
        TestSet.Assert(arrayList1[0] == arrayList2[0]);
        TestSet.Assert(arrayList1[1] == arrayList2[1]);
        TestSet.Assert(arrayList1[2] == arrayList2[2]);
        TestSet.Assert(arrayList1[3] == arrayList2[3]);
        TestSet.Assert(arrayList1[4] == arrayList2[4]);
      }

      public void NotSharedObjectsCheck()
      {
        Type type = Assembly.LoadFrom("FrameworkTests.dll").GetType("Sagian.ExtensionSupport.Tests.PlugInAttribute", true, true);
        ArrayList arrayList1 = TypeListAttribute.GetNew(type, (IComparer) null);
        TestSet.Assert(arrayList1.Count == 5);
        TestSet.Assert(arrayList1[0].GetType().Name == "TypeListClass1");
        TestSet.Assert(arrayList1[1].GetType().Name == "TypeListClass3");
        TestSet.Assert(arrayList1[2].GetType().Name == "TypeListClass5");
        TestSet.Assert(arrayList1[3].GetType().Name == "TypeListClass2");
        TestSet.Assert(arrayList1[4].GetType().Name == "TypeListClass4");
        ArrayList arrayList2 = TypeListAttribute.GetNew(type, (IComparer) null);
        TestSet.Assert(arrayList1[0] != arrayList2[0]);
        TestSet.Assert(arrayList1[1] != arrayList2[1]);
        TestSet.Assert(arrayList1[2] != arrayList2[2]);
        TestSet.Assert(arrayList1[3] != arrayList2[3]);
        TestSet.Assert(arrayList1[4] != arrayList2[4]);
      }
    }
  }
}
