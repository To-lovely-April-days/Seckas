 
using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  public class ObjectRecycler
  {
    private Hashtable TypeToFreeStack = new Hashtable();
    private Stack FreeObjects = new Stack();

    private Stack FreeObjectStack(Type type)
    {
      Stack stack = (Stack) this.TypeToFreeStack[(object) type];
      if (stack == null)
      {
        stack = new Stack();
        this.TypeToFreeStack[(object) type] = (object) stack;
      }
      return stack;
    }

    public void FreeObject(object Object) => this.FreeObjectStack(Object.GetType()).Push(Object);

    public object NeedObject(Type type, params object[] constructorArgs) => this.NeedObjectNoCreate(type) ?? Activator.CreateInstance(type, constructorArgs);

    public object NeedObjectNoCreate(Type type)
    {
      Stack stack = this.FreeObjectStack(type);
      return stack.Count == 0 ? (object) null : stack.Pop();
    }

    [TestOwner("JMP")]
    private class ObjectRecyclerTests : TestSet
    {
      public void Tests()
      {
        ObjectRecycler objectRecycler = new ObjectRecycler();
        ObjectRecycler.ObjectRecyclerTests.TestClass1 testClass1 = (ObjectRecycler.ObjectRecyclerTests.TestClass1) objectRecycler.NeedObject(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass1));
        TestSet.Assert(testClass1 != null);
        ObjectRecycler.ObjectRecyclerTests.TestClass2 testClass2 = (ObjectRecycler.ObjectRecyclerTests.TestClass2) objectRecycler.NeedObject(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass2), (object) 25, (object) "poo");
        TestSet.Assert(testClass2.TW == 25);
        TestSet.Assert(testClass2.Boo == "poo");
        TestSet.Assert(objectRecycler.NeedObjectNoCreate(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass1)) == null);
        objectRecycler.FreeObject((object) testClass1);
        TestSet.Assert(objectRecycler.NeedObject(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass1)) == testClass1);
        objectRecycler.FreeObject((object) testClass2);
        TestSet.Assert(objectRecycler.NeedObject(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass2)) == testClass2);
        for (int index = 0; index < 25; ++index)
          objectRecycler.FreeObject((object) new ObjectRecycler.ObjectRecyclerTests.TestClass1());
        for (int index = 0; index < 30; ++index)
          TestSet.Assert(objectRecycler.NeedObject(typeof (ObjectRecycler.ObjectRecyclerTests.TestClass1)) != null);
      }

      private class TestClass1
      {
      }

      private class TestClass2
      {
        public int TW;
        public string Boo;

        public TestClass2(int tw, string boo)
        {
          this.TW = tw;
          this.Boo = boo;
        }
      }
    }
  }
}
