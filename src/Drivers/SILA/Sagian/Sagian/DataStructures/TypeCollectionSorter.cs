 
using Microsoft.Win32;
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  [Tested(true)]
  [Serializable]
  public class TypeCollectionSorter : IComparer
  {
    public int Compare(object x, object y) => string.Compare(((Type) x).FullName, ((Type) y).FullName);

    private class Tests : TestSet
    {
      public void Sortit()
      {
        ArrayList arrayList = new ArrayList();
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Alpha));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.zeta));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Beta));
        arrayList.Sort((IComparer) new TypeCollectionSorter());
        TestSet.Assert(arrayList[0] == typeof (TypeCollectionSorter.Tests.Alpha));
        TestSet.Assert(arrayList[1] == typeof (TypeCollectionSorter.Tests.Beta));
        TestSet.Assert(arrayList[2] == typeof (TypeCollectionSorter.Tests.zeta));
      }

      public void Sortit2()
      {
        ArrayList arrayList = new ArrayList();
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.zeta));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Alpha));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Beta));
        arrayList.Sort((IComparer) new TypeCollectionSorter());
        TestSet.Assert(arrayList[0] == typeof (TypeCollectionSorter.Tests.Alpha));
        TestSet.Assert(arrayList[1] == typeof (TypeCollectionSorter.Tests.Beta));
        TestSet.Assert(arrayList[2] == typeof (TypeCollectionSorter.Tests.zeta));
      }

      public void Sortit3()
      {
        ArrayList arrayList = new ArrayList();
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Alpha));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.Beta));
        arrayList.Add((object) typeof (TypeCollectionSorter.Tests.zeta));
        arrayList.Sort((IComparer) new TypeCollectionSorter());
        TestSet.Assert(arrayList[0] == typeof (TypeCollectionSorter.Tests.Alpha));
        TestSet.Assert(arrayList[1] == typeof (TypeCollectionSorter.Tests.Beta));
        TestSet.Assert(arrayList[2] == typeof (TypeCollectionSorter.Tests.zeta));
      }

      public void SortNamespaces()
      {
        ArrayList arrayList = new ArrayList();
        //arrayList.Add((object) typeof (ClassTester));
        arrayList.Add((object) typeof (TypeCollectionSorter));
        arrayList.Add((object) typeof (char));
        arrayList.Add((object) typeof (Registry));
        arrayList.Sort((IComparer) new TypeCollectionSorter());
        TestSet.Assert(arrayList[0] == typeof (Registry));
        TestSet.Assert(arrayList[1] == typeof (TypeCollectionSorter));
        //TestSet.Assert(arrayList[2] == typeof (ClassTester));
        TestSet.Assert(arrayList[3] == typeof (char));
      }

      private class Alpha
      {
      }

      private class zeta
      {
      }

      private class Beta
      {
      }
    }
  }
}
