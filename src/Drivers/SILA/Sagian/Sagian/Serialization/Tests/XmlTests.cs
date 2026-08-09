 
using Sagian.Serialization.Tests2;
using Sagian.TestingFramework;
using System;
using System.CodeDom;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;

namespace Sagian.Serialization.Tests
{
  [TestOwner("JMP")]
  internal class XmlTests : TestSet
  {
    public void TestSkips()
    {
      CutMe graph = new CutMe();
      graph.ToBeNull = (object) new CutMe();
      MemoryStream serializationStream = new MemoryStream();
      XmlFormatter xmlFormatter = new XmlFormatter();
      IDictionary objectsToSkip = (IDictionary) new Hashtable();
      objectsToSkip[graph.ToBeNull] = (object) string.Empty;
      xmlFormatter.Serialize((Stream) serializationStream, (object) graph, objectsToSkip);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CutMe) xmlFormatter.Deserialize((Stream) serializationStream)).ToBeNull == null);
    }

    public void TestCutPoints()
    {
      CutMe cutMe1 = new CutMe();
      cutMe1.One = (object) new CutMe();
      cutMe1.Two = (object) new CutMe();
      cutMe1.ToBeNull = (object) new CutMe();
      cutMe1.ToBeSelf = (object) new CutMe();
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      ClipAndRestore.AddClip(formatter.Context, cutMe1.One, "One");
      ClipAndRestore.AddClip(formatter.Context, cutMe1.Two, "Boo");
      Replacement.Add(formatter.Context, cutMe1.ToBeNull, (object) null);
      Replacement.Add(formatter.Context, cutMe1.ToBeSelf, (object) cutMe1);
      formatter.Serialize((Stream) serializationStream, (object) cutMe1);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      ClipAndRestore.AddRestore(formatter.Context, "One", cutMe1.One);
      ClipAndRestore.AddRestore(formatter.Context, "Boo", cutMe1.Two);
      CutMe cutMe2 = (CutMe) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(cutMe2 != cutMe1);
      TestSet.Assert(cutMe2.One == cutMe1.One);
      TestSet.Assert(cutMe2.Two == cutMe1.Two);
      TestSet.Assert(cutMe2.ToBeNull == null);
      TestSet.Assert(cutMe2.ToBeSelf == cutMe2);
    }

    [TestException("Can't do that!")]
    public void TestTripWire()
    {
      CutMe graph = new CutMe();
      graph.One = (object) new CutMe();
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      TripWire.Add(formatter.Context, graph.One, "Can't do that!");
      formatter.Serialize((Stream) serializationStream, (object) graph);
    }

    public void TestArrayListAtRoot()
    {
      ArrayList graph = new ArrayList();
      for (int index = 0; index < 10; ++index)
        graph.Add((object) index);
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      ArrayList arrayList = (ArrayList) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(arrayList.Count == 10);
      for (int index = 0; index < 10; ++index)
        TestSet.Assert((int) arrayList[index] == index);
    }

    public void TestArrayAtRoot()
    {
      int[] graph = new int[10];
      for (int index = 0; index < 10; ++index)
        graph[index] = index;
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      int[] numArray = (int[]) formatter.Deserialize((Stream) serializationStream);
      for (int index = 0; index < 10; ++index)
        TestSet.Assert(numArray[index] == index);
    }

    public void TestCaseInsensitive()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new CaseSensitivity1());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      CaseSensitivity2 caseSensitivity2 = (CaseSensitivity2) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(caseSensitivity2.FAA == 12);
      TestSet.Assert(caseSensitivity2.foO == "blah");
    }

    public void TestDefaultsAndMappings()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new TestDefFieldsAndMappingsOld1((INothing) new TestDefFieldsAndMappingsOld2()));
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew fieldsAndMappingsNew = (TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(fieldsAndMappingsNew.a == 5.0);
      TestSet.Assert(fieldsAndMappingsNew.b == 6);
      TestSet.Assert(fieldsAndMappingsNew.GetC() == "7");
      TestSet.Assert(fieldsAndMappingsNew.MyGuy == null);
      TestSet.Assert(fieldsAndMappingsNew.def == 42);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).a == 5.0);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).b == 6);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).GetC() == "7");
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).MyGuy == null);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).def == 42);
    }

    [TestException("Unable to deserialize a Sagian.Serialization.Tests.HaveFieldX object;  field x wasn't found in the data.", ExceptionType = typeof (SerializationException))]
    public void TestFailField()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new NoFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveFieldX because the serialized data is of type HaveFieldX and the field is of type Int32.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldType()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new HaveObjectFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveINothingFieldX because the serialized data is of type NothingUnsupported and the field is of type INothing.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldInterfaceType()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new HaveINothingFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveINothingFieldX haveInothingFieldX = (HaveINothingFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("The type Sagian.Serialization.Tests.NonSerializable in Assembly Sagian, Version=", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new Serializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NonSerializable nonSerializable = (NonSerializable) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException(", Culture=neutral, PublicKeyToken=null is not marked as serializable.", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableFieldOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new AlsoSerializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      AlsoSerializableMapped serializableMapped = (AlsoSerializableMapped) formatter.Deserialize((Stream) serializationStream);
    }

    [Test]
    public void TestIndependent()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new IndependentGuy());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((IndependentGuy) formatter.Deserialize((Stream) serializationStream)).DontTouch == 15);
    }

    [TestException("Serialization of an object of type IndependentGuyFailSerialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailSerialize() => new XmlFormatter().Serialize((Stream) new MemoryStream(), (object) new IndependentGuyFailSerialize());

    [TestException("Deserialization of an object of type IndependentGuyFailDeserialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new IndependentGuyFailDeserialize());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      IndependentGuyFailDeserialize guyFailDeserialize = (IndependentGuyFailDeserialize) formatter.Deserialize((Stream) serializationStream);
    }

    public void TestBadMappings()
    {
      MemoryStream serializationStream1 = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream1, (object) new TestDefFieldsAndMappingsOld3(new TestDefFieldsAndMappingsOld3()));
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew graph = (TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream1);
      TestSet.Assert(graph.UnusedFields.Contains((object) "DoesntExist"));
      MemoryStream serializationStream2 = new MemoryStream();
      formatter.Serialize((Stream) serializationStream2, (object) graph);
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream2)).UnusedFields.Contains((object) "DoesntExist"));
    }

    [Test]
    public void TestManyTypes()
    {
      MemoryStream serializationStream = new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new HasManyTypes());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HasManyTypes key = (HasManyTypes) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(key.en1 == MyEnum1.b);
      TestSet.Assert(key.en2 == MyEnum2.b);
      TestSet.Assert(key.x == 1);
      TestSet.Assert((double) key.y == 2.2000000476837158);
      TestSet.Assert(key.z == 3.3);
      TestSet.Assert(key.s == "foo");
      TestSet.Assert(key.c == 'a');
      TestSet.Assert(key.h != null);
      TestSet.Assert(key.l != null);
      TestSet.Assert(key.strings[0] == "a");
      TestSet.Assert(key.strings[1] == "b");
      TestSet.Assert(key.strings[2] == "c");
      TestSet.Assert((int) key.objs[0] == 1);
      TestSet.Assert((string) key.objs[1] == "a");
      TestSet.Assert(key.objs[2] is CodeCastExpression);
      TestSet.Assert(key.cobjs[0] is CodeComment && ((CodeComment) key.cobjs[0]).Text == "foo");
      TestSet.Assert(key.cobjs[1] is CodeArgumentReferenceExpression && ((CodeArgumentReferenceExpression) key.cobjs[1]).ParameterName == "foo");
      TestSet.Assert(key.r.ToString() == "dsfgdfg");
      TestSet.Assert(key.ba[0]);
      TestSet.Assert(key.ba[1]);
      TestSet.Assert(!key.ba[2]);
      TestSet.Assert(key.ba[3]);
      TestSet.Assert(key.xe.Message == "Foopy!");
      TestSet.Assert(key.xe.InnerException is SerializationException);
      TestSet.Assert(key.xe.InnerException.Message == "Ouch");
      TestSet.Assert(key.xe.InnerException.InnerException is ArgumentException);
      TestSet.Assert(((ArgumentException) key.xe.InnerException.InnerException).ParamName == "thing");
      TestSet.Assert(key.l[0] == key);
      TestSet.Assert(key.l[1] == key.l);
      TestSet.Assert(key.l[2] == key.h);
      TestSet.Assert(key.h[(object) key.l] == key);
      TestSet.Assert(key.h[(object) key.h] == key.l);
      TestSet.Assert(key.h[(object) key] == key.h);
    }

    public void CheckInitFields()
    {
      SomeDefaults objectToInit1 = new SomeDefaults();
      TestSet.Assert(objectToInit1.TheAnswer == 0);
      TestSet.Assert(objectToInit1.TheQuestion == null);
      VersionableObjectSupport.InitializeFields((object) objectToInit1);
      TestSet.Assert(objectToInit1.TheAnswer == 42);
      TestSet.Assert(objectToInit1.TheQuestion == "Foo");
      NoDefaults objectToInit2 = new NoDefaults();
      TestSet.Assert(objectToInit2.TheAnswer == 0);
      TestSet.Assert(objectToInit2.TheQuestion == null);
      VersionableObjectSupport.InitializeFields((object) objectToInit2);
      TestSet.Assert(objectToInit2.TheAnswer == 0);
      TestSet.Assert(objectToInit2.TheQuestion == null);
    }

    [TestException("Unable to load field BadValue in class Sagian.Serialization.Tests.BadDefaults: Input string was not in a correct format.")]
    public void CheckFailInitFields() => VersionableObjectSupport.InitializeFields((object) new BadDefaults());

    public void TestCustomSaveAndLoad1()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaver());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaver) formatter.Deserialize(serializationStream)).foop == null);
    }

    public void TestCustomSaveAndLoad2()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaverLoader());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader) formatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad3()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaverLoader2());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader2) formatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad4()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      CustomSaverLoader3 graph = new CustomSaverLoader3();
      formatter.Serialize(serializationStream, (object) graph);
      TestSet.Assert(graph.SawFoopSave);
      TestSet.Assert(graph.SawFoop2Save);
      TestSet.Assert(graph.SawFoop3Save);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      CustomSaverLoader3 customSaverLoader3 = (CustomSaverLoader3) formatter.Deserialize(serializationStream);
      TestSet.Assert(customSaverLoader3.SawFoopLoad);
      TestSet.Assert(customSaverLoader3.SawFoop2Load);
      TestSet.Assert(customSaverLoader3.SawFoop3Load);
    }

    [TestException("Serialization of an object of type CustomSaverLoaderFailSave failed: Unable to save field \"foop\": I failed to serialize.")]
    public void TestCustomSaveAndLoad5() => new XmlFormatter().Serialize((Stream) new MemoryStream(), (object) new CustomSaverLoaderFailSave());

    public void TestXmlManyTypes()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize(serializationStream, (object) new XmlHasManyTypes());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      XmlHasManyTypes key = (XmlHasManyTypes) formatter.Deserialize(serializationStream);
      TestSet.Assert(key.dim == 2.34M);
      TestSet.Assert(key.f);
      TestSet.Assert(key.bif == (byte) 12);
      TestSet.Assert(key._x1 == 1U);
      TestSet.Assert(key.x2__ == (short) -1);
      TestSet.Assert(key.x3 == (ushort) 1);
      TestSet.Assert(key.x4 == (sbyte) -1);
      TestSet.Assert(key.x5 == -1L);
      TestSet.Assert(key.x6 == 1UL);
      TestSet.Assert(key.dt == new DateTime(1, 2, 3, 4, 5, 6, 7));
      TestSet.Assert(key.ts == new TimeSpan(1, 2, 3, 4, 5));
      TestSet.Assert(key.x == 1);
      TestSet.Assert((double) key.y == 2.2000000476837158);
      TestSet.Assert(key.z == 3.3);
      TestSet.Assert(key.s == "foo");
      TestSet.Assert(key.c == 'a');
      TestSet.Assert((Decimal) key.dim2 == 2.34M);
      TestSet.Assert((bool) key.f2);
      TestSet.Assert((byte) key.bif2 == (byte) 12);
      TestSet.Assert((int) key.x2 == 1);
      TestSet.Assert((uint) key._x12 == 1U);
      TestSet.Assert((short) key.x2__2 == (short) -1);
      TestSet.Assert((ushort) key.x32 == (ushort) 1);
      TestSet.Assert((sbyte) key.x42 == (sbyte) -1);
      TestSet.Assert((long) key.x52 == -1L);
      TestSet.Assert((ulong) key.x62 == 1UL);
      TestSet.Assert((double) (float) key.y2 == 2.2000000476837158);
      TestSet.Assert((double) key.z2 == 3.3);
      TestSet.Assert((string) key.s2 == "foo");
      TestSet.Assert((char) key.c2 == 'a');
      TestSet.Assert(key.h != null);
      TestSet.Assert(key.l != null);
      TestSet.Assert(key.strings[0] == "a");
      TestSet.Assert(key.strings[1] == "b");
      TestSet.Assert(key.strings[2] == "c");
      TestSet.Assert((int) key.objs[0] == 1);
      TestSet.Assert((string) key.objs[1] == "a");
      TestSet.Assert(key.objs[2] is CodeCastExpression);
      TestSet.Assert(key.cobjs[0] is CodeComment && ((CodeComment) key.cobjs[0]).Text == "foo");
      TestSet.Assert(key.cobjs[1] is CodeArgumentReferenceExpression && ((CodeArgumentReferenceExpression) key.cobjs[1]).ParameterName == "foo");
      TestSet.Assert(key.r.ToString() == "dsfgdfg");
      TestSet.Assert(key.ba[0]);
      TestSet.Assert(key.ba[1]);
      TestSet.Assert(!key.ba[2]);
      TestSet.Assert(key.ba[3]);
      TestSet.Assert(key.xe.Message == "Foopy!");
      TestSet.Assert(key.xe.InnerException is SerializationException);
      TestSet.Assert(key.xe.InnerException.Message == "Ouch");
      TestSet.Assert(key.xe.InnerException.InnerException is ArgumentException);
      TestSet.Assert(((ArgumentException) key.xe.InnerException.InnerException).ParamName == "thing");
      TestSet.Assert(key.mv.x == 12);
      TestSet.Assert((double) key.mv.y == 2.2000000476837158);
      TestSet.Assert(key.mv.z == 3.3);
      TestSet.Assert(key.mv.s == "foo");
      TestSet.Assert(key.mv.c == 'c');
      TestSet.Assert((int) key.mv.objs[0] == 1);
      TestSet.Assert((string) key.mv.objs[1] == "a");
      TestSet.Assert(key.mv.objs[2] is CodeCastExpression);
      TestSet.Assert(key.l[0] == key);
      TestSet.Assert(key.l[1] == key.l);
      TestSet.Assert(key.l[2] == key.h);
      TestSet.Assert(key.h[(object) key.l] == key);
      TestSet.Assert(key.h[(object) key.h] == key.l);
      TestSet.Assert(key.h[(object) key] == key.h);
      TestSet.Assert(key.mvs2[0] != null);
      TestSet.Assert(((MyValueType) key.mvs2[0]).x == 12);
      TestSet.Assert(((MyValueType) key.mvs2[1]).x == 13);
      TestSet.Assert(key.mvs[0].x == 12);
      TestSet.Assert(key.mvs[1].x == 13);
      TestSet.Assert(key.SuperDoo == 7);
    }

    public void TestNestingAndCollision()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      IFormatter formatter = (IFormatter) new XmlFormatter();
      formatter.Serialize(serializationStream, (object) new XmlTests.NestedType1((object) new Foo.NestedType1()));
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((XmlTests.NestedType1) formatter.Deserialize(serializationStream)).Other is Foo.NestedType1);
    }

    [Serializable]
    private class NestedType1
    {
      public object Other;

      public NestedType1(object other) => this.Other = other;
    }
  }
}
