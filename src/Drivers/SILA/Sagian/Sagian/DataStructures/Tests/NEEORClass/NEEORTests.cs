 
using Sagian.Serialization;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Sagian.DataStructures.Tests.NEEORClass
{
  [TestOwner("JMP")]
  internal class NEEORTests : TestSet
  {
    private const string Must_Be_Strings = "NEEOR keys must be strings.";
    private static int DeserializingCount = 0;

    public void Test1()
    {
      NEEOR neeor = new NEEOR();
      neeor.Put("abc", (object) 123);
      TestSet.Assert((int) neeor.Get("abc") == 123);
      TestSet.Assert((int) neeor.GetDefault("abc", (object) null) == 123);
      TestSet.Assert((int) neeor["aBc"] == 123);
      neeor.Put("ABC", (object) 999);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      TestSet.Assert((int) neeor.GetDefault("aBc", (object) 1) == 999);
      TestSet.Assert((int) neeor["aBc"] == 999);
      neeor.Put("reallylongkeynameshouldmakenodifferencewhatsoever; really.", (object) "x");
      TestSet.Assert((string) neeor.Get("reallylongkeynameshouldmakenodifferencewhatsoever; really.") == "x");
      neeor.Put("z", (object) 1);
      neeor.Put("zC", (object) 1);
      neeor.Put("zB", (object) 1);
      neeor.Put("zABx", (object) 1);
      neeor.Put("zAx", (object) 1);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put("ABCz", (object) 2);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put("ABC.", (object) 3);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put(".ABC", (object) 4);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put(" ABC", (object) 5);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put("ABC ", (object) 6);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put("BC", (object) 7);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      neeor.Put("AB", (object) 8);
      TestSet.Assert((int) neeor.Get("abc") == 999);
      TestSet.Assert(neeor.Count == 14);
    }

    public void BigAddRemoveTest1()
    {
      NEEOR neeor = new NEEOR();
      IDictionary dictionary = (IDictionary) neeor;
      int[] numArray = new int[11]
      {
        3,
        7,
        8,
        9,
        10,
        11,
        12,
        17,
        500,
        1733,
        5000
      };
      foreach (int num in numArray)
      {
        for (int index = 0; index < num; ++index)
        {
          neeor[index.ToString()] = (object) index;
          TestSet.Assert((int) neeor[index.ToString()] == index);
          TestSet.Assert((int) dictionary[(object) index.ToString()] == index);
          TestSet.Assert((int) neeor.Get(index.ToString()) == index);
          TestSet.Assert((int) neeor.GetDefault(index.ToString(), (object) "y") == index);
          TestSet.Assert(neeor.Contains(index.ToString()));
          TestSet.Assert(dictionary.Contains((object) index.ToString()));
          TestSet.Assert(neeor.Count == index + 1);
          TestSet.Assert(dictionary.Count == index + 1);
        }
        for (int index = 0; index < num; ++index)
        {
          TestSet.Assert(neeor.Contains(index.ToString()));
          TestSet.Assert(dictionary.Contains((object) index.ToString()));
          neeor.Remove(index.ToString());
          TestSet.Assert(!neeor.Contains(index.ToString()));
          TestSet.Assert(!dictionary.Contains((object) index.ToString()));
          TestSet.Assert(neeor.Count == num - index - 1);
          TestSet.Assert(dictionary.Count == num - index - 1);
        }
      }
    }

    public void BigAddRemoveTestWithDerivedClass()
    {
      NEEOR neeor = (NEEOR) new NEEORDerived();
      TestSet.Assert(!neeor.CanRemove("FooInt1"));
      TestSet.Assert(!neeor.CanRemove("FooInt2"));
      TestSet.Assert(!neeor.CanRemove("FooString1"));
      TestSet.Assert(!neeor.CanRemove("FooString2"));
      IDictionary dictionary = (IDictionary) neeor;
      int[] numArray = new int[11]
      {
        3,
        7,
        8,
        9,
        10,
        11,
        12,
        17,
        500,
        1733,
        5000
      };
      foreach (int num in numArray)
      {
        for (int index = 0; index < num; ++index)
        {
          if (index % 2 == 0)
            neeor[index.ToString()] = (object) index;
          else
            dictionary.Add((object) index.ToString(), (object) index);
          TestSet.Assert((int) neeor[index.ToString()] == index);
          TestSet.Assert((int) dictionary[(object) index.ToString()] == index);
          TestSet.Assert((int) neeor.Get(index.ToString()) == index);
          TestSet.Assert((int) neeor.GetDefault(index.ToString(), (object) "y") == index);
          TestSet.Assert(neeor.Contains(index.ToString()));
          TestSet.Assert(dictionary.Contains((object) index.ToString()));
          TestSet.Assert(neeor.Count == index + 1 + 4);
          TestSet.Assert(dictionary.Count == index + 1 + 4);
        }
        for (int index = 0; index < num; ++index)
        {
          TestSet.Assert(neeor.Contains(index.ToString()));
          TestSet.Assert(dictionary.Contains((object) index.ToString()));
          TestSet.Assert(neeor.CanRemove(index.ToString()));
          TestSet.Assert(!neeor.CanRemove("FooInt1"));
          if (index % 2 == 0)
            neeor.Remove(index.ToString());
          else
            dictionary.Remove((object) index.ToString());
          TestSet.Assert(!neeor.Contains(index.ToString()));
          TestSet.Assert(!dictionary.Contains((object) index.ToString()));
          TestSet.Assert(neeor.Count == num - index - 1 + 4);
          TestSet.Assert(dictionary.Count == num - index - 1 + 4);
        }
      }
    }

    [TestException("Key \"NotFound\" not found.", ExceptionType = typeof (ArgumentException))]
    public void GetFail1() => new NEEOR().Get("NotFound");

    [TestException("Key \"\" not found.", ExceptionType = typeof (ArgumentException))]
    public void GetFail2() => new NEEOR().Get("");

    [TestException("Key \"NotFound\" not found.", ExceptionType = typeof (ArgumentException))]
    public void GetFail3()
    {
      NEEOR neeor = new NEEOR();
      neeor.Put("NotFoundx", (object) 25);
      neeor.Get("NotFound");
    }

    [TestException("Key \"NotFound\" not found.", ExceptionType = typeof (ArgumentException))]
    public void GetFail4()
    {
      NEEOR neeor = new NEEOR();
      for (int index = 0; index < 5000; ++index)
        neeor[index.ToString()] = (object) index;
      neeor.Get("NotFound");
    }

    public void GetDefaultTest()
    {
      NEEOR neeor = new NEEOR();
      neeor.Put("abc", (object) 15);
      TestSet.Assert((int) neeor.GetDefault("gg", (object) 125) == 125);
      TestSet.Assert((string) neeor.GetDefault("", (object) "foop") == "foop");
      TestSet.Assert(neeor.GetDefault("", (object) new NEEOR()) is NEEOR);
      TestSet.Assert(Convert.ToString(neeor.GetDefault("", (object) 1)) == "1");
      TestSet.Assert(Convert.ToDouble(neeor.GetDefault("", (object) "1.1")) == 1.1);
    }

    [TestException("NEEOR keys must be strings.", ExceptionType = typeof (ArgumentException))]
    public void MustBeString1() => new NEEOR()
    {
      {
        (object) 123,
        (object) "x"
      }
    };

    [TestException("NEEOR keys must be strings.", ExceptionType = typeof (ArgumentException))]
    public void MustBeString2() => new NEEOR().Contains((object) 123);

    [TestException("NEEOR keys must be strings.", ExceptionType = typeof (ArgumentException))]
    public void MustBeString3() => new NEEOR().Remove((object) 123);

    [TestException("NEEOR keys must be strings.", ExceptionType = typeof (ArgumentException))]
    public void MustBeString4() => ((IDictionary) new NEEOR())[(object) 123] = (object) 15;

    [TestException("NEEOR keys must be strings.", ExceptionType = typeof (ArgumentException))]
    public void MustBeString5()
    {
      object obj = ((IDictionary) new NEEOR())[(object) 123];
    }

    private int ObjFind(ICollection c, object find)
    {
      int num = 0;
      foreach (object obj in (IEnumerable) c)
      {
        if (obj.Equals(find))
          return num;
        ++num;
      }
      return -1;
    }

    public void TestIDictionaryPlain()
    {
      IDictionary dictionary = (IDictionary) new NEEOR();
      for (int index = 0; index < 100; ++index)
        dictionary.Add((object) ("abc" + index.ToString()), (object) index);
      ICollection values = dictionary.Values;
      ICollection keys = dictionary.Keys;
      for (int find = 0; find < 100; ++find)
        TestSet.Assert(this.ObjFind(keys, (object) ("abc" + find.ToString())) == this.ObjFind(values, (object) find));
      TestSet.Assert(values.Count == 100);
      TestSet.Assert(dictionary.Count == 100);
      int num1 = 0;
      for (int index = 0; index < 20; ++index)
      {
        foreach (DictionaryEntry dictionaryEntry in dictionary)
        {
          int num2 = this.ObjFind(keys, dictionaryEntry.Key);
          int num3 = this.ObjFind(values, dictionaryEntry.Value);
          TestSet.Assert(num2 != -1 && num2 == num3);
          TestSet.Assert(!((string) dictionaryEntry.Key).StartsWith("abc") || dictionaryEntry.Key.Equals((object) ("abc" + dictionaryEntry.Value.ToString())));
          ++num1;
        }
      }
      TestSet.Assert(num1 == 2000);
      IEnumerator enumerator1 = dictionary.GetEnumerator();
      for (int index = 0; index < 20; ++index)
      {
        int num4 = 0;
        while (enumerator1.MoveNext())
        {
          DictionaryEntry current = (DictionaryEntry) enumerator1.Current;
          int num5 = this.ObjFind(keys, current.Key);
          int num6 = this.ObjFind(values, current.Value);
          TestSet.Assert(num5 != -1 && num5 == num6);
          ++num4;
        }
        TestSet.Assert(num4 == 100);
        enumerator1.Reset();
      }
      IDictionaryEnumerator enumerator2 = dictionary.GetEnumerator();
      IDictionaryEnumerator enumerator3 = dictionary.GetEnumerator();
      int num7 = 0;
      while (enumerator2.MoveNext())
      {
        TestSet.Assert(enumerator3.MoveNext());
        TestSet.Assert(enumerator2.Key == enumerator2.Entry.Key);
        TestSet.Assert(enumerator2.Value == enumerator2.Entry.Value);
        TestSet.Assert(enumerator2.Key == enumerator3.Key);
        TestSet.Assert(enumerator2.Value == enumerator3.Value);
        DictionaryEntry entry = enumerator2.Entry;
        DictionaryEntry current = (DictionaryEntry) enumerator2.Current;
        TestSet.Assert(entry.Key == current.Key);
        TestSet.Assert(entry.Value == current.Value);
        int num8 = this.ObjFind(keys, entry.Key);
        int num9 = this.ObjFind(values, entry.Value);
        TestSet.Assert(num8 != -1 && num8 == num9);
        ++num7;
      }
      TestSet.Assert(num7 == 100);
      enumerator2.Reset();
      enumerator2.MoveNext();
      enumerator3.Reset();
      enumerator3.MoveNext();
      while (enumerator3.MoveNext())
        TestSet.Assert(enumerator3.Key != enumerator2.Key);
      dictionary.Clear();
      TestSet.Assert(dictionary.Count == 0);
      TestSet.Assert(!dictionary.IsFixedSize);
      TestSet.Assert(!dictionary.IsReadOnly);
      TestSet.Assert(!dictionary.IsSynchronized);
      TestSet.Assert(dictionary.SyncRoot.Equals((object) dictionary));
    }

    [TestException("NEEOR cannot be copied to an array because it has keys and values.", ExceptionType = typeof (NotSupportedException))]
    public void TestICollectionCopyTo() => new NEEOR().CopyTo((Array) new string[0], 0);

    public void TestIDictionaryDerived()
    {
      IDictionary dictionary = (IDictionary) new NEEORDerived();
      for (int index = 0; index < 100; ++index)
        dictionary.Add((object) ("abc" + index.ToString()), (object) index);
      ICollection values = dictionary.Values;
      ICollection keys = dictionary.Keys;
      for (int find = 0; find < 100; ++find)
        TestSet.Assert(this.ObjFind(keys, (object) ("abc" + find.ToString())) == this.ObjFind(values, (object) find));
      TestSet.Assert(values.Count == 104);
      TestSet.Assert(dictionary.Count == 104);
      int num1 = 0;
      for (int index = 0; index < 20; ++index)
      {
        foreach (DictionaryEntry dictionaryEntry in dictionary)
        {
          int num2 = this.ObjFind(keys, dictionaryEntry.Key);
          int num3 = this.ObjFind(values, dictionaryEntry.Value);
          TestSet.Assert(num2 != -1 && num2 == num3);
          TestSet.Assert(!((string) dictionaryEntry.Key).StartsWith("abc") || dictionaryEntry.Key.Equals((object) ("abc" + dictionaryEntry.Value.ToString())));
          ++num1;
        }
      }
      TestSet.Assert(num1 == 2080);
      IEnumerator enumerator1 = dictionary.GetEnumerator();
      for (int index = 0; index < 20; ++index)
      {
        int num4 = 0;
        while (enumerator1.MoveNext())
        {
          DictionaryEntry current = (DictionaryEntry) enumerator1.Current;
          int num5 = this.ObjFind(keys, current.Key);
          int num6 = this.ObjFind(values, current.Value);
          TestSet.Assert(num5 != -1 && num5 == num6);
          ++num4;
        }
        TestSet.Assert(num4 == 104);
        enumerator1.Reset();
      }
      IDictionaryEnumerator enumerator2 = dictionary.GetEnumerator();
      IDictionaryEnumerator enumerator3 = dictionary.GetEnumerator();
      int num7 = 0;
      while (enumerator2.MoveNext())
      {
        TestSet.Assert(enumerator3.MoveNext());
        TestSet.Assert(enumerator2.Key == enumerator2.Entry.Key);
        TestSet.Assert(enumerator2.Value.Equals(enumerator2.Entry.Value));
        TestSet.Assert(enumerator2.Key == enumerator3.Key);
        TestSet.Assert(enumerator2.Value.Equals(enumerator3.Value));
        DictionaryEntry entry = enumerator2.Entry;
        DictionaryEntry current = (DictionaryEntry) enumerator2.Current;
        TestSet.Assert(entry.Key == current.Key);
        TestSet.Assert(entry.Value.Equals(current.Value));
        int num8 = this.ObjFind(keys, entry.Key);
        int num9 = this.ObjFind(values, entry.Value);
        TestSet.Assert(num8 != -1 && num8 == num9);
        ++num7;
      }
      TestSet.Assert(num7 == 104);
      enumerator2.Reset();
      enumerator2.MoveNext();
      enumerator3.Reset();
      enumerator3.MoveNext();
      while (enumerator3.MoveNext())
        TestSet.Assert(enumerator3.Key != enumerator2.Key);
      dictionary.Clear();
      TestSet.Assert(dictionary.Count == 4);
      TestSet.Assert(!dictionary.IsFixedSize);
      TestSet.Assert(!dictionary.IsReadOnly);
      TestSet.Assert(!dictionary.IsSynchronized);
      TestSet.Assert(dictionary.SyncRoot.Equals((object) dictionary));
    }

    public void TestTypeConversion()
    {
      NEEORDerived2 neeorDerived2 = new NEEORDerived2();
      neeorDerived2["FooInt1"] = (object) "1";
      neeorDerived2["FooInt1"] = (object) 1.1;
      TestSet.Assert(neeorDerived2.FooInt1 == 1);
      TestSet.Assert((int) neeorDerived2["FooInt1"] == 1);
      neeorDerived2["d"] = (object) new Hashtable();
      TestSet.Assert(neeorDerived2.d is Hashtable);
    }

    [TestException("Unable to set field d in class Sagian.DataStructures.Tests.NEEORClass.NEEORDerived2 because the data is of type ArrayList and the field is of type IDictionary.")]
    public void TestFailConvert1() => new NEEORDerived2()["d"] = (object) new ArrayList();

    [TestException("Unable to set field FooInt1 in class Sagian.DataStructures.Tests.NEEORClass.NEEORDerived2 because the data is of type ArrayList and the field is of type Int32.")]
    public void TestFailConvert2() => new NEEORDerived2()["fooint1"] = (object) new ArrayList();

    [TestException("Unable to set property ReadMe in class Sagian.DataStructures.Tests.NEEORClass.NEEORTests+FunnyClass because it is read-only.", ExceptionType = typeof (CannotSetReadonlyFieldOrPropertyException))]
    public void TestReadonlyProperty() => new NEEORTests.FunnyClass()["ReadMe"] = (object) 45;

    [TestException("Unable to set field ReadMeToo in class Sagian.DataStructures.Tests.NEEORClass.NEEORTests+FunnyClass because it is read-only.", ExceptionType = typeof (CannotSetReadonlyFieldOrPropertyException))]
    public void TestReadonlyField() => new NEEORTests.FunnyClass()["ReadMeToo"] = (object) 45;

    public void TestAutoInit()
    {
      NEEORTests.TestAutoInitClass testAutoInitClass = new NEEORTests.TestAutoInitClass();
      TestSet.Assert(testAutoInitClass.MyAnswer == 42);
      TestSet.Assert(testAutoInitClass.NotNull != null);
    }

    public void TestAutoInit2()
    {
      NEEORTests.TestAutoInitClass2 graph = new NEEORTests.TestAutoInitClass2();
      TestSet.Assert(graph.NotNull != null);
      TestSet.Assert(graph.DeserialNotNull == null);
      graph.NotNull = (Hashtable) null;
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NEEORTests.TestAutoInitClass2 testAutoInitClass2 = (NEEORTests.TestAutoInitClass2) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(testAutoInitClass2.NotNull != null);
      TestSet.Assert(testAutoInitClass2.DeserialNotNull != null);
    }

    public void SimpleSerializationTestPlain()
    {
      NEEOR graph = new NEEOR();
      for (int index = 0; index < 100; ++index)
        graph["abc" + index.ToString()] = (object) index;
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NEEOR neeor = (NEEOR) formatter.Deserialize((Stream) serializationStream);
      for (int index = 0; index < 100; ++index)
        TestSet.Assert((int) neeor["abc" + index.ToString()] == index);
    }

    public void SimpleSerializationTestDerived()
    {
      SaveMe1 graph = new SaveMe1();
      for (int index = 0; index < 100; ++index)
        graph["abc" + index.ToString()] = (object) index;
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      LoadMe1 loadMe1_1 = (LoadMe1) formatter.Deserialize((Stream) serializationStream);
      for (int index = 0; index < 100; ++index)
        TestSet.Assert((int) loadMe1_1["abc" + index.ToString()] == index);
      TestSet.Assert(loadMe1_1.NewThing == 42);
      TestSet.Assert(loadMe1_1.NewThingNot == 142);
      graph["NewThing"] = (object) 999;
      serializationStream.SetLength(0L);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      LoadMe1 loadMe1_2 = (LoadMe1) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(loadMe1_2.NewThing == 999);
      TestSet.Assert(loadMe1_2.NewThingNot == 142);
    }

    public void SimpleSerializationTestDerivedConvert()
    {
      SaveMe1 graph = new SaveMe1();
      graph["NewThing"] = (object) "12";
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((LoadMe1) formatter.Deserialize((Stream) serializationStream)).NewThing == 12);
    }

    [TestException("Deserialization of an object of type LoadMe1 failed: Unable to load field NewThing in class Sagian.DataStructures.Tests.NEEORClass.LoadMe1: Input string was not in a correct format.")]
    public void SimpleSerializationTestDerivedConvertFail()
    {
      SaveMe1 graph = new SaveMe1();
      graph["NewThing"] = (object) "Sppof";
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      LoadMe1 loadMe1 = (LoadMe1) formatter.Deserialize((Stream) serializationStream);
    }

    public void TestNotDeserializingNow()
    {
      NEEORTests.DeserializingCount = 0;
      NEEORTests.CheckNowDeserializingNowFlag graph = new NEEORTests.CheckNowDeserializingNowFlag();
      TestSet.Assert(NEEORTests.DeserializingCount == 1);
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      MemoryStream serializationStream = new MemoryStream();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NEEORTests.CheckNowDeserializingNowFlag deserializingNowFlag = (NEEORTests.CheckNowDeserializingNowFlag) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(NEEORTests.DeserializingCount == -1);
      deserializingNowFlag.DoCheck();
      TestSet.Assert(NEEORTests.DeserializingCount == 0);
    }

    private class FunnyClass : NEEOR
    {
      public readonly int ReadMeToo = 15;

      public int ReadMe => 42;
    }

    [Serializable]
    private class TestAutoInitClass : NEEOR
    {
      [DefaultTo(42)]
      public int MyAnswer = 1;
      public Hashtable NotNull = new Hashtable();

      protected override void AfterDeserialization() => this.NotNull = new Hashtable();

      protected override bool AlwaysInitializeFieldsToDefaults() => true;
    }

    [Serializable]
    private class TestAutoInitClass2 : NEEOR
    {
      [DefaultTo]
      public Hashtable NotNull;
      [DefaultTo]
      public Hashtable DeserialNotNull;

      protected override void AfterConstructOrDeserialize()
      {
        if (this.NotNull != null)
          return;
        this.NotNull = new Hashtable();
      }

      protected override void AfterDeserialization()
      {
        if (this.DeserialNotNull != null)
          return;
        this.DeserialNotNull = new Hashtable();
      }
    }

    [Serializable]
    private class CheckNowDeserializingNowFlag : NEEOR
    {
      protected override void AfterDeserialization() => this.DoCheck();

      protected override void AfterConstructOrDeserialize() => this.DoCheck();

      public void DoCheck() => NEEORTests.DeserializingCount += this.NotDeserializingNow ? 1 : -1;
    }
  }
}
