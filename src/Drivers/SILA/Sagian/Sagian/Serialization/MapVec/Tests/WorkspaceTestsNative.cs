 

using Sagian.DataStructures;
using Sagian.TestingFramework;
using System;
using System.CodeDom;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;

namespace Sagian.Serialization.MapVec.Tests
{
  [TestCategories("WorkspaceTests")]
  [TestOwner("JMP")]
  internal class WorkspaceTestsNative : TestSet
  {
    public void TestSkips()
    {
      WorkspaceTestsNative.CutMe graph = new WorkspaceTestsNative.CutMe();
      graph.ToBeNull = (object) new WorkspaceTestsNative.CutMe();
      MemoryStream memoryStream = new MemoryStream();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      IDictionary objectsToSkip = (IDictionary) new Hashtable();
      objectsToSkip[graph.ToBeNull] = (object) string.Empty;
      mapVecFormatter.Serialize((Stream) memoryStream, (object) graph, objectsToSkip);
      memoryStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((WorkspaceTestsNative.CutMe) mapVecFormatter.Deserialize((Stream) memoryStream)).ToBeNull == null);
    }

    public void TestCutPoints()
    {
      WorkspaceTestsNative.CutMe cutMe1 = new WorkspaceTestsNative.CutMe();
      cutMe1.One = (object) new WorkspaceTestsNative.CutMe();
      cutMe1.Two = (object) new WorkspaceTestsNative.CutMe();
      cutMe1.ToBeNull = (object) new WorkspaceTestsNative.CutMe();
      cutMe1.ToBeSelf = (object) new WorkspaceTestsNative.CutMe();
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new MapVecFormatter();
      ClipAndRestore.AddClip(formatter.Context, cutMe1.One, "One");
      ClipAndRestore.AddClip(formatter.Context, cutMe1.Two, "Boo");
      Replacement.Add(formatter.Context, cutMe1.ToBeNull, (object) null);
      Replacement.Add(formatter.Context, cutMe1.ToBeSelf, (object) cutMe1);
      formatter.Serialize((Stream) serializationStream, (object) cutMe1);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      ClipAndRestore.AddRestore(formatter.Context, "One", cutMe1.One);
      ClipAndRestore.AddRestore(formatter.Context, "Boo", cutMe1.Two);
      WorkspaceTestsNative.CutMe cutMe2 = (WorkspaceTestsNative.CutMe) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(cutMe2 != cutMe1);
      TestSet.Assert(cutMe2.One == cutMe1.One);
      TestSet.Assert(cutMe2.Two == cutMe1.Two);
      TestSet.Assert(cutMe2.ToBeNull == null);
      TestSet.Assert(cutMe2.ToBeSelf == cutMe2);
      WorkspaceTestsNative.CutMe cutMe3 = (WorkspaceTestsNative.CutMe) MapVecFormatter.MakeDeepCopyWithRestores((object) cutMe1, cutMe1.One, cutMe1.Two);
      TestSet.Assert(cutMe3 != cutMe1);
      TestSet.Assert(cutMe3.One == cutMe1.One);
      TestSet.Assert(cutMe3.Two == cutMe1.Two);
    }

    [Test]
    public void TestIndependent()
    {
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      string tempFileName = Path.GetTempFileName();
      mapVecFormatter.Serialize(tempFileName, (object) new IndependentGuy());
      TestSet.Assert(((IndependentGuy) mapVecFormatter.Deserialize(tempFileName)).DontTouch == 15);
      File.Delete(tempFileName);
    }

    [TestException("Serialization of an object of type IndependentGuyFailSerialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailSerialize() => new MapVecFormatter().Serialize(Path.GetTempFileName(), (object) new IndependentGuyFailSerialize());

    [TestException("Deserialization of an object of type IndependentGuyFailDeserialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailDeserialize()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new IndependentGuyFailDeserialize());
      IndependentGuyFailDeserialize guyFailDeserialize = (IndependentGuyFailDeserialize) mapVecFormatter.Deserialize(tempFileName);
    }

    [TestException("Serialization failed at Root.Evto:\r\nSerialization of an object of type Evt failed: The type Sagian.Serialization.MapVec.Tests.NastyCycleWithError+Evt in Assembly")]
    public void TestBadCycleError()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new NastyCycleWithError());
      NastyCycleWithError nastyCycleWithError = (NastyCycleWithError) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
    }

    private void CheckHasManyTypes(HasManyTypes fx)
    {
      TestSet.Assert(fx.dim == 2.34M);
      TestSet.Assert(fx.f);
      TestSet.Assert(fx.bif == (byte) 12);
      TestSet.Assert(fx.x1 == 1U);
      TestSet.Assert(fx.x2 == (short) -1);
      TestSet.Assert(fx.x3 == (ushort) 1);
      TestSet.Assert(fx.x4 == (sbyte) -1);
      TestSet.Assert(fx.x5 == -1L);
      TestSet.Assert(fx.x6 == 1UL);
      TestSet.Assert(fx.dt == new DateTime(3141592653589793238L));
      TestSet.Assert(fx.ts == new TimeSpan(314159265358979323L));
      TestSet.Assert(fx.x == 1);
      TestSet.Assert((double) fx.y == 2.2000000476837158);
      TestSet.Assert(fx.z == 3.3);
      TestSet.Assert(fx.s == "foo");
      TestSet.Assert(fx.c == 'a');
      TestSet.Assert(fx.h != null);
      TestSet.Assert(fx.l != null);
      TestSet.Assert(fx.EmptyArrayList != null);
      TestSet.Assert(fx.EmptyArrayList.Count == 0);
      TestSet.Assert(fx.strings[0] == "a");
      TestSet.Assert(fx.strings[1] == "b");
      TestSet.Assert(fx.strings[2] == "c");
      TestSet.Assert((int) fx.objs[0] == 1);
      TestSet.Assert((string) fx.objs[1] == "a");
      TestSet.Assert(fx.objs[2] is CodeCastExpression);
      TestSet.Assert(fx.cobjs[0] is CodeComment && ((CodeComment) fx.cobjs[0]).Text == "foo");
      TestSet.Assert(fx.cobjs[1] is CodeArgumentReferenceExpression && ((CodeArgumentReferenceExpression) fx.cobjs[1]).ParameterName == "foo");
      TestSet.Assert(fx.r.ToString() == "dsfgdfg");
      TestSet.Assert(fx.ba[0]);
      TestSet.Assert(fx.ba[1]);
      TestSet.Assert(!fx.ba[2]);
      TestSet.Assert(fx.ba[3]);
      TestSet.Assert(fx.xe.Message == "Foopy!");
      TestSet.Assert(fx.xe.InnerException is SerializationException);
      TestSet.Assert(fx.xe.InnerException.Message == "Ouch");
      TestSet.Assert(fx.xe.InnerException.InnerException is ArgumentException);
      TestSet.Assert(((ArgumentException) fx.xe.InnerException.InnerException).ParamName == "thing");
      TestSet.Assert(fx.mv.x == 12);
      TestSet.Assert((double) fx.mv.y == 2.2000000476837158);
      TestSet.Assert(fx.mv.z == 3.3);
      TestSet.Assert(fx.mv.s == "foo");
      TestSet.Assert(fx.mv.c == 'c');
      TestSet.Assert((int) fx.mv.objs[0] == 1);
      TestSet.Assert((string) fx.mv.objs[1] == "a");
      TestSet.Assert(fx.mv.objs[2] is CodeCastExpression);
      TestSet.Assert(fx.mv.mv2.x == 12);
      TestSet.Assert(fx.mv.mv2.mv3_1.x == 31);
      TestSet.Assert(fx.mv.mv2.mv3_2.x == 32);
      TestSet.Assert(fx.mv.mv2.mv3_3.x == 33);
      TestSet.Assert(fx.l.GetType() == typeof (ArrayList));
      TestSet.Assert(fx.l[0] == fx);
      TestSet.Assert(fx.l[1] == fx.l);
      TestSet.Assert(fx.l[2] == fx.h);
      TestSet.Assert(fx.h[(object) fx.l] == fx);
      TestSet.Assert(fx.h[(object) fx.h] == fx.l);
      TestSet.Assert(fx.h[(object) fx] == fx.h);
      TestSet.Assert(fx.SuperFoo == 12);
      TestSet.Assert(fx.MyGuid.Equals((object) new Guid(16000, (short) 14000, (short) 12000, (byte) 222, (byte) 223, (byte) 224, (byte) 225, (byte) 226, (byte) 227, (byte) 228, (byte) 229)));
      TestSet.Assert(fx.Ev != null);
      TestSet.Assert(fx.Ev.Target == fx);
      TestSet.Assert(fx.Ev.Method.Name == "OnEvent");
      TestSet.Assert(fx.Evto != null);
      TestSet.Assert(fx.Ev2 != null);
      TestSet.Assert(fx.Ev3 != null);
      TestSet.Assert(fx.Ev2.Target == fx.Evto);
      TestSet.Assert(fx.Ev2.Method.Name == "OnEvent");
      TestSet.Assert(fx.Ev3.Target is HasManyTypes.Evt);
      TestSet.Assert(fx.Ev3.Method.Name == "OnEvent");
      TestSet.Assert(fx.Evs.Length == 5);
      for (int index = 0; index < 5; ++index)
      {
        TestSet.Assert(fx.Evs[index].Target == fx);
        TestSet.Assert(fx.Evs[index].Method.Name == "OnEvent");
      }
      foreach (EventHandler moreEv in fx.MoreEvs)
      {
        TestSet.Assert(moreEv.Target == fx);
        TestSet.Assert(moreEv.Method.Name == "OnEvent");
      }
      TestSet.Assert(fx.mv.Evs.Length == 5);
      for (int index = 0; index < 5; ++index)
      {
        TestSet.Assert(fx.mv.Evs[index].Target == null);
        TestSet.Assert(fx.mv.Evs[index].Method.Name == "OnVTEvent");
      }
      foreach (EventHandler moreEv in fx.mv.MoreEvs)
      {
        TestSet.Assert(moreEv.Target == null);
        TestSet.Assert(moreEv.Method.Name == "OnVTEvent");
      }
      TestSet.Assert(fx.Stuff.Length == 16);
      for (int index = 0; index < 16; ++index)
        TestSet.Assert((int) fx.Stuff[index] == index);
      TestSet.Assert((string) fx.MapVec[(object) ".Type"] == "Foo");
      TestSet.Assert((string) fx.MapVec[(object) "."] == "Bar");
      TestSet.Assert((string) fx.MapVec[(object) ".."] == "Bing");
      TestSet.Assert((string) fx.MapVec[(object) ""] == "Bingo");
      TestSet.Assert((string) fx.NEEOR[(object) ".Type"] == "Foot");
      TestSet.Assert((string) fx.NEEOR[(object) "."] == "Bar");
      TestSet.Assert((string) fx.NEEOR[(object) ".."] == "Bing");
      TestSet.Assert((string) fx.NEEOR[(object) ""] == "Bingo");
    }

    [Test]
    public void TestOrdering()
    {
      MapVecFormatter.MapDictionary graph1 = new MapVecFormatter.MapDictionary();
      NEEOR neeor1 = new NEEOR();
      graph1[(object) "α"] = (object) neeor1;
      graph1[(object) "beta"] = (object) new SimpleObject();
      graph1[(object) "ღ"] = (object) "私はガラスを食べられます。それは私を傷つけません";
      neeor1["Arg"] = (object) 42;
      neeor1["foo"] = (object) 6;
      neeor1["bar"] = (object) 7;
      MemoryStream memoryStream1 = new MemoryStream();
      new MapVecFormatter().Serialize((Stream) memoryStream1, (object) graph1);
      MapVecFormatter.MapDictionary graph2 = new MapVecFormatter.MapDictionary();
      NEEOR neeor2 = new NEEOR();
      graph2[(object) "beta"] = (object) new SimpleObject();
      graph2[(object) "α"] = (object) neeor2;
      graph2[(object) "ღ"] = (object) "私はガラスを食べられます。それは私を傷つけません";
      neeor2["bar"] = (object) 7;
      neeor2["Arg"] = (object) 42;
      neeor2["foo"] = (object) 6;
      MemoryStream memoryStream2 = new MemoryStream();
      new MapVecFormatter().Serialize((Stream) memoryStream2, (object) graph2);
      TestSet.Assert(Streaming.ContainSameData((Stream) memoryStream1, (Stream) memoryStream2));
    }

    private static ArrayList AllUnicodeCharacters()
    {
      ArrayList arrayList = new ArrayList();
      for (int c = 0; c < 65536; ++c)
        arrayList.Add((object) new string((char) c, 1));
      for (int index = 0; index < 1048576; ++index)
        arrayList.Add((object) new string(new char[2]
        {
          (char) (55296 | index >> 10),
          (char) (56320 | index & 1023)
        }));
      return arrayList;
    }

    [Test]
    public void TestUnicodeStrings()
    {
      ArrayList graph = WorkspaceTestsNative.AllUnicodeCharacters();
      MemoryStream memoryStream = new MemoryStream();
      MapVecFormatter.Formatter.Serialize((Stream) memoryStream, (object) graph);
      memoryStream.Position = 0L;
      ArrayList arrayList = (ArrayList) MapVecFormatter.Formatter.Deserialize((Stream) memoryStream);
      TestSet.Assert(graph.Count == arrayList.Count);
      for (int index = 0; index < graph.Count; ++index)
        TestSet.Assert((string) graph[index] == (string) arrayList[index]);
    }

    [Test]
    public void TestManyTypes()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new HasManyTypes());
      HasManyTypes fx = (HasManyTypes) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      this.CheckHasManyTypes(fx);
      this.CheckHasManyTypes((HasManyTypes) MapVecFormatter.MakeDeepCopy((object) new HasManyTypes()));
      this.CheckHasManyTypes((HasManyTypes) mapVecFormatter.DeserializeFromGraph(mapVecFormatter.SerializeToGraph((object) new HasManyTypes(), (IDictionary) null)));
      MemoryStream serializationStream = new MemoryStream();
      mapVecFormatter.Serialize((Stream) serializationStream, (object) new HasManyTypes());
      IDictionary dictionary = (IDictionary) mapVecFormatter.DeserializeMapsAndVecs((Stream) serializationStream);
      TestSet.Assert(dictionary.Contains((object) "dim"));
      TestSet.Assert(dictionary.Contains((object) "f"));
      TestSet.Assert(dictionary.Contains((object) "bif"));
      TestSet.Assert(dictionary.Contains((object) "x"));
      TestSet.Assert(dictionary.Contains((object) "dt"));
      TestSet.Assert(dictionary[(object) "NEEOR"] is IDictionary);
      TestSet.Assert(dictionary[(object) "MapVec"] is IDictionary);
      TestSet.Assert(dictionary[(object) "l"] is IList);
    }

    [Test]
    public void TestValueType()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new MyValueType(1));
      MyValueType myValueType = (MyValueType) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      TestSet.Assert(myValueType.x == 1);
      TestSet.Assert((double) myValueType.y == 2.2000000476837158);
      TestSet.Assert(myValueType.z == 3.3);
      TestSet.Assert(myValueType.s == "foo");
      TestSet.Assert(myValueType.c == 'c');
      TestSet.Assert((int) myValueType.objs[0] == 1);
      TestSet.Assert((string) myValueType.objs[1] == "a");
      TestSet.Assert(myValueType.objs[2] is CodeCastExpression);
    }

    public void TestCustomSaveAndLoad1()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new CustomSaver());
      CustomSaver customSaver = (CustomSaver) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      TestSet.Assert(customSaver.foop == null);
    }

    public void TestCustomSaveAndLoad2()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new CustomSaverLoader());
      CustomSaverLoader customSaverLoader = (CustomSaverLoader) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      TestSet.Assert(customSaverLoader.foop != null);
    }

    public void TestCustomSaveAndLoad3()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      mapVecFormatter.Serialize(tempFileName, (object) new CustomSaverLoader2());
      CustomSaverLoader2 customSaverLoader2 = (CustomSaverLoader2) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      TestSet.Assert(customSaverLoader2.foop != null);
    }

    public void TestCustomSaveAndLoad4()
    {
      string tempFileName = Path.GetTempFileName();
      MapVecFormatter mapVecFormatter = new MapVecFormatter();
      CustomSaverLoader3 graph = new CustomSaverLoader3();
      mapVecFormatter.Serialize(tempFileName, (object) graph);
      TestSet.Assert(graph.SawFoopSave);
      TestSet.Assert(graph.SawFoop2Save);
      TestSet.Assert(graph.SawFoop3Save);
      CustomSaverLoader3 customSaverLoader3 = (CustomSaverLoader3) mapVecFormatter.Deserialize(tempFileName);
      File.Delete(tempFileName);
      TestSet.Assert(customSaverLoader3.SawFoopLoad);
      TestSet.Assert(customSaverLoader3.SawFoop2Load);
      TestSet.Assert(customSaverLoader3.SawFoop3Load);
    }

    [TestException("Serialization of an object of type CustomSaverLoaderFailSave failed: Unable to save field \"foop\": I failed to serialize.")]
    public void TestCustomSaveAndLoad5() => new MapVecFormatter().Serialize(Path.GetTempFileName(), (object) new CustomSaverLoaderFailSave());

    [Serializable]
    private class CutMe
    {
      public object One;
      public object Two;
      public object ToBeNull;
      public object ToBeSelf;
    }
  }
}
