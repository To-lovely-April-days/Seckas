 
using Sagian.TestingFramework;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Sagian.Serialization.Tests
{
  [TestOwner("JMP")]
  internal class BasicTests : TestSet
  {
    public void TestBaseClassFieldRenameAndPredefinedBindings()
    {
      VersioningBinder.AddPredefinedBinding("Sagian.Serialization.Tests.DropTheMoo", typeof (DropTheMooNew));
      MemoryStream serializationStream1 = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream1, (object) new DropTheMoo());
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((DropTheMooNew) formatter.Deserialize((Stream) serializationStream1)).Moo == 3);
      MemoryStream serializationStream2 = new MemoryStream();
      formatter.Serialize((Stream) serializationStream2, (object) new DropTheMoo2());
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((DropTheMoo2New) formatter.Deserialize((Stream) serializationStream2)).Moo == 42);
    }

    [Test]
    private static void TestSIToD()
    {
      SerializationInfo info = new SerializationInfo(typeof (Exception), (IFormatterConverter) new FormatterConverter());
      TestSet.Assert(VersionableObjectSupport.SerializationInfoToDictionary(info).Count == 0);
      info.AddValue("Foo", (object) "bar");
      IDictionary dictionary1 = VersionableObjectSupport.SerializationInfoToDictionary(info);
      TestSet.Assert(dictionary1.Count == 1 && (string) dictionary1[(object) "Foo"] == "bar");
      info.AddValue("", 42);
      info.AddValue("__", (object) new Exception("x"));
      IDictionary dictionary2 = VersionableObjectSupport.SerializationInfoToDictionary(info);
      TestSet.Assert(dictionary2.Count == 3 && (string) dictionary2[(object) "Foo"] == "bar" && (int) dictionary2[(object) ""] == 42 && ((Exception) dictionary2[(object) "__"]).Message == "x");
    }

    [Test]
    private static void TestSavingExtraFields()
    {
      SerializationInfo info = new SerializationInfo(typeof (BasicTests.TestSaver), (IFormatterConverter) new FormatterConverter());
      BasicTests.TestSaver theObject = new BasicTests.TestSaver();
      VersionableObjectSupport.SaveExtraFields((object) theObject, info);
      TestSet.Assert(info.MemberCount == 0);
      theObject.UnusedFields = (IDictionary) new Hashtable();
      theObject.UnusedFields.Add((object) "foo", (object) "blah");
      theObject.UnusedFields.Add((object) "1", (object) "blah");
      theObject.UnusedFields.Add((object) "2", (object) "x");
      theObject.UnusedFields.Add((object) "3", (object) "");
      VersionableObjectSupport.SaveExtraFields((object) theObject, info);
      TestSet.Assert(info.GetString("foo") == "blah");
      TestSet.Assert(info.GetString("1") == "blah");
      TestSet.Assert(info.GetString("2") == "x");
      TestSet.Assert(info.GetString("3") == "");
      VersionableObjectSupport.SaveExtraFields((object) new BasicTests.NonTestSaver(), info);
    }

    [Test(new object[] {"foo, Culture=Neutral, PublicKeyToken=1234abc"}, RV = "")]
    [Test(new object[] {"foo, Version=1.2.3.4"}, RV = "1.2.3.4")]
    [Test(new object[] {"foo, Version=1.2.3.4, Culture=Neutral, PublicKeyToken=1234abc"}, RV = "1.2.3.4")]
    [Test(new object[] {"foo,Version=1.2.3.4     "}, RV = "1.2.3.4")]
    [Test(new object[] {"x,Version=1 , Culture=Neutral, PublicKeyToken=1234abc"}, RV = "1")]
    [Test(new object[] {"x,Version=1.2 , Culture=Neutral, PublicKeyToken=1234abc"}, RV = "1.2")]
    [Test(new object[] {"x,Version=1.4.5 , Culture=Neutral, PublicKeyToken=1234abc"}, RV = "1.4.5")]
    [Test(new object[] {"foo, Culture=Neutral, PublicKeyToken=1234abc, Version=1.2.3.4"}, RV = "1.2.3.4")]
    [Test(new object[] {"foo, Culture=Neutral, Version=1.2.3.4, Culture=Neutral"}, RV = "1.2.3.4")]
    [Test(new object[] {"foo, Version=1.2.3.4, Culture=Neutral, PublicKeyToken=1234abc"}, RV = "1.2.3.4")]
    [Test(new object[] {"foo"}, RV = "")]
    [Test(new object[] {""}, RV = "")]
    [Test(new object[] {"foo, Version=1.2.3.4     "}, RV = "1.2.3.4")]
    private string ExtractVersionString(string assemblyName) => VersioningBinder.ExtractVersionString(assemblyName);

    public void TestDefaultsAndMappings()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new TestDefFieldsAndMappingsOld1((INothing) new TestDefFieldsAndMappingsOld2()));
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew fieldsAndMappingsNew = (TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(fieldsAndMappingsNew.Zim == 99);
      TestSet.Assert(fieldsAndMappingsNew.SaverHash != null && fieldsAndMappingsNew.SaverHash is Hashtable);
      TestSet.Assert(fieldsAndMappingsNew.htdict != null && fieldsAndMappingsNew.htdict is Hashtable);
      TestSet.Assert(fieldsAndMappingsNew.hydict != null && fieldsAndMappingsNew.hydict is HybridDictionary);
      TestSet.Assert(fieldsAndMappingsNew.hc1.Val1 == "Foo1");
      TestSet.Assert(fieldsAndMappingsNew.hc1.Val1 == "Foo1");
      TestSet.Assert(fieldsAndMappingsNew.hc1.Val2 == null);
      TestSet.Assert(fieldsAndMappingsNew.hc1.Val3 == null);
      TestSet.Assert(fieldsAndMappingsNew.hc2.Val1 == "Foo1");
      TestSet.Assert(fieldsAndMappingsNew.hc2.Val2 == "Foo2");
      TestSet.Assert(fieldsAndMappingsNew.hc2.Val3 == "Foo3");
      TestSet.Assert(fieldsAndMappingsNew.ht != null);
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
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).GotAnAlias == 12);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).ReadFromSoup == 123);
      TestSet.Assert(fieldsAndMappingsNew.GotAnAlias == 12);
      TestSet.Assert(fieldsAndMappingsNew.ReadFromSoup == 123);
      TestSet.Assert(fieldsAndMappingsNew.IAm28_1 == 28);
      TestSet.Assert(fieldsAndMappingsNew.IAm28_2 == 28);
      TestSet.Assert(fieldsAndMappingsNew.IAm28_3 == 28);
      TestSet.Assert(fieldsAndMappingsNew.IAm28_4 == 28);
      TestSet.Assert(fieldsAndMappingsNew.IAm28_5 == 28);
    }

    [TestException("Deserialization of an object of type TestDefaultNewFail1 failed: Unable to construct an object of type Sagian.Serialization.Tests.HasConstructors; no constructor found that matches the DefaultNew attribute.")]
    public void TestDefaultNewFail1()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new MrEmpty1());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Deserialization of an object of type TestDefaultNewFail2 failed: Unable to construct an object of type Sagian.Serialization.Tests.HasConstructors specified by a DefaultNew attribute: Ouch!")]
    public void TestDefaultNewFail2()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new MrEmpty2());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to deserialize a Sagian.Serialization.Tests.HaveFieldX object;  field x wasn't found in the data.", ExceptionType = typeof (SerializationException))]
    public void TestFailField()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new NoFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveFieldX because the serialized data is of type HaveFieldX and the field is of type Int32.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldType()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new HaveObjectFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveINothingFieldX because the serialized data is of type NothingUnsupported and the field is of type INothing.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldInterfaceType()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new HaveINothingFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveINothingFieldX haveInothingFieldX = (HaveINothingFieldX) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("The type Sagian.Serialization.Tests.NonSerializable in Assembly Sagian", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new Serializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NonSerializable nonSerializable = (NonSerializable) formatter.Deserialize((Stream) serializationStream);
    }

    [TestException("is not marked as serializable.", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableFieldOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new AlsoSerializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      AlsoSerializableMapped serializableMapped = (AlsoSerializableMapped) formatter.Deserialize((Stream) serializationStream);
    }

    [Test]
    public void TestIndependent()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new IndependentGuy());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((IndependentGuy) formatter.Deserialize((Stream) serializationStream)).DontTouch == 15);
    }

    [TestException("Serialization of an object of type IndependentGuyFailSerialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailSerialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      FormatterSetup.GetFormatter().Serialize((Stream) serializationStream, (object) new IndependentGuyFailSerialize());
    }

    [TestException("Deserialization of an object of type IndependentGuyFailDeserialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new IndependentGuyFailDeserialize());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      IndependentGuyFailDeserialize guyFailDeserialize = (IndependentGuyFailDeserialize) formatter.Deserialize((Stream) serializationStream);
    }

    public void TestBadMappings()
    {
      MemoryStream serializationStream1 = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream1, (object) new TestDefFieldsAndMappingsOld3(new TestDefFieldsAndMappingsOld3()));
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew graph = (TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream1);
      TestSet.Assert(graph.UnusedFields.Contains((object) "DoesntExist"));
      MemoryStream serializationStream2 = new MemoryStream();
      formatter.Serialize((Stream) serializationStream2, (object) graph);
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) formatter.Deserialize((Stream) serializationStream2)).UnusedFields.Contains((object) "DoesntExist"));
    }

    public void TestSelfFormat()
    {
      SelfVersioner.Fail = false;
      FileStream serializationStream = new FileStream(Path.Combine(SetupOldFormat.GetAssemblyDir(), "SerializationTests.bin"), FileMode.Open, FileAccess.Read);
      try
      {
        SelfVersioner selfVersioner = (SelfVersioner) FormatterSetup.GetFormatter().Deserialize((Stream) serializationStream);
        TestSet.Assert((double) selfVersioner.GetType().GetField("z", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) selfVersioner) == 42.0);
      }
      finally
      {
        serializationStream.Close();
      }
    }

    [TestException("Deserialization of an object of type SelfVersioner failed: Take that!")]
    public void TestSelfFormatFail()
    {
      SelfVersioner.Fail = true;
      FileStream serializationStream = new FileStream(Path.Combine(SetupOldFormat.GetAssemblyDir(), "SerializationTests.bin"), FileMode.Open, FileAccess.Read);
      try
      {
        SelfVersioner selfVersioner = (SelfVersioner) FormatterSetup.GetFormatter().Deserialize((Stream) serializationStream);
      }
      finally
      {
        serializationStream.Close();
      }
    }

    public void TestSelfFormatAllVersions()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new SelfVersioner2());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      SelfVersioner2 selfVersioner2 = (SelfVersioner2) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert((double) selfVersioner2.GetType().GetField("z", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) selfVersioner2) == 42.0);
    }

    [Test]
    public void TestCaseInsensitive()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new CaseSensitivity1());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      CaseSensitivity2 caseSensitivity2 = (CaseSensitivity2) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(caseSensitivity2.FAA == 12);
      TestSet.Assert(caseSensitivity2.foO == "blah");
    }

    [Test]
    public void TestManyTypes()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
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
      TestSet.Assert(key.mv.x == 12);
      TestSet.Assert((double) key.mv.y == 2.2000000476837158);
      TestSet.Assert(key.mv.z == 3.3);
      TestSet.Assert(key.mv.s == "foo");
      TestSet.Assert(key.mv.c == 'c');
      TestSet.Assert((int) key.mv.objs[0] == 1);
      TestSet.Assert((string) key.mv.objs[1] == "a");
      TestSet.Assert(key.mv.objs[2] is CodeCastExpression);
      TestSet.Assert(key.mv.mv2.x == 12);
      TestSet.Assert(key.mv.mv2.mv3_1.x == 31);
      TestSet.Assert(key.mv.mv2.mv3_2.x == 32);
      TestSet.Assert(key.mv.mv2.mv3_3.x == 33);
      TestSet.Assert(key.l[0] == key);
      TestSet.Assert(key.l[1] == key.l);
      TestSet.Assert(key.l[2] == key.h);
      TestSet.Assert(key.h[(object) key.l] == key);
      TestSet.Assert(key.h[(object) key.h] == key.l);
      TestSet.Assert(key.h[(object) key] == key.h);
      TestSet.Assert(key.MyFont.Italic);
      TestSet.Assert(key.MyFont.Name == "Arial");
      TestSet.Assert((double) key.MyFont.Size == 2.9000000953674316);
      TestSet.Assert(key.MyFont.Unit == GraphicsUnit.Point);
      TestSet.Assert(key.GoopyDoo == 12);
    }

    [Test]
    public void TestValueType()
    {
      MemoryStream serializationStream = new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize((Stream) serializationStream, (object) new MyValueType(1));
      serializationStream.Seek(0L, SeekOrigin.Begin);
      MyValueType myValueType = (MyValueType) formatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(myValueType.x == 1);
      TestSet.Assert((double) myValueType.y == 2.2000000476837158);
      TestSet.Assert(myValueType.z == 3.3);
      TestSet.Assert(myValueType.s == "foo");
      TestSet.Assert(myValueType.c == 'c');
      TestSet.Assert((int) myValueType.objs[0] == 1);
      TestSet.Assert((string) myValueType.objs[1] == "a");
      TestSet.Assert(myValueType.objs[2] is CodeCastExpression);
    }

    [Test]
    public void VerifyFormatterCompatible()
    {
      Stream serializationStream1 = (Stream) new MemoryStream();
      FormatterSetup.GetFormatter().Serialize(serializationStream1, (object) new SimpleObject());
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      SimpleObject simpleObject1 = (SimpleObject) new BinaryFormatter().Deserialize(serializationStream1);
      TestSet.Assert(simpleObject1.a == 1);
      TestSet.Assert(simpleObject1.b == 2);
      TestSet.Assert(simpleObject1.c == 3);
      Stream serializationStream2 = (Stream) new MemoryStream();
      new BinaryFormatter().Serialize(serializationStream2, (object) new SimpleObject());
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      SimpleObject simpleObject2 = (SimpleObject) FormatterSetup.GetFormatter().Deserialize(serializationStream2);
      TestSet.Assert(simpleObject2.a == 1);
      TestSet.Assert(simpleObject2.b == 2);
      TestSet.Assert(simpleObject2.c == 3);
    }

    public void CheckInitFields()
    {
      SomeDefaults objectToInit1 = new SomeDefaults();
      TestSet.Assert(objectToInit1.TheAnswer == 0);
      TestSet.Assert(objectToInit1.TheQuestion == null);
      TestSet.Assert(objectToInit1.TheQuestion2 == null);
      VersionableObjectSupport.InitializeFields((object) objectToInit1);
      TestSet.Assert(objectToInit1.TheAnswer == 42);
      TestSet.Assert(objectToInit1.TheQuestion == "Foo");
      TestSet.Assert(objectToInit1.TheQuestion2 == "Foo");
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
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaver());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaver) formatter.Deserialize(serializationStream)).foop == null);
    }

    public void TestCustomSaveAndLoad2()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaverLoader());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader) formatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad3()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
      formatter.Serialize(serializationStream, (object) new CustomSaverLoader2());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader2) formatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad4()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      BinaryFormatter formatter = FormatterSetup.GetFormatter();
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
    public void TestCustomSaveAndLoad5()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      FormatterSetup.GetFormatter().Serialize(serializationStream, (object) new CustomSaverLoaderFailSave());
    }

    [TestOwner("JMP")]
    internal class TestMismatchHandler : TestSet, IReformatOtherVersions
    {
      private BasicTests.TestMismatchHandler obj;
      private SerializationInfo info;

      bool IReformatOtherVersions.Reformat(
        Version fromVersion,
        SerializationInfo fromInfo,
        SerializationInfo toInfo)
      {
        TestSet.Assert(fromVersion.ToString() == "9.9.9.9");
        TestSet.Assert(fromInfo.FullTypeName == this.GetType().FullName);
        toInfo.AddValue("a", fromInfo.GetValue("1", typeof (bool)));
        toInfo.AddValue("b", fromInfo.GetValue("2", typeof (string)));
        toInfo.AddValue("c", fromInfo.GetValue("3", typeof (object)));
        return true;
      }

      protected internal override void Setup()
      {
        this.obj = new BasicTests.TestMismatchHandler();
        this.info = new SerializationInfo(this.obj.GetType(), (IFormatterConverter) new FormatterConverter());
      }

      public void TestReformatSINoBinder()
      {
        StreamingContext context = new StreamingContext(StreamingContextStates.All, (object) null);
        IDictionary infoDict = (IDictionary) null;
        VersionableObjectSupport.CheckForVersionMismatch((object) this.obj, ref this.info, ref infoDict, context);
      }

      public void TestReformatSINoVersion()
      {
        IDictionary infoDict = (IDictionary) null;
        StreamingContext context;
        FormatterSetup.BuildContextBinderAndSelector(out context, out VersioningBinder _, out VersioningSelector _);
        VersionableObjectSupport.CheckForVersionMismatch((object) this.obj, ref this.info, ref infoDict, context);
      }

      public void TestReformatSIOtherBinder()
      {
        StreamingContext context = new StreamingContext(StreamingContextStates.All, (object) new BasicTests.TestMismatchHandler.FakeBinder());
        IDictionary infoDict = (IDictionary) null;
        VersionableObjectSupport.CheckForVersionMismatch((object) this.obj, ref this.info, ref infoDict, context);
      }

      public void TestNoReformatSI()
      {
        StreamingContext context;
        VersioningBinder binder;
        FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out VersioningSelector _);
        binder.BindToType(Assembly.GetExecutingAssembly().FullName, "Sagian.Serialization.Tests.BasicTests+TestMismatchHandler");
        this.info.AddValue("1", true);
        this.info.AddValue("2", (object) "ppoo");
        this.info.AddValue("3", (object) new Exception());
        IDictionary infoDict = (IDictionary) null;
        VersionableObjectSupport.CheckForVersionMismatch((object) this.obj, ref this.info, ref infoDict, context);
        IDictionary dictionary = VersionableObjectSupport.SerializationInfoToDictionary(this.info);
        TestSet.Assert(dictionary.Count == 3 && (bool) dictionary[(object) "1"] && (string) dictionary[(object) "2"] == "ppoo" && dictionary[(object) "3"] is Exception);
      }

      public void TestReformatSI()
      {
        StreamingContext context;
        VersioningBinder binder;
        FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out VersioningSelector _);
        binder.BindToType(Assembly.GetExecutingAssembly().FullName, "Sagian.Serialization.Tests.BasicTests+TestMismatchHandler");
        binder.AssemblyToVersion[(object) Assembly.GetExecutingAssembly()] = (object) new Version("9.9.9.9");
        this.info.AddValue("1", true);
        this.info.AddValue("2", (object) "ppoo");
        this.info.AddValue("3", (object) new Exception());
        IDictionary infoDict = (IDictionary) null;
        VersionableObjectSupport.CheckForVersionMismatch((object) this.obj, ref this.info, ref infoDict, context);
        IDictionary dictionary = VersionableObjectSupport.SerializationInfoToDictionary(this.info);
        TestSet.Assert(dictionary.Count == 3 && (bool) dictionary[(object) "a"] && (string) dictionary[(object) "b"] == "ppoo" && dictionary[(object) "c"] is Exception);
      }

      public void TestNoHandler()
      {
        object theObject = (object) new BasicTests.TestNoHandlerClass();
        SerializationInfo info = new SerializationInfo(theObject.GetType(), (IFormatterConverter) new FormatterConverter());
        StreamingContext context;
        VersioningBinder binder;
        FormatterSetup.BuildContextBinderAndSelector(out context, out binder, out VersioningSelector _);
        binder.BindToType(Assembly.GetExecutingAssembly().FullName, "Sagian.Serialization.Tests.BasicTests+TestNoHandlerClass");
        binder.AssemblyToVersion[(object) Assembly.GetExecutingAssembly()] = (object) new Version("9.9.9.9");
        info.AddValue("1", true);
        info.AddValue("2", (object) "ppoo");
        info.AddValue("3", (object) new Exception());
        IDictionary infoDict = (IDictionary) null;
        VersionableObjectSupport.CheckForVersionMismatch(theObject, ref info, ref infoDict, context);
        IDictionary dictionary = VersionableObjectSupport.SerializationInfoToDictionary(info);
        TestSet.Assert(dictionary.Count == 3 && (bool) dictionary[(object) "1"] && (string) dictionary[(object) "2"] == "ppoo" && dictionary[(object) "3"] is Exception);
      }

      internal class FakeBinder : SerializationBinder
      {
        public override Type BindToType(string assemblyName, string typeName) => (Type) null;
      }
    }

    private class TestNoHandlerClass
    {
    }

    private class NonTestSaver
    {
    }

    private class TestSaver : ISaveUnusedFields
    {
      private IDictionary ExtraFields;

      public IDictionary UnusedFields
      {
        get => this.ExtraFields;
        set => this.ExtraFields = value;
      }
    }
  }
}
